using System;
using Trainer;

public static class ReinforcementCategoryTests {
    static int checks;
    static void Check(bool value, string reason) {
        if (!value) throw new Exception(reason);
        checks++;
    }
    static ItemReinforceOption Roll(int id, float value) {
        return new ItemReinforceOption(null, 0, 0, 0, 0, id, value, 1, 1, 0, "");
    }
    public static void Main() {
        var attack = Roll(3, 5);
        var healing = Roll(5, 10);
        var cursor = Roll(9, 1.5f);
        var durability = Roll(55, 3);
        Check(ReinforcementCategories.Matches(attack, "攻击与连击", "  攻击 +5  "), "search the rolled attack value");
        Check(!ReinforcementCategories.Matches(attack, "攻击与连击", "+6"), "a different roll must not match");
        Check(!ReinforcementCategories.Matches(attack, "光标与判定", "攻击"), "category and query intersect");
        Check(ReinforcementCategories.Matches(healing, "防御与回复", "回血"), "find on-kill healing by common Chinese name");
        Check(ReinforcementCategories.Matches(healing, "攻击与连击", "击破"), "kill-triggered healing belongs in both groups");
        Check(ReinforcementCategories.Matches(cursor, "攻击与连击", "光标"), "attack speed tradeoff appears in attack");
        Check(ReinforcementCategories.Matches(cursor, "光标与判定", "光标"), "same roll appears in cursor controls");
        Check(ReinforcementCategories.Matches(durability, "耐久与回合", "破坏"), "find break prevention by either Chinese spelling");
        Check(!ReinforcementCategories.Matches(Roll(65, 1), "全部", ""), "fusion option never offered for ordinary reinforcement");
        Check(ReinforcementCategories.Matches(Roll(800, 1), "状态与特殊效果", "800"), "new effect IDs are still discoverable");
        foreach (int id in System.Linq.Enumerable.Range(0, 68)) {
            if (id == 65 || ReinforceNames.Template(id) == null) continue;
            Check(Array.Exists(ReinforcementCategories.All, name =>
                name != "全部" && ReinforcementCategories.Matches(Roll(id, 1), name, "")), "uncategorized known effect " + id);
        }
        Console.WriteLine("PASS " + checks + " reinforcement filter assertions");
    }
}
