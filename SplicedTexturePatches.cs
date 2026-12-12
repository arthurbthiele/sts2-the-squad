using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace TheSquad;

[HarmonyPatch]
public static class SplicedSelectPortraitPatch
{
    private static readonly string[] METHODS_THAT_SHOW_THE_UNLOCKED_PORTRAIT =
    {
        nameof(NCharacterSelectButton.Init),
        nameof(NCharacterSelectButton.DebugUnlock),
        nameof(NCharacterSelectButton.UnlockIfPossible)
    };

    public static IEnumerable<MethodBase> TargetMethods()
    {
        return METHODS_THAT_SHOW_THE_UNLOCKED_PORTRAIT.Select(
            (methodName) => AccessTools.DeclaredMethod(typeof(NCharacterSelectButton), methodName));
    }

    // The game's own property is typed as a compressed texture, which a texture built at runtime can't be, so the
    // portrait is swapped where it is shown instead.
    public static void Postfix(CharacterModel ____character, TextureRect ____icon)
    {
        if (____character is not Squad) return;
        if (____icon.Texture != ____character.CharacterSelectIcon) return;

        ____icon.Texture = SplicedTexture.Get("selectPortrait", (character) => character.CharacterSelectIcon);
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.IconTexture), MethodType.Getter)]
public static class SplicedIconTexturePatch
{
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Squad) return;

        __result = SplicedTexture.Get("icon", (character) => character.IconTexture);
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.IconOutlineTexture), MethodType.Getter)]
public static class SplicedIconOutlineTexturePatch
{
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Squad) return;

        __result = SplicedTexture.Get("iconOutline", (character) => character.IconOutlineTexture);
    }
}
