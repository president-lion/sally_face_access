using HarmonyLib;
using Il2CppAC;

namespace SallyFaceAccess;

/// <summary>
/// Announces achievements. The game unlocks one by running its asset list "ACH_&lt;ep&gt;_&lt;NAME&gt;"
/// (which calls the platform's unlock, or shows the in-game "ACHIEVEMENT" tray); the tray is a
/// picture, and the platform's popup is not spoken either. The title and description come from
/// the game's own achievement pages, so they are in the game's language.
/// </summary>
internal static class Achievements
{
    // ACH list -> (title line, description line) from the Achievements pages.
    private static readonly Dictionary<string, (int Title, int Text)> Lines = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ACH_1_PONY"] = (1052, 1053), ["ACH_1_SLEEPY"] = (1055, 1056), ["ACH_1_SHITTY"] = (1058, 1059),
        ["ACH_1_METAL"] = (1061, 1062), ["ACH_1_EYE"] = (1064, 1065), ["ACH_1_LISA"] = (1067, 1068),
        ["ACH_1_WRETCHED"] = (1070, 1071),
        ["ACH_2_CONJURE"] = (1227, 1228), ["ACH_2_DEVOUR"] = (1230, 1231), ["ACH_2_ADDISON"] = (1233, 1234),
        ["ACH_2_UNSEEN"] = (1236, 1237), ["ACH_2_BOX"] = (1239, 1240), ["ACH_2_BUDS"] = (1242, 1243),
        ["ACH_2_PROV"] = (1245, 1246),
        ["ACH_3_bologna"] = (2482, 2483), ["ACH_3_potato"] = (2485, 2486), ["ACH_3_atonement"] = (2488, 2489),
        ["ACH_3_messenger"] = (2491, 2492), ["ACH_3_clumpy"] = (2494, 2495), ["ACH_3_premonition"] = (2497, 2498),
        ["ACH_3_pages"] = (2500, 2501),
        ["ACH_4_SUFFER"] = (4237, 4238), ["ACH_4_CATCHUP"] = (4240, 4241), ["ACH_4_BROS"] = (4243, 4244),
        ["ACH_4_TEETH"] = (4246, 4247), ["ACH_4_MELODIES"] = (4249, 4250), ["ACH_4_DESTROYER"] = (4252, 4253),
        ["ACH_4_FATE"] = (4255, 4256),
        ["ACH_5_END"] = (6036, 6037), ["ACH_5_GOOD"] = (6039, 6040), ["ACH_5_SEEK"] = (6042, 6043),
        ["ACH_5_VESTIGE"] = (6045, 6046), ["ACH_5_DOG"] = (6048, 6049), ["ACH_5_DEATH"] = (6051, 6052),
        ["ACH_5_EP"] = (6054, 6055),
    };

    private const int AchievementWord = 6931; // "ACHIEVEMENT", the tray's heading

    private static string _last;
    private static float _lastAt;

    public static void Started(string listName)
    {
        if (listName == null || !Lines.TryGetValue(listName, out var l)) return;
        // One run can pass through here more than once (a list started from two places).
        var now = UnityEngine.Time.unscaledTime;
        if (listName == _last && now - _lastAt < 10f) return;
        _last = listName;
        _lastAt = now;
        var word = GameText.Line(AchievementWord) ?? "Achievement";
        var title = GameText.Line(l.Title);
        if (string.IsNullOrEmpty(title)) return;
        var text = GameText.Line(l.Text);
        Log.Info("Achievement", listName);
        Speech.Say(TextClean.JoinSentences(new[] { $"{TitleCase(word)}: {title}", text }), interrupt: false);
    }

    // "ACHIEVEMENT" -> "Achievement": capitals are spelled out by some voices.
    private static string TitleCase(string s) =>
        s.Length > 1 && s.ToUpperInvariant() == s ? s[0] + s[1..].ToLowerInvariant() : s;

    private static void Seen(ActionRunActionList a)
    {
        if (a == null || a.isRunning || a.listSource != ActionRunActionList.ListSource.AssetFile) return;
        var asset = a.invActionList;
        if (asset != null) Started(asset.name);
    }

    [HarmonyPatch(typeof(ActionRunActionList), nameof(ActionRunActionList.Run))]
    private static class RunList
    {
        private static void Prefix(ActionRunActionList __instance)
        {
            try { Seen(__instance); }
            catch (Exception ex) { Log.Once("Achievements", ex); }
        }
    }

    // A skipped cutscene runs its actions' Skip() instead: an episode's last unlock is often in one.
    [HarmonyPatch(typeof(ActionRunActionList), nameof(ActionRunActionList.Skip))]
    private static class SkipList
    {
        private static void Prefix(ActionRunActionList __instance)
        {
            try { Seen(__instance); }
            catch (Exception ex) { Log.Once("Achievements.Skip", ex); }
        }
    }
}

/// <summary>The game's own text by line ID, in the language the game is set to.</summary>
internal static class GameText
{
    public static string Line(int id)
    {
        var line = KickStarter.speechManager?.GetLine(id);
        if (line == null) return null;
        var lang = Options.GetLanguage();
        var text = lang > 0 && line.translationText != null && lang - 1 < line.translationText.Count
            && !string.IsNullOrEmpty(line.translationText[lang - 1]) ? line.translationText[lang - 1] : line.text;
        return TextClean.Clean(text);
    }
}
