using System;
using System.Collections.Generic;
using System.Linq;

namespace Trainer {

public sealed class ItemRow {
    internal readonly object Session;
    internal readonly long Bag, Instance, Collection;
    internal readonly int Revision;
    readonly int reinforceCount;
    readonly bool combined;
    public readonly int Index, UseLimit, AttackCount, Rarity, Rank;
    public readonly string Resource, Name, TypeName;
    public readonly bool CanBePrimary, CanBeMaterial;
    public bool IsCultivated { get { return reinforceCount > 0 || combined; } }
    public string CultivationLabel { get { return combined ? "已合成" : IsCultivated ? "已强化" : "未强化"; } }

    internal ItemRow(object session, long bag, long instance, int index, string resource,
                     int useLimit, int attackCount, int rarity, int rank, string typeName,
                     long collection = 0, int revision = 0, int reinforceCount = 0, bool combined = false,
                     bool nativePrimary = false, bool nativeMaterial = false) {
        Session = session; Bag = bag; Instance = instance; Index = index;
        Resource = resource; UseLimit = useLimit; AttackCount = attackCount;
        Rarity = rarity; Rank = rank; TypeName = typeName;
        Collection = collection; Revision = revision;
        this.reinforceCount = reinforceCount; this.combined = combined;
        CanBePrimary = nativePrimary && !IsCultivated; CanBeMaterial = nativeMaterial;
        CatalogEntry entry = ItemCatalog.Find(resource);
        Name = entry == null ? ItemNames.Of(resource) : entry.Name;
    }
    internal bool SameData(ItemRow other, bool includeUses = true) {
        return Resource == other.Resource && (!includeUses || UseLimit == other.UseLimit)
            && AttackCount == other.AttackCount && Rarity == other.Rarity && Rank == other.Rank
            && TypeName == other.TypeName && reinforceCount == other.reinforceCount && combined == other.combined;
    }
    public override string ToString() { return (Index + 1) + ". " + Name + "　耐久 " + UseLimit; }
}

public sealed class ItemReinforceOption {
    internal const int CombinationName = 65;
    internal readonly object Session;
    internal readonly long Bag, List, Instance;
    internal readonly int Index, NameId, Rarity, Rank, State;
    internal readonly float Value;
    internal readonly string Format;
    internal ItemReinforceOption(object session, long bag, long list, long instance, int index,
                                 int name, float value, int rarity, int rank, int state, string format) {
        Session = session; Bag = bag; List = list; Instance = instance; Index = index;
        NameId = name; Value = value; Rarity = rarity; Rank = rank; State = state; Format = format;
    }
    internal bool Fusion { get { return NameId == CombinationName || (Format ?? "").Contains("hasNoPreventItemCombinationEffect"); } }
    internal bool SameRoll(ItemReinforceOption other) {
        return other != null && NameId == other.NameId && Value == other.Value && Rarity == other.Rarity
            && Rank == other.Rank && State == other.State && Format == other.Format;
    }
    internal string Description { get {
        return ReinforceNames.Render(NameId, Value) ?? ("词条 " + NameId + "　数值 " + Value);
    } }
    public override string ToString() { return Description + "　〔稀有度 " + Rarity + "〕"; }
}

public sealed class ItemCombination {
    internal readonly ItemRow Primary, Material, Outcome;
    internal readonly ItemReinforceOption Option;
    readonly string[] effects;
    internal ItemCombination(ItemRow primary, ItemRow material, ItemReinforceOption option,
                             ItemRow outcome, string[] effects) {
        Primary = primary; Material = material; Option = option; Outcome = outcome;
        this.effects = (string[])effects.Clone();
    }
    public string Summary { get {
        return "基础　" + Primary + "\r\n消耗材料　" + Material + "\r\n成品　" + Outcome.Name
            + "　耐久 " + Outcome.UseLimit + "　攻击次数 " + Outcome.AttackCount + "　词条数 " + effects.Length;
    } }
    internal void CheckOutcome(ItemRow outcome, string[] actualEffects) {
        if (!Outcome.SameData(outcome) || !effects.SequenceEqual(actualEffects))
            throw new InvalidOperationException("游戏返回的成品与确认时的预览有差异，请重新读取背包。");
    }
}

public sealed class ItemCombinationOptionsRequiredException : InvalidOperationException {
    public ItemCombinationOptionsRequiredException()
        : base("当前强化候选没有合成项。刷新会替换游戏里现有的篝火强化候选。") {}
}

internal static class ItemInventory {
    internal static ItemReinforceOption FusionOption(ItemReinforceOption[] pool, Func<ItemReinforceOption[]> initialize) {
        bool hasExistingOffers = pool.Length > 0;
        if (!hasExistingOffers) pool = initialize();
        ItemReinforceOption fusion = Array.Find(pool,x=>x.Fusion);
        if (fusion != null) return fusion;
        if (hasExistingOffers) throw new ItemCombinationOptionsRequiredException();
        throw new InvalidOperationException("游戏没有提供可用的合成选项。");
    }
    internal static string[] DisplayLines(string[] effects, ItemReinforceOption[] history) {
        if (history == null || history.Length == 0) return effects;
        return effects.Concat(history.Select(roll => "强化　" + roll.Description)).ToArray();
    }
    internal static InvalidOperationException Stale() {
        return new InvalidOperationException("背包、槽位或道具已变化，请重新读取背包后再选择。");
    }
    internal static ItemRow[] Selection(ItemRow[] current, ItemRow[] selected) {
        if (selected == null || selected.Length == 0) throw new InvalidOperationException("请先选择道具。");
        var seen = new HashSet<long>();
        foreach (ItemRow row in selected) {
            if (row == null || !seen.Add(row.Instance)) throw Stale();
            ItemRow match = Array.Find(current, x => x.Index == row.Index);
            if (match == null || row.Session != match.Session || row.Bag != match.Bag
                || row.Collection != match.Collection || row.Revision != match.Revision
                || row.Instance != match.Instance || !row.SameData(match)) throw Stale();
        }
        return (ItemRow[])selected.Clone();
    }
    internal static void Candidate(ItemReinforceOption[] current, ItemReinforceOption expected) {
        if (expected != null && current.Any(x => x.Index == expected.Index && x.Session == expected.Session
            && x.Bag == expected.Bag && x.List == expected.List && x.Instance == expected.Instance
            && x.SameRoll(expected))) return;
        throw new InvalidOperationException("强化候选已变化，请刷新强化选项再选择。");
    }
    internal static void AppliedRoll(ItemReinforceOption applied, ItemReinforceOption selected) {
        if (applied == null || applied.NameId != selected.NameId || applied.Value != selected.Value)
            throw new InvalidOperationException("新道具的实际强化词条或数值与所选项不符，请检查背包。");
    }
    static bool SameItem(ItemRow left, ItemRow right) {
        return left.Session == right.Session && left.Bag == right.Bag && left.Instance == right.Instance;
    }
    // Items may move after removal or insertion. Compare the surviving objects independently of slots.
    static ItemRow[] Remainder(ItemRow[] before, ItemRow[] after, params ItemRow[] excluded) {
        var remaining = new List<ItemRow>(after);
        foreach (ItemRow row in before) {
            if (excluded.Any(x => SameItem(row,x))) continue;
            int i = remaining.FindIndex(x => SameItem(row,x) && row.SameData(x));
            if (i < 0) throw Stale();
            remaining.RemoveAt(i);
        }
        return remaining.ToArray();
    }
    internal static ItemRow Added(ItemRow[] before, ItemRow[] after, string resource) {
        var added = Remainder(before, after);
        if (added.Length != 1 || added[0].Resource != resource || before.Any(x => SameItem(x,added[0])))
            throw new InvalidOperationException("未读到唯一匹配的新道具，请检查游戏背包。");
        return added[0];
    }
    internal static void Removed(ItemRow[] before, ItemRow[] after, ItemRow target) {
        if (Remainder(before, after, target).Length != 0)
            throw new InvalidOperationException("无法确认所选道具已删除，请重新读取背包。");
    }
    internal static void Durability(ItemRow[] before, ItemRow[] after, ItemRow target, int expected) {
        var changed = Remainder(before, after, target);
        if (changed.Length != 1 || !SameItem(target,changed[0]) || !target.SameData(changed[0],false)
            || changed[0].UseLimit != expected)
            throw new InvalidOperationException("所选道具的耐久与写入值不符，请检查背包。");
    }
    internal static ItemRow Combined(ItemRow[] before, ItemRow[] after, ItemCombination plan) {
        var changed = Remainder(before,after,plan.Primary,plan.Material);
        if (changed.Length != 1 || SameItem(changed[0],plan.Material)
            || changed[0].Bag != plan.Primary.Bag || changed[0].Session != plan.Primary.Session
            || !plan.Outcome.SameData(changed[0]))
            throw new InvalidOperationException("无法确认材料已消耗且成品与预览相符，请重新读取背包。");
        return changed[0];
    }
}
}
