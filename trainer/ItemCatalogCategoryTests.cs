using System;
using System.Collections.Generic;

public static class ItemCatalogCategoryTests {
    static void Require(bool condition, string message) {
        if (!condition) throw new Exception(message);
    }

    static bool Matches(string resource, string category) {
        return ItemCatalog.MatchesCategory(ItemCatalog.Find(resource), category);
    }

    public static int Main() {
        Require(ItemCatalog.All.Length == 208, "The full resource-name catalog must remain accessible.");
        Require(string.Join("|", ItemCatalog.Categories) == "全部|攻击|远程攻击|格挡|回复|其他", "Filter order must follow the game buttons.");
        Require(Matches("ironSword", "攻击") && !Matches("ironSword", "远程攻击"), "Iron sword uses the attack action.");
        Require(Matches("magicRod", "远程攻击") && !Matches("magicRod", "攻击"), "Magic rod uses ranged attack.");
        Require(Matches("barrierWand", "格挡") && !Matches("barrierWand", "回复"), "Barrier wand grants block.");
        Require(Matches("potion", "回复") && !Matches("potion", "攻击"), "Potion has the heal action.");
        Require(Matches("dragonEye", "回复"), "Dragon eye grants regeneration, which belongs to the recovery filter.");
        Require(Matches("emptyTreasure", "格挡") && Matches("emptyTreasure", "攻击"), "Empty chest attacks and has gainState/block.");
        Require(Matches("butlerDrop", "格挡") && Matches("butlerDrop", "远程攻击"), "The Block effect option is case insensitive.");
        Require(!Matches("dollDrop", "格挡"), "Concentration|Block is a different effect option.");
        Require(!Matches("commanderSword", "格挡"), "An additional block action is a different effect from gainState/block.");
        Require(Matches("none", "其他"), "The actionless placeholder must remain findable.");
        Require(!Matches("ironSword", "missing") && !ItemCatalog.MatchesCategory(null, "全部"), "Unknown filters and missing entries must not match.");

        var filters = new HashSet<string>(ItemCatalog.Categories, StringComparer.Ordinal);
        Require(filters.Count == ItemCatalog.Categories.Length, "Filter labels must be unique.");
        foreach (var entry in ItemCatalog.All) {
            Require(ItemCatalog.MatchesCategory(entry, "全部"), "Missing from full catalog: " + entry.Resource);
            bool categorized = false;
            foreach (string category in filters) {
                if (category != "全部" && category != "其他" && ItemCatalog.MatchesCategory(entry, category)) categorized = true;
            }
            Require(categorized != ItemCatalog.MatchesCategory(entry, "其他"), "Fallback category mismatch: " + entry.Resource);
        }
        Console.WriteLine("Verified " + ItemCatalog.All.Length + " catalog entries and " + filters.Count + " filters.");
        return 0;
    }
}
