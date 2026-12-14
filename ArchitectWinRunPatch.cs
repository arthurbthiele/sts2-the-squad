using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;

namespace TheSquad;

// The Architect picks a conversation for the character being played, and the Squad has none. The event copes with
// that by offering Proceed straight away, but WinRun then reads the missing conversation's EndAttackers and throws,
// so a won run never ends. The stand-in ends the way Ironclad's conversations do: both sides attack.
[HarmonyPatch(typeof(TheArchitect), "WinRun")]
public static class ArchitectWinRunPatch
{
    public static void Prefix(ref AncientDialogue? ____dialogue)
    {
        ____dialogue ??= new AncientDialogue("") { EndAttackers = ArchitectAttackers.Both };
    }
}
