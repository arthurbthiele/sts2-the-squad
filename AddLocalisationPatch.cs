using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

namespace TheSquad;

// Text is looked up by character id all over the game (titles, banter, event monologues, per-character relic
// names). Every line the body donor has is copied for the Squad, then the ones that name it are replaced.
[HarmonyPatch(typeof(LocManager), nameof(LocManager.GetTable))]
public static class AddLocalisationPatch
{
    private const string CHARACTERS_TABLE = "characters";

    private const string ANCIENTS_TABLE = "ancients";

    private static readonly Dictionary<string, string> OWN_CHARACTER_TEXT = new()
    {
        ["title"] = Squad.TITLE,
        ["titleObject"] = Squad.TITLE,
        ["shortTitle"] = Squad.SHORT_TITLE,
        ["description"] = Squad.DESCRIPTION,
        ["possessiveAdjective"] = "their",
        ["pronounObject"] = "them",
        ["pronounPossessive"] = "theirs",
        ["pronounSubject"] = "they"
    };

    private static readonly ConditionalWeakTable<LocTable, object> TABLES_ALREADY_EXTENDED = new();

    public static void Postfix(string name, LocTable __result)
    {
        if (!TABLES_ALREADY_EXTENDED.TryAdd(__result, name)) return;

        var textToAdd = new Dictionary<string, string>();

        foreach (var key in __result.Keys.ToList())
        {
            if (key.StartsWith(ArchitectDialoguePatch.TALK_KEY_PREFIX)) continue;
            var keyForSquad = ReplaceKeySegment(key, Squad.BodyDonorEntry, Squad.OwnEntry);
            if (keyForSquad == key) continue;
            textToAdd[keyForSquad] = __result.GetRawText(key);
        }

        if (name == CHARACTERS_TABLE)
        {
            foreach (var (keySuffix, text) in OWN_CHARACTER_TEXT)
            {
                textToAdd[$"{Squad.OwnEntry}.{keySuffix}"] = text;
            }
        }

        if (name == ANCIENTS_TABLE)
        {
            foreach (var (key, text) in ArchitectDialoguePatch.Text)
            {
                textToAdd[key] = text;
            }
        }

        __result.MergeWith(textToAdd);
    }

    private static string ReplaceKeySegment(string key, string segmentToReplace, string replacement)
    {
        var segments = key.Split('.');
        return string.Join('.', segments.Select((segment) => segment == segmentToReplace ? replacement : segment));
    }
}
