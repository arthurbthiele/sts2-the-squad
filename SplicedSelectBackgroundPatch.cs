using System.Reflection;
using System.Reflection.Emit;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.Blitz;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.Dread;

namespace TheSquad;

// Every character select screen builds the big background the same way: read the character's background scene
// path, fetch the scene, instantiate it. Those two calls are swapped for the ones below, which hand back a
// background made of a strip of every character's when the character is the Squad.
[HarmonyPatch]
public static class SplicedSelectBackgroundPatch
{
    // How far across their own backgrounds the characters' faces are painted, as a fraction of the background's
    // width.
    private const float FACE_POSITION = 0.72f;

    private static readonly Type[] SCREENS_WITH_A_BACKGROUND =
    {
        typeof(NCharacterSelectScreen),
        typeof(NMultiplayerLoadGameScreen),
        typeof(NBlitzScreen),
        typeof(NDreadScreen)
    };

    private static readonly MethodInfo BACKGROUND_PATH_GETTER =
        AccessTools.PropertyGetter(typeof(CharacterModel), nameof(CharacterModel.CharacterSelectBg));

    private static readonly MethodInfo GET_BACKGROUND_PATH =
        AccessTools.DeclaredMethod(typeof(SplicedSelectBackgroundPatch), nameof(GetBackgroundPath));

    private static readonly MethodInfo INSTANTIATE_BACKGROUND =
        AccessTools.DeclaredMethod(typeof(SplicedSelectBackgroundPatch), nameof(InstantiateBackground));

    private static bool nextBackgroundIsForSquad;

    public static IEnumerable<MethodBase> TargetMethods()
    {
        return SCREENS_WITH_A_BACKGROUND
            .SelectMany((screen) => screen.GetNestedTypes(AccessTools.all).Prepend(screen))
            .SelectMany((type) => AccessTools.GetDeclaredMethods(type))
            .Where((method) => !method.ContainsGenericParameters && method.GetMethodBody() != null)
            .Where(ReadsBackgroundPath);
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var isAwaitingInstantiate = false;
        foreach (var instruction in instructions)
        {
            if (instruction.Calls(BACKGROUND_PATH_GETTER))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = GET_BACKGROUND_PATH;
                isAwaitingInstantiate = true;
            }
            else if (isAwaitingInstantiate && instruction.operand is MethodInfo { Name: nameof(PackedScene.Instantiate) })
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = INSTANTIATE_BACKGROUND;
                isAwaitingInstantiate = false;
            }

            yield return instruction;
        }
    }

    public static string GetBackgroundPath(CharacterModel character)
    {
        nextBackgroundIsForSquad = character is Squad;
        return character.CharacterSelectBg;
    }

    public static Control InstantiateBackground(PackedScene scene, PackedScene.GenEditState editState)
    {
        if (!nextBackgroundIsForSquad) return scene.Instantiate<Control>(editState);

        nextBackgroundIsForSquad = false;
        var characterBackgrounds = Squad.CombinedCharacters
            .Select((character) => PreloadManager.Cache.GetScene(character.CharacterSelectBg).Instantiate<Control>(editState))
            .ToList();
        return SplicedControl.CreateFromFocalStrips(characterBackgrounds, FACE_POSITION);
    }

    private static bool ReadsBackgroundPath(MethodBase method)
    {
        return PatchProcessor.ReadMethodBody(method).Any((instruction) => Equals(instruction.Value, BACKGROUND_PATH_GETTER));
    }
}
