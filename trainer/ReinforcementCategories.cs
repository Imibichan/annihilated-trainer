using System;

namespace Trainer {
public static class ReinforcementCategories {
    public static readonly string[] All = {
        "全部", "攻击与连击", "光标与判定", "防御与回复", "耐久与回合", "状态与特殊效果"
    };

    static string SearchText(string text) {
        return text.Replace("恢复HP", "治疗").Replace("回复", "治疗").Replace("回血", "治疗")
            .Replace("破坏", "损坏").Replace("偷取", "夺取").Replace("使用次数", "耐久");
    }

    public static bool Matches(ItemReinforceOption option, string category, string query) {
        if (option == null || option.Fusion) return false;
        if (category != All[0] && !ReinforceNames.InGroup(option.NameId, category)) return false;
        if (String.IsNullOrWhiteSpace(query)) return true;

        string display = option.ToString();
        string normalized = SearchText(display);
        foreach (string word in query.Split((char[])null, StringSplitOptions.RemoveEmptyEntries)) {
            if (display.IndexOf(word, StringComparison.OrdinalIgnoreCase) < 0 &&
                normalized.IndexOf(SearchText(word), StringComparison.OrdinalIgnoreCase) < 0) return false;
        }
        return true;
    }
}
}
