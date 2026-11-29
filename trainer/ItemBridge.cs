using System;
using System.Collections.Generic;
using System.Linq;

namespace Trainer {
public sealed partial class Bridge {
    // Only the game's inventory entry points used by the item panel are admitted here.
    enum ItemAction { Template, Add, Slot, Remove, Candidates, RefreshCandidates, Generate,
                      CheckPrimary, CheckMaterial, Preview, Combine }
    static readonly string[] itemMethodNames = {
        "FindItemDataByResourceName","AddItem","GetItemBySlotNumber","RemoveItemBySlotNumber",
        "get_ExtractedReinforceData","SetupDebugReinforceSelection","AddExtractedReinforcedItem",
        "IsValidCombinationPrimary","IsValidCombinationMaterial","BuildCombinedItemPreview","CombineInventoryItems"
    };
    static readonly string[][] itemParameters = {
        new[]{"System.String"}, new[]{"System.String"}, new[]{"System.Int32"}, new[]{"System.Int32"},
        new string[0], new string[0], new[]{"System.String","System.Int32"},
        new[]{"ItemData"},new[]{"ItemData"},new[]{"System.Int32","System.Int32","System.Int32"},
        new[]{"System.Int32","System.Int32","System.Int32"}
    };
    readonly object itemSession = new object();
    readonly Dictionary<long,Dictionary<string,int>> itemOffsets = new Dictionary<long,Dictionary<string,int>>();
    readonly long[] itemMethods = new long[itemMethodNames.Length];
    long itemServiceClass, itemDataClass, actionDataClass;

    sealed class BagView {
        internal long Service, Inventory, List, Array;
        internal int Count, Version, VersionOffset, InventoryOffset, ListOffset;
    }
    void RequireItemAccess(bool write) {
        if (write && inspectOnly) throw new InvalidOperationException("当前连接为只读模式。");
        if (!CanReadSession || !Alive) throw new InvalidOperationException("连接已失效，请重新连接游戏。");
    }
    static InvalidOperationException InvalidInventory() {
        return new InvalidOperationException("当前游戏的道具数据与支持的背包结构不符。");
    }
    long ItemClass(ref long cached, string name) {
        if (cached == 0) {
            cached = Remote.FindClass("",name);
            if (cached == 0) cached = Remote.FindClass("Naninovel",name);
            if (cached == 0) throw InvalidInventory();
        }
        return cached;
    }
    int ItemField(long klass, string field, string expectedType = null) {
        Dictionary<string,int> fields;
        if (!itemOffsets.TryGetValue(klass,out fields))
            itemOffsets.Add(klass,fields = new Dictionary<string,int>());
        int offset;
        if (!fields.TryGetValue(field,out offset)) {
            long metadata = Remote.Field(klass,field);
            offset = checked((int)Remote.Api("field_get_offset",metadata));
            if (offset < 16 || offset > 4096) throw InvalidInventory();
            if (expectedType != null) {
                string type = Remote.CString(Remote.Api("type_get_name",Remote.Api("field_get_type",metadata)));
                if (type != expectedType) throw InvalidInventory();
            }
            fields.Add(field,offset);
        }
        return offset;
    }
    long ItemMethod(ItemAction action) {
        int id = (int)action;
        if (itemMethods[id] == 0) {
            string[] expected = itemParameters[id];
            long method = Remote.Method(itemServiceClass,itemMethodNames[id],expected.Length);
            for (int i=0;i<expected.Length;i++) {
                string type=Remote.CString(Remote.Api("type_get_name",Remote.Api("method_get_param",method,i)));
                if (type != expected[i] && !(type == "Naninovel.ItemData" && expected[i] == "ItemData"))
                    throw InvalidInventory();
            }
            itemMethods[id] = method;
        }
        return itemMethods[id];
    }
    int ItemArrayLength(long array, int max) {
        long size = array == 0 ? 0 : Remote.Ptr(array+24);
        if (size < 0 || size > max) throw InvalidInventory();
        return (int)size;
    }
    void ItemListData(long list, int max, out long array, out int count) {
        if (list == 0) throw InvalidInventory();
        long klass = Remote.Ptr(list);
        array = Remote.Ptr(list + ItemField(klass,"_items"));
        count = Remote.Int(list + ItemField(klass,"_size","System.Int32"));
        if (count < 0 || count > max || count > ItemArrayLength(array,max*2)) throw InvalidInventory();
    }
    BagView ItemBag(BagView expected = null) {
        RequireItemAccess(false);
        long kind = ItemClass(ref itemServiceClass,"ItemService");
        ui.Api("field_static_get_value",servicesField,scratch);
        long services; int count;
        ItemListData(Remote.Ptr(scratch),500,out services,out count);
        var view = new BagView();
        for (int i=0;i<count;i++) {
            long service = Remote.Ptr(services+32+8*i);
            if (service != 0 && Remote.Ptr(service) == kind) { view.Service=service; break; }
        }
        if (view.Service == 0) throw new InvalidOperationException("尚未找到道具服务，请先进入存档。");
        view.InventoryOffset = ItemField(kind,"inventory");
        view.Inventory = Remote.Ptr(view.Service+view.InventoryOffset);
        if (view.Inventory == 0) throw new InvalidOperationException("游戏背包尚未初始化。");
        view.ListOffset = ItemField(Remote.Ptr(view.Inventory),"items");
        view.List = Remote.Ptr(view.Inventory+view.ListOffset);
        if (expected != null && (expected.Service != view.Service || expected.Inventory != view.Inventory
                || expected.List != view.List)) throw ItemInventory.Stale();
        if (view.List == 0) throw InvalidInventory();
        view.VersionOffset = ItemField(Remote.Ptr(view.List),"_version","System.Int32");
        view.Version = Remote.Int(view.List+view.VersionOffset);
        ItemListData(view.List,4096,out view.Array,out view.Count);
        return view;
    }
    void CheckBag(BagView view) {
        if (Remote.Ptr(view.Service+view.InventoryOffset) != view.Inventory
                || Remote.Ptr(view.Inventory+view.ListOffset) != view.List
                || Remote.Int(view.List+view.VersionOffset) != view.Version)
            throw ItemInventory.Stale();
    }
    void ReadCultivation(long item, out int count, out bool combined) {
        count = 0; combined = false;
        long list = Remote.Ptr(item+ItemField(itemDataClass,"reinforces"));
        if (list == 0) return;
        long array;
        ItemListData(list,256,out array,out count);
        for (int i=0;i<count;i++) {
            long roll = Remote.Ptr(array+32+8*i);
            if (roll != 0 && Remote.Int(roll+ItemField(Remote.Ptr(roll),"name")) == ItemReinforceOption.CombinationName) {
                combined = true;
                break;
            }
        }
    }
    bool ValidCombinationItem(BagView bag, ItemAction predicate, long item) {
        long boxed = ItemRequest(bag,predicate,item);
        if (boxed == 0) throw InvalidInventory();
        return Remote.Read(boxed+16,1)[0] != 0;
    }
    ItemRow DescribeItem(BagView bag, long item, int index, bool eligibility = false) {
        long kind = ItemClass(ref itemDataClass,"ItemData");
        if (item == 0 || Remote.Ptr(item) != kind) throw InvalidInventory();
        string resource = Remote.MString(Remote.Ptr(item+ItemField(kind,"resourceName","System.String")));
        if (String.IsNullOrEmpty(resource)) throw InvalidInventory();
        int count; bool combined;
        ReadCultivation(item,out count,out combined);
        bool primary = eligibility && count == 0 && ValidCombinationItem(bag,ItemAction.CheckPrimary,item);
        bool material = eligibility && ValidCombinationItem(bag,ItemAction.CheckMaterial,item);
        return new ItemRow(itemSession,bag.Inventory,item,index,resource,
            Remote.Int(item+ItemField(kind,"useLimit","System.Int32")), Remote.Int(item+ItemField(kind,"attackCount","System.Int32")),
            Remote.Int(item+ItemField(kind,"rarity","System.Int32")), Remote.Int(item+ItemField(kind,"rank","System.Int32")),
            ItemNames.TypeName(Remote.Int(item+ItemField(kind,"itemType"))),bag.List,bag.Version,
            count,combined,primary,material);
    }
    ItemRow[] InventoryRows(BagView bag, bool eligibility = false) {
        var rows = new List<ItemRow>();
        var seen = new HashSet<long>();
        for (int i=0;i<bag.Count;i++) {
            long item = Remote.Ptr(bag.Array+32+8*i);
            if (item == 0) continue;
            if (!seen.Add(item)) throw InvalidInventory();
            rows.Add(DescribeItem(bag,item,i,eligibility));
        }
        CheckBag(bag);
        return rows.ToArray();
    }
    void CheckSlot(BagView bag, ItemRow row) {
        CheckBag(bag);
        if (row == null || row.Session != itemSession || row.Bag != bag.Inventory || row.Collection != bag.List
                || row.Revision != bag.Version || row.Index < 0
                || row.Index >= bag.Count || Remote.Ptr(bag.Array+32+8*row.Index) != row.Instance
                || !row.SameData(DescribeItem(bag,row.Instance,row.Index))) throw ItemInventory.Stale();
    }
    public ItemRow[] ReadItems() { return InventoryRows(ItemBag(),eligibility:true); }

    string[] ItemEffects(ItemRow row, bool display) {
        long action = Remote.Ptr(row.Instance+ItemField(itemDataClass,"battleActionSetData"));
        if (action == 0) return new string[0];
        long kind = ItemClass(ref actionDataClass,"ActionSetData");
        if (Remote.Ptr(action) != kind) throw InvalidInventory();
        long ids = Remote.Ptr(action+ItemField(kind,"exEffects"));
        long values = Remote.Ptr(action+ItemField(kind,"exEffectStatusCalcs"));
        long options = Remote.Ptr(action+ItemField(kind,"exEffectOptions"));
        long conditions = Remote.Ptr(action+ItemField(kind,"exConditions"));
        int n=ItemArrayLength(ids,512), nv=ItemArrayLength(values,512),
            no=ItemArrayLength(options,512), nc=ItemArrayLength(conditions,512);
        var effects = new string[n];
        for (int i=0;i<n;i++) {
            string id=Remote.MString(Remote.Ptr(ids+32+8*i));
            string value=i<nv?Remote.MString(Remote.Ptr(values+32+8*i)):"";
            string option=i<no?Remote.MString(Remote.Ptr(options+32+8*i)):"";
            int condition=i<nc?Remote.Int(conditions+32+4*i):0;
            effects[i] = display ? EffectNames.Render(id,value,option,condition)
                : id.Length+":"+id+value.Length+":"+value+option.Length+":"+option+condition;
        }
        return effects;
    }
    public string[] ReadItemEffects(ItemRow row) {
        BagView bag=ItemBag();
        CheckSlot(bag,row);
        long history=Remote.Ptr(row.Instance+ItemField(itemDataClass,"reinforces"));
        string[] result=ItemInventory.DisplayLines(ItemEffects(row,true),ReadItemRolls(bag,history));
        CheckSlot(bag,row);
        return result;
    }

    // The two slot APIs use one-based slots. Candidate indices use the game's zero-based list position.
    long ItemRequest(BagView bag, ItemAction action, long reference = 0, int first = 0,
                     int second = 0, int third = 0, Action beforeDispatch = null) {
        long method = ItemMethod(action);
        string[] parameters = itemParameters[(int)action];
        int[] numbers = {first,second,third};
        for (int i=0;i<parameters.Length;i++) {
            long value = reference;
            if (parameters[i] == "System.Int32") {
                value = scratch+64+4*i;
                Remote.Write(value,BitConverter.GetBytes(numbers[i]));
            }
            Remote.Write(scratch+16+8*i,BitConverter.GetBytes(value));
        }
        Remote.Write(scratch+48,new byte[8]);
        if (beforeDispatch != null) beforeDispatch();
        bool isStatic = action == ItemAction.CheckPrimary || action == ItemAction.CheckMaterial;
        long result = ui.Api("runtime_invoke",method,isStatic ? 0 : bag.Service,parameters.Length==0?0:scratch+16,scratch+48);
        CheckException();
        return result;
    }
    void ConfirmGameSlot(BagView bag, ItemRow row) {
        CheckSlot(bag,row);
        if (ItemRequest(bag,ItemAction.Slot,first:row.Index+1) != row.Instance)
            throw ItemInventory.Stale();
    }
    ItemRow[] EditSelection(ItemRow[] selected, int? durability) {
        RequireItemAccess(true);
        if (durability.HasValue && (durability < 1 || durability > 999))
            throw new InvalidOperationException("当前耐久度请输入 1 至 999 的整数。");
        BagView bag=ItemBag();
        ItemRow[] before=InventoryRows(bag);
        ItemRow[] targets=ItemInventory.Selection(before,selected);
        if (!durability.HasValue) {
            Array.Sort(targets,(a,b)=>b.Index.CompareTo(a.Index));
            foreach (var target in targets) ConfirmGameSlot(bag,target);
        }
        int completed=0;
        try {
            foreach (ItemRow selectedTarget in targets) {
                // A successful earlier deletion can advance the list version. Use the verified survivor
                // from that readback, preserving both its instance and its original slot in descending order.
                ItemRow target = Array.Find(before,x => x.Index == selectedTarget.Index && x.Instance == selectedTarget.Instance);
                if (target == null || !target.SameData(selectedTarget)) throw ItemInventory.Stale();
                if (durability.HasValue) {
                    CheckSlot(bag,target);
                    Remote.Write(target.Instance+ItemField(itemDataClass,"useLimit","System.Int32"),BitConverter.GetBytes(durability.Value));
                } else {
                    ConfirmGameSlot(bag,target);
                    ItemRequest(bag,ItemAction.Remove,first:target.Index+1,beforeDispatch:()=>CheckSlot(bag,target));
                }
                bag=ItemBag(bag);
                ItemRow[] after=InventoryRows(bag,eligibility:completed == targets.Length-1);
                if (durability.HasValue) ItemInventory.Durability(before,after,target,durability.Value);
                else ItemInventory.Removed(before,after,target);
                before=after;
                completed++;
            }
            return before;
        } catch (Exception ex) {
            throw new InvalidOperationException("操作已停止，已读回确认 "+completed+" / "+targets.Length+" 件。请重新读取背包。"+ex.Message,ex);
        }
    }
    public ItemRow[] SetItemDurability(ItemRow[] rows,int value) { return EditSelection(rows,value); }
    public ItemRow[] DeleteItems(ItemRow[] rows) { return EditSelection(rows,null); }
    public ItemRow[] AddCatalogItem(string resource) {
        RequireItemAccess(true);
        if (ItemCatalog.Find(resource) == null) throw new InvalidOperationException("请选择目录中的道具。");
        BagView bag=ItemBag();
        ItemRow[] before=InventoryRows(bag);
        long name=ui.Target(Key(resource));
        long template=ItemRequest(bag,ItemAction.Template,name);
        if (template == 0 || DescribeItem(bag,template,-1).Resource != resource)
            throw new InvalidOperationException("游戏中没有所选道具的模板。");
        ItemRequest(bag,ItemAction.Add,name,beforeDispatch:()=>CheckBag(bag));
        ItemRow[] after=InventoryRows(ItemBag(bag),eligibility:true);
        ItemInventory.Added(before,after,resource);
        return after;
    }
    ItemReinforceOption ReadRoll(BagView bag,long list,long item,int index) {
        if (item == 0) throw InvalidInventory();
        long kind=Remote.Ptr(item);
        // Inventory history stores the same ReinforceData schema as the pool.
        float value=BitConverter.ToSingle(Remote.Read(item+ItemField(kind,"reinforceValue","System.Single"),4),0);
        if (Single.IsNaN(value)||Single.IsInfinity(value)) throw InvalidInventory();
        return new ItemReinforceOption(itemSession,bag.Inventory,list,item,index,
            Remote.Int(item+ItemField(kind,"name")),value,Remote.Int(item+ItemField(kind,"rarity","System.Int32")),
            Remote.Int(item+ItemField(kind,"rank","System.Int32")),Remote.Int(item+ItemField(kind,"state")),
            Remote.MString(Remote.Ptr(item+ItemField(kind,"targetItemFormat","System.String"))));
    }
    ItemReinforceOption[] ReadItemRolls(BagView bag,long list) {
        if (list == 0) return new ItemReinforceOption[0];
        long array; int count;
        ItemListData(list,256,out array,out count);
        var options=new List<ItemReinforceOption>();
        for (int i=0;i<count;i++) {
            long item=Remote.Ptr(array+32+8*i);
            if (item!=0) options.Add(ReadRoll(bag,list,item,i));
        }
        return options.ToArray();
    }
    ItemReinforceOption[] ItemCandidates(BagView bag) {
        return ReadItemRolls(bag,ItemRequest(bag,ItemAction.Candidates));
    }
    void CheckCandidateRoll(BagView bag, ItemReinforceOption option) {
        if (option == null || option.Session != itemSession || option.Bag != bag.Inventory || option.Index < 0)
            throw ItemInventory.Stale();
        if (ItemRequest(bag,ItemAction.Candidates) != option.List)
            throw new InvalidOperationException("游戏已更换强化候选列表，请刷新再试。");
        long array; int count;
        ItemListData(option.List,256,out array,out count);
        if (option.Index >= count || Remote.Ptr(array+32+8*option.Index) != option.Instance
                || !option.SameRoll(ReadRoll(bag,option.List,option.Instance,option.Index)))
            throw new InvalidOperationException("强化候选已变化，请刷新再试。");
    }
    public ItemReinforceOption[] ReadItemReinforcements() {
        RequireItemAccess(true);
        BagView bag=ItemBag();
        ItemRequest(bag,ItemAction.RefreshCandidates,beforeDispatch:()=>CheckBag(bag));
        return ItemCandidates(bag).Where(x=>!x.Fusion).ToArray();
    }
    public ItemRow[] GenerateReinforcedItem(ItemRow basis,ItemReinforceOption option) {
        RequireItemAccess(true);
        BagView bag=ItemBag();
        ItemRow[] before=InventoryRows(bag);
        ItemInventory.Selection(before,new[]{basis});
        ItemInventory.Candidate(ItemCandidates(bag),option);
        if (option.Fusion) throw new InvalidOperationException("请选择普通强化词条。");
        long name=ui.Target(Key(basis.Resource));
        ItemRequest(bag,ItemAction.Generate,name,second:option.Index,beforeDispatch:delegate {
            CheckSlot(bag,basis); CheckCandidateRoll(bag,option);
        });
        bag=ItemBag(bag);
        ItemRow[] after=InventoryRows(bag,eligibility:true);
        ItemRow added=ItemInventory.Added(before,after,basis.Resource);
        long history=Remote.Ptr(added.Instance+ItemField(itemDataClass,"reinforces"));
        long array; int count;
        ItemListData(history,256,out array,out count);
        if (count < 1) throw new InvalidOperationException("新道具缺少所选强化记录，请检查背包。");
        ItemReinforceOption applied=ReadRoll(bag,history,Remote.Ptr(array+32+8*(count-1)),count-1);
        ItemInventory.AppliedRoll(applied,option);
        CheckSlot(bag,added);
        return after;
    }
    void CheckPair(BagView bag, ItemRow primary, ItemRow material) {
        ConfirmGameSlot(bag,primary); ConfirmGameSlot(bag,material);
        if (primary.IsCultivated || !ValidCombinationItem(bag,ItemAction.CheckPrimary,primary.Instance))
            throw new InvalidOperationException("所选道具不能作为合成基础。");
        if (!ValidCombinationItem(bag,ItemAction.CheckMaterial,material.Instance))
            throw new InvalidOperationException("所选道具不能作为合成材料。");
    }
    void CheckCombinationInputs(BagView bag,ItemRow primary,ItemRow material,ItemReinforceOption option) {
        CheckSlot(bag,primary); CheckSlot(bag,material); CheckCandidateRoll(bag,option);
    }
    ItemRow PreviewOutcome(BagView bag,ItemRow primary,ItemRow material,ItemReinforceOption option) {
        long result=ItemRequest(bag,ItemAction.Preview,first:primary.Index+1,second:material.Index+1,third:option.Index,
            beforeDispatch:()=>CheckCombinationInputs(bag,primary,material,option));
        if (result==0) throw new InvalidOperationException("游戏没有为这两件道具返回合成结果。");
        return DescribeItem(bag,result,-1);
    }
    public ItemCombination PreviewItemCombination(ItemRow primary,ItemRow material) {
        RequireItemAccess(true);
        BagView bag=ItemBag();
        ItemInventory.Selection(InventoryRows(bag),new[]{primary,material});
        CheckPair(bag,primary,material);
        ItemReinforceOption option=ItemInventory.FusionOption(ItemCandidates(bag),delegate {
            ItemRequest(bag,ItemAction.RefreshCandidates,beforeDispatch:delegate { CheckSlot(bag,primary); CheckSlot(bag,material); });
            return ItemCandidates(bag);
        });
        ItemRow outcome=PreviewOutcome(bag,primary,material,option);
        return new ItemCombination(primary,material,option,outcome,ItemEffects(outcome,false));
    }
    public ItemRow[] ApplyItemCombination(ItemCombination plan) {
        RequireItemAccess(true);
        if (plan==null) throw new InvalidOperationException("请先预览合成结果。");
        BagView bag=ItemBag();
        ItemRow[] before=InventoryRows(bag);
        ItemRow primary=plan.Primary, material=plan.Material;
        ItemInventory.Selection(before,new[]{primary,material});
        CheckPair(bag,primary,material);
        ItemInventory.Candidate(ItemCandidates(bag),plan.Option);
        ItemRow preview=PreviewOutcome(bag,primary,material,plan.Option);
        plan.CheckOutcome(preview,ItemEffects(preview,false));
        ItemInventory.Candidate(ItemCandidates(bag),plan.Option);
        ItemRequest(bag,ItemAction.Combine,first:primary.Index+1,second:material.Index+1,third:plan.Option.Index,
            beforeDispatch:()=>CheckCombinationInputs(bag,primary,material,plan.Option));
        bag=ItemBag(bag);
        ItemRow[] after=InventoryRows(bag,eligibility:true);
        ItemRow result=ItemInventory.Combined(before,after,plan);
        plan.CheckOutcome(result,ItemEffects(result,false));
        CheckSlot(bag,result);
        return after;
    }
}
}
