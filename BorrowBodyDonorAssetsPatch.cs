using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace TheSquad;

// The game derives every character asset path (visuals, icons, sounds, energy counter…) from the character's id.
// None exist for this character, so each of those paths is pointed at the body donor's asset instead.
[HarmonyPatch]
public static class BorrowBodyDonorAssetsPatch
{
    private static readonly HashSet<string> LOCALISATION_KEY_GETTERS = new()
    {
        nameof(CharacterModel.CharacterSelectTitle),
        nameof(CharacterModel.CharacterSelectDesc)
    };

    public static IEnumerable<MethodBase> TargetMethods()
    {
        return AccessTools.GetDeclaredProperties(typeof(CharacterModel))
            .Where((property) => property.PropertyType == typeof(string))
            .Where((property) => !LOCALISATION_KEY_GETTERS.Contains(property.Name))
            .Select((property) => property.GetGetMethod(nonPublic: true))
            .OfType<MethodInfo>()
            .Where((getter) => !getter.IsAbstract);
    }

    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is not Squad) return;

        __result = __result.Replace(Squad.OwnEntry.ToLowerInvariant(), Squad.BodyDonorEntry.ToLowerInvariant());
    }
}
