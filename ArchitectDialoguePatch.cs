using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;

namespace TheSquad;

// The Architect only talks to characters it has a conversation for, and WinRun throws for one it doesn't.
// The game finds each line's text and speaker from these keys: ".ancient" lines are the Architect's, ".char" lines
// the player's, and ".next" labels the button that moves on from a line.
[HarmonyPatch(typeof(TheArchitect), "DefineDialogues")]
public static class ArchitectDialoguePatch
{
    public const string TALK_KEY_PREFIX = "THE_ARCHITECT.talk.";

    private static readonly string DIALOGUE_KEY = $"{TALK_KEY_PREFIX}{Squad.OwnEntry}.0";

    public static Dictionary<string, string> Text => new()
    {
        [$"{DIALOGUE_KEY}-0.ancient"] = "Huh. There usually aren't this many of you.",
        [$"{DIALOGUE_KEY}-0.next"] = "Everyone answers at once",
        [$"{DIALOGUE_KEY}-1.char"] =
            string.Join("\n", INTERRUPTIONS.Select((interruption) => interruption.Text)),
        [$"{DIALOGUE_KEY}-1.next"] = "Wait for a verdict",
        [$"{DIALOGUE_KEY}-2.ancient"] = "You know, I have no idea what any of you are saying."
    };

    private static readonly (string CharacterEntry, string Text)[] INTERRUPTIONS =
    {
        ("IRONCLAD", "Enemy... kill..."),
        ("NECROBINDER", "ARCHITECT! You killed my par—"),
        ("REGENT", "You there, commoner! Is this the t—"),
        ("DEFECT", "<random garbled lines>"),
        ("SILENT", "..."),
        ("FOOL", "“Cho!”")
    };

    public static Dictionary<string, string> InterruptionsByCharacter =>
        INTERRUPTIONS.ToDictionary((interruption) => interruption.CharacterEntry, (interruption) => interruption.Text);

    public static int InterruptionOrder(string characterEntry)
    {
        return Array.FindIndex(INTERRUPTIONS, (interruption) => interruption.CharacterEntry == characterEntry);
    }

    public static void Postfix(AncientDialogueSet __result)
    {
        __result.CharacterDialogues[Squad.OwnEntry] = new[]
        {
            new AncientDialogue("", "", "") { IsRepeating = true, EndAttackers = ArchitectAttackers.Architect }
        };
    }
}
