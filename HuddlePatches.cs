using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace TheSquad;

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.CreateVisuals))]
public static class AddHuddleMembersPatch
{
    public static void Postfix(CharacterModel __instance, NCreatureVisuals __result)
    {
        if (__instance is not Squad) return;

        Huddle.AddMembers(__result);
    }
}

[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
public static class AnimateHuddleMembersPatch
{
    public static void Postfix(NCreature __instance)
    {
        if (__instance.Entity?.Player?.Character is not Squad) return;

        Huddle.AnimateMembers(__instance, __instance.Entity);
    }
}

[HarmonyPatch(typeof(NCreature), nameof(NCreature.SetAnimationTrigger))]
public static class ForwardAnimationTriggerToHuddlePatch
{
    public static void Postfix(NCreature __instance, string trigger)
    {
        Huddle.ForwardAnimationTrigger(__instance, trigger);
    }
}
