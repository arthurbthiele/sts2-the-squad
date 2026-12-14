using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace TheSquad;

// The Squad is drawn as every character standing in a clump: the body donor in the middle, where
// the game expects the character to be, and the others overlapping it on either side.
public static class Huddle
{
    private const string IDLE_ANIMATION = "idle_loop";
    private const float SPACING_BETWEEN_MEMBERS_PX = 55f;

    private static readonly ConditionalWeakTable<NCreatureVisuals, CharacterModel> CHARACTER_BY_MEMBER_VISUALS = new();

    private static readonly ConditionalWeakTable<NCreature, List<CreatureAnimator>> ANIMATORS_BY_CREATURE = new();

    public static void AddMembers(NCreatureVisuals donorVisuals)
    {
        var members = Squad.CombinedCharacters
            .Where((character) => character != Squad.BodyDonor)
            .ToList();

        for (var memberIndex = 0; memberIndex < members.Count; memberIndex++)
        {
            var memberVisuals = members[memberIndex].CreateVisuals();
            memberVisuals.Position = new Vector2(GetHorizontalOffsetPx(memberIndex), 0f);
            memberVisuals.Ready += () => StartIdling(memberVisuals);
            CHARACTER_BY_MEMBER_VISUALS.Add(memberVisuals, members[memberIndex]);

            donorVisuals.AddChild(memberVisuals);
            donorVisuals.MoveChild(memberVisuals, 0);
        }
    }

    public static void AnimateMembers(NCreature creatureNode, Creature creature)
    {
        var animators = new List<CreatureAnimator>();
        foreach (var memberVisuals in creatureNode.Visuals.GetChildren().OfType<NCreatureVisuals>())
        {
            if (memberVisuals.SpineBody == null) continue;
            if (!CHARACTER_BY_MEMBER_VISUALS.TryGetValue(memberVisuals, out var member)) continue;
            animators.Add(member.GenerateAnimator(memberVisuals.SpineBody, creature));
        }

        ANIMATORS_BY_CREATURE.AddOrUpdate(creatureNode, animators);
    }

    public static void ForwardAnimationTrigger(NCreature creatureNode, string trigger)
    {
        if (!ANIMATORS_BY_CREATURE.TryGetValue(creatureNode, out var animators)) return;

        foreach (var animator in animators)
        {
            animator.SetTrigger(trigger);
        }
    }

    public static IEnumerable<(CharacterModel Character, NCreatureVisuals Visuals)> FindBodies(NCreature creatureNode)
    {
        yield return (Squad.BodyDonor, creatureNode.Visuals);

        foreach (var memberVisuals in creatureNode.Visuals.GetChildren().OfType<NCreatureVisuals>())
        {
            if (CHARACTER_BY_MEMBER_VISUALS.TryGetValue(memberVisuals, out var member)) yield return (member, memberVisuals);
        }
    }

    // Members alternate left and right of the donor, each pair further out than the last.
    private static float GetHorizontalOffsetPx(int memberIndex)
    {
        var stepsFromDonor = memberIndex / 2 + 1;
        var direction = memberIndex % 2 == 0 ? -1 : 1;
        return direction * stepsFromDonor * SPACING_BETWEEN_MEMBERS_PX;
    }

    private static void StartIdling(NCreatureVisuals memberVisuals)
    {
        IgnoreMouse(memberVisuals);
        memberVisuals.SpineBody?.GetAnimationState().SetAnimation(IDLE_ANIMATION);
    }

    // Each body brings its own bounds control, which would otherwise swallow hovers meant for the creature.
    private static void IgnoreMouse(Node node)
    {
        if (node is Control control) control.MouseFilter = Control.MouseFilterEnum.Ignore;

        foreach (var child in node.GetChildren())
        {
            IgnoreMouse(child);
        }
    }
}
