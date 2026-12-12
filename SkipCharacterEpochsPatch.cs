using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Saves.Managers;

namespace TheSquad;

// These look up the timeline epochs belonging to the character being played, and throw for a character that
// has none.
[HarmonyPatch]
public static class SkipCharacterEpochsPatch
{
    private static readonly string[] CHARACTER_EPOCH_METHODS =
    {
        "ObtainCharUnlockEpoch",
        "CheckFifteenElitesDefeatedEpoch",
        "CheckFifteenBossesDefeatedEpoch"
    };

    public static IEnumerable<MethodBase> TargetMethods()
    {
        return CHARACTER_EPOCH_METHODS.Select(
            (methodName) => AccessTools.DeclaredMethod(typeof(ProgressSaveManager), methodName));
    }

    public static bool Prefix(Player localPlayer)
    {
        return localPlayer.Character is not Squad;
    }
}
