using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace TheSquad;

// The icon shown in the top bar during a run and on the stats screen is a small scene per character.
[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.Icon), MethodType.Getter)]
public static class SplicedIconPatch
{
    // The body donor's icon stays as the root so the spliced one is laid out exactly where the game expects an
    // icon, but nothing of the donor's is drawn: the other icons have different outlines, and it would show
    // through the gaps.
    public static void Postfix(CharacterModel __instance, Control __result)
    {
        if (__instance is not Squad) return;

        __result.SelfModulate = Colors.Transparent;
        foreach (var donorChild in __result.GetChildren().OfType<CanvasItem>())
        {
            donorChild.Visible = false;
        }

        var characterIcons = Squad.CombinedCharacters.Select((character) => character.Icon).ToList();
        __result.AddChild(SplicedControl.CreateFromMatchingStrips(characterIcons));
    }
}
