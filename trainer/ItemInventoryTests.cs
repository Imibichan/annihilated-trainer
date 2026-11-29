using System;
using System.Reflection;
using Trainer;

public static class ItemInventoryTests {
    static readonly object Session = new object();
    static int checks;
    static void Check(bool ok, string reason) {
        if (!ok) throw new Exception(reason);
        checks++;
    }
    static void Reject(Action action, string reason) {
        try { action(); }
        catch (InvalidOperationException) { checks++; return; }
        throw new Exception(reason);
    }
    static void RejectReadOnly(Action action) {
        try { action(); }
        catch (InvalidOperationException ex) {
            Check(ex.Message.Contains("只读"), "write must stop at the immutable session permission");
            return;
        }
        throw new Exception("readonly write reached inventory");
    }
    static ItemRow Row(int index, long instance, int uses = 4, string resource = "barrierWand") {
        return new ItemRow(Session, 9, instance, index, resource, uses, 1, 2, 1, "法杖");
    }
    static ItemReinforceOption Option(long instance, float value, int name = 1) {
        return new ItemReinforceOption(Session, 9, 12, instance, 3, name, value, 1, 1, 0, "");
    }
    static ItemRow Sword(int count, bool fused, bool primary, bool material) {
        return new ItemRow(Session,9,100,0,"ironSword",5,1,1,1,"剑",
            reinforceCount:count,combined:fused,nativePrimary:primary,nativeMaterial:material);
    }
    public static int Main() {
        var plain = Sword(0,false,true,true);
        var enhancedSword = Sword(1,false,true,true);
        var fusedSword = Sword(2,true,true,true);
        var forbidden = Sword(0,false,false,false);
        Check(plain.CanBePrimary && plain.CanBeMaterial && !plain.IsCultivated && plain.CultivationLabel=="未强化",
            "an eligible pristine iron sword can occupy either role");
        Check(!enhancedSword.CanBePrimary && enhancedSword.CanBeMaterial && enhancedSword.IsCultivated
            && enhancedSword.CultivationLabel=="已强化", "a strengthened sword can only be material even if native allows a base");
        Check(!fusedSword.CanBePrimary && fusedSword.CanBeMaterial && fusedSword.IsCultivated
            && fusedSword.CultivationLabel=="已合成", "fusion history takes precedence and does not disqualify native material");
        Check(!forbidden.CanBePrimary && !forbidden.CanBeMaterial && !forbidden.IsCultivated,
            "a pristine item still needs native eligibility");
        Check(!Sword(1,false,false,false).CanBeMaterial && !Sword(1,true,false,false).CanBeMaterial,
            "cultivation cannot override native rejection of a material");
        Reject(()=>ItemInventory.Selection(new[]{enhancedSword},new[]{plain}),"in-place reinforcement after selecting pristine sword accepted");
        Reject(()=>ItemInventory.Selection(new[]{Sword(1,true,true,true)},new[]{enhancedSword}),"in-place fusion history change accepted");
        Reject(()=>ItemInventory.Selection(new[]{Sword(3,true,true,true)},new[]{fusedSword}),"a later reinforcement of an already combined item accepted");
        ItemRow a=Row(0,100), b=Row(1,101), c=Row(2,105);
        var before=new[]{a,b,c};
        Check(ItemInventory.Selection(before,new[]{a,b}).Length==2, "two duplicate resources are distinct inventory items");
        Reject(()=>ItemInventory.Selection(before,new[]{a,Row(1,222)}), "stale second target admitted");
        Reject(()=>ItemInventory.Selection(before,new[]{a,a}), "same instance selected twice");
        Reject(()=>ItemInventory.Selection(before,new[]{new ItemRow(new object(),9,100,0,"barrierWand",4,1,2,1,"法杖")}), "closed session token accepted");
        Reject(()=>ItemInventory.Selection(before,new[]{new ItemRow(Session,8,100,0,"barrierWand",4,1,2,1,"法杖")}), "changed inventory accepted");
        Reject(()=>ItemInventory.Selection(before,new[]{Row(0,100,3)}), "stale durability accepted");
        Reject(()=>ItemInventory.Selection(before,new[]{Row(2,101)}), "moved item accepted");
        ItemRow reused=new ItemRow(Session,9,100,0,"barrierWand",4,1,2,1,"法杖",27,8);
        ItemRow older=new ItemRow(Session,9,100,0,"barrierWand",4,1,2,1,"法杖",27,6);
        Reject(()=>ItemInventory.Selection(new[]{reused},new[]{older}),"reused item address with identical fields after removal/insert accepted");
        Check(ItemInventory.Added(before,new[]{Row(0,120),Row(1,100),Row(2,101),Row(3,105)},"barrierWand").Instance==120,"addition located by identity after reorder");
        Reject(()=>ItemInventory.Added(before,new[]{a,b,c,Row(3,120,4,"avoidCloak")},"barrierWand"),"wrong added template accepted");
        Reject(()=>ItemInventory.Added(before,new[]{a,b,Row(2,122),Row(3,120)},"barrierWand"),"lost bystander masked by increasing count");
        ItemInventory.Removed(before,new[]{a,Row(1,105)},b);
        Reject(()=>ItemInventory.Removed(before,new[]{a,Row(1,101)},b),"deleting another instance of the same item reported success");
        ItemInventory.Durability(before,new[]{a,Row(1,101,8),c},b,8);
        Reject(()=>ItemInventory.Durability(before,new[]{Row(0,100,8),b,c},b,8),"writing to an identical neighbor reported success");
        ItemInventory.Candidate(new[]{Option(55,40)},Option(55,40));
        Reject(()=>ItemInventory.Candidate(new[]{Option(56,40)},Option(55,40)),"candidate index reused for another object");
        Reject(()=>ItemInventory.Candidate(new[]{Option(55,41)},Option(55,40)),"changed roll accepted");
        bool initialized=false;
        Func<ItemReinforceOption[]> initialize=delegate { initialized=true; return new[]{Option(80,0,65)}; };
        try {
            ItemInventory.FusionOption(new[]{Option(55,5,3)},initialize);
            throw new Exception("combination preview replaced existing campfire offers without confirmation");
        } catch (ItemCombinationOptionsRequiredException) {
            Check(!initialized,"preview preserves an existing nonempty campfire pool");
        }
        var available=Option(44,0,65);
        Check(ItemInventory.FusionOption(new[]{available},initialize)==available && !initialized,
            "preview can use the present fusion option without rerolling");
        Check(ItemInventory.FusionOption(new ItemReinforceOption[0],initialize).Instance==80 && initialized,
            "empty candidate pool can initialize a first fusion option");
        ItemInventory.AppliedRoll(Option(101,40),Option(55,40));
        Reject(()=>ItemInventory.AppliedRoll(Option(101,41),Option(55,40)),"newly created item has a different rolled value");
        Reject(()=>ItemInventory.AppliedRoll(Option(101,40,12),Option(55,40)),"new item has a different reinforcement with the same value");
        string[] ironSwordEffects={"武器夺取"};
        string[] original=ItemInventory.DisplayLines(ironSwordEffects,null);
        Check(original.Length==1 && original[0]=="武器夺取","plain iron sword keeps innate effects without a reinforcement section");
        Check(ItemInventory.DisplayLines(ironSwordEffects,new ItemReinforceOption[0]).Length==1,"empty reinforcement history adds no detail line");
        string[] enhanced=ItemInventory.DisplayLines(ironSwordEffects,new[]{Option(99,5,3)});
        Check(enhanced.Length==2 && enhanced[0]=="武器夺取" && enhanced[1]=="强化　攻击效果 +5",
            "iron sword detail shows its actual rolled reinforcement alongside its innate effect");
        var preview=new ItemCombination(a,b,Option(56,40,65),Row(0,300,8),new[]{"effect A"});
        var result=ItemInventory.Combined(before,new[]{Row(0,310,8),Row(1,105)},preview);
        Check(result.Instance==310 && preview.Summary.Contains("8"),"combined item identified and named in preview");
        Reject(()=>ItemInventory.Combined(before,new[]{Row(0,310,8),Row(1,101)},preview),"material survives while bystander disappears");
        Reject(()=>ItemInventory.Combined(before,new[]{Row(0,310,7),Row(1,105)},preview),"game result differs from preview");
        Reject(()=>preview.CheckOutcome(Row(0,310,8),new[]{"effect B"}),"same effect count with wrong effects accepted");
        var ro=(Bridge)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Bridge));
        typeof(Bridge).GetField("inspectOnly",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(ro,true);
        RejectReadOnly(()=>ro.SetItemDurability(null,10));
        RejectReadOnly(()=>ro.DeleteItems(null));
        RejectReadOnly(()=>ro.AddCatalogItem("barrierWand"));
        RejectReadOnly(()=>ro.ReadItemReinforcements());
        RejectReadOnly(()=>ro.GenerateReinforcedItem(null,null));
        RejectReadOnly(()=>ro.PreviewItemCombination(null,null));
        RejectReadOnly(()=>ro.ApplyItemCombination(null));
        Console.WriteLine("PASS " + checks + " inventory assertions");
        return 0;
    }
}
