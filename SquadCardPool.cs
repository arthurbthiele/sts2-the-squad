using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace TheSquad;

public sealed class SquadCardPool : CardPoolModel
{
    private static CardPoolModel DonorPool => Squad.BodyDonor.CardPool;

    private static IEnumerable<CardPoolModel> CombinedPools =>
        Squad.CombinedCharacters.Select((character) => character.CardPool);

    public override string Title => DonorPool.Title;

    public override string EnergyColorName => DonorPool.EnergyColorName;

    public override string CardFrameMaterialPath => DonorPool.CardFrameMaterialPath;

    public override Color DeckEntryCardColor => DonorPool.DeckEntryCardColor;

    public override Color EnergyOutlineColor => DonorPool.EnergyOutlineColor;

    public override bool IsColorless => false;

    protected override CardModel[] GenerateAllCards()
    {
        return CombinedPools.SelectMany((pool) => pool.AllCards).Distinct().ToArray();
    }

    // Each character's pool hides its own not-yet-unlocked cards, so the filtering is delegated to them. The
    // multiplayer constraint is left to the caller, which applies it to whatever this returns.
    protected override IEnumerable<CardModel> FilterThroughEpochs(UnlockState unlockState, IEnumerable<CardModel> cards)
    {
        return CombinedPools
            .SelectMany((pool) => pool.GetUnlockedCards(unlockState, CardMultiplayerConstraint.None))
            .Distinct()
            .ToList();
    }
}
