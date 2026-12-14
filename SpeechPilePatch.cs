using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;

namespace TheSquad;

// When the Squad answers the Architect, every member talks at once from above their own body, so the bubbles pile
// up. Each interruption lands a little lower than the last, so the earlier ones peek out above it.
// The single-bubble line from ArchitectDialoguePatch is the fallback when the bodies can't be found.
[HarmonyPatch(typeof(TheArchitect), "ShowSpeechBubble")]
public static class SpeechPilePatch
{
    private const double SECONDS_BETWEEN_INTERRUPTIONS = 0.25;

    private const double SECONDS_TO_DISPLAY = 999_999_999;

    private const float DROP_PER_INTERRUPTION_PX = 55f;

    private static readonly Func<Creature, Vector2> GET_CREATURE_SPEECH_POSITION =
        AccessTools.MethodDelegate<Func<Creature, Vector2>>(
            AccessTools.DeclaredMethod(typeof(NSpeechBubbleVfx), "GetCreatureSpeechPosition"));

    private static readonly List<NSpeechBubbleVfx> CURRENT_PILE = new();

    private static int _pileGeneration;

    private record Interruption(string Text, VfxColor Color, float HorizontalOffsetPx);

    public static bool Prefix(TheArchitect __instance, AncientDialogueLine line, Creature speaker)
    {
        ClearPile();
        if (line.Speaker != AncientDialogueSpeaker.Character || __instance.Owner?.Character is not Squad) return true;

        var creatureNode = NCombatRoom.Instance?.GetCreatureNode(speaker);
        if (creatureNode == null) return true;

        var donorX = creatureNode.Visuals.GlobalPosition.X;
        var interruptions = Huddle.FindBodies(creatureNode)
            .Where((body) => ArchitectDialoguePatch.InterruptionsByCharacter.ContainsKey(body.Character.Id.Entry))
            .OrderBy((body) => ArchitectDialoguePatch.InterruptionOrder(body.Character.Id.Entry))
            .Select((body) => new Interruption(
                ArchitectDialoguePatch.InterruptionsByCharacter[body.Character.Id.Entry],
                body.Character.SpeechBubbleColor,
                body.Visuals.GlobalPosition.X - donorX))
            .ToList();
        if (interruptions.Count == 0) return true;

        TaskHelper.RunSafely(BuildPile(interruptions, speaker));
        return false;
    }

    private static async Task BuildPile(List<Interruption> interruptions, Creature speaker)
    {
        var generation = _pileGeneration;
        var vfxContainer = speaker.GetVfxContainer();
        if (vfxContainer == null) return;

        var squadMouthPosition = GET_CREATURE_SPEECH_POSITION(speaker);

        for (var interruptionIndex = 0; interruptionIndex < interruptions.Count; interruptionIndex++)
        {
            if (generation != _pileGeneration || !GodotObject.IsInstanceValid(vfxContainer)) return;

            var interruption = interruptions[interruptionIndex];
            var dropPx = interruptionIndex * DROP_PER_INTERRUPTION_PX;

            var bubble = NSpeechBubbleVfx.Create(
                interruption.Text,
                DialogueSide.Left,
                squadMouthPosition + new Vector2(interruption.HorizontalOffsetPx, dropPx),
                SECONDS_TO_DISPLAY,
                interruption.Color);
            if (bubble == null) return;

            vfxContainer.AddChildSafely(bubble);
            CURRENT_PILE.Add(bubble);

            var timer = vfxContainer.GetTree().CreateTimer(SECONDS_BETWEEN_INTERRUPTIONS);
            await vfxContainer.ToSignal(timer, SceneTreeTimer.SignalName.Timeout);
        }
    }

    private static void ClearPile()
    {
        _pileGeneration++;
        foreach (var bubble in CURRENT_PILE.Where(GodotObject.IsInstanceValid))
        {
            TaskHelper.RunSafely(bubble.AnimOut());
        }

        CURRENT_PILE.Clear();
    }
}
