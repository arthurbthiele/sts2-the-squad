using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace TheSquad;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.AllCharacters), MethodType.Getter)]
public static class AddToCharacterListPatch
{
    // Appended last on purpose: a card, relic or potion belongs to the first pool that lists it, so the
    // original characters' pools must come before the combined one for cards to keep their own frames and art.
    public static void Postfix(ref IEnumerable<CharacterModel> __result)
    {
        __result = __result.Append(ModelDb.Character<Squad>()).ToList();
    }
}
