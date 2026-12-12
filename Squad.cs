using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace TheSquad;

public sealed class Squad : CharacterModel
{
    public const string TITLE = "The Squad";
    public const string SHORT_TITLE = "Squad";
    public const string DESCRIPTION = "It's the whole squad.";

    public static IReadOnlyList<CharacterModel> CombinedCharacters =>
        ModelDb.AllCharacters.Where(IsFromBaseGame).ToList();

    public static CharacterModel BodyDonor => ModelDb.Character<Ironclad>();

    public static string BodyDonorEntry => ModelDb.GetId<Ironclad>().Entry;

    public static string OwnEntry => ModelDb.GetId<Squad>().Entry;

    public override Color NameColor => BodyDonor.NameColor;

    public override CharacterGender Gender => CharacterGender.Neutral;

    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => CombinedCharacters.Sum((character) => character.StartingHp);

    public override int StartingGold => CombinedCharacters.Sum((character) => character.StartingGold);

    public override int BaseOrbSlotCount => CombinedCharacters.Sum((character) => character.BaseOrbSlotCount);

    public override int BaseArrowSlotCount => CombinedCharacters.Sum((character) => character.BaseArrowSlotCount);

    public override bool ShouldAlwaysShowStarCounter =>
        CombinedCharacters.Any((character) => character.ShouldAlwaysShowStarCounter);

    public override CardPoolModel CardPool => ModelDb.CardPool<SquadCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SquadRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SquadPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
        CombinedCharacters.SelectMany((character) => character.StartingDeck).ToList();

    public override IReadOnlyList<RelicModel> StartingRelics =>
        CombinedCharacters.SelectMany((character) => character.StartingRelics).ToList();

    public override IReadOnlyList<PotionModel> StartingPotions =>
        CombinedCharacters.SelectMany((character) => character.StartingPotions).ToList();

    // The other characters' assets are needed too: their bodies stand in the huddle, and their starting relics
    // bring their own (Osty, the arrow UI).
    protected override IEnumerable<string> ExtraAssetPaths =>
        CombinedCharacters.SelectMany((character) => character.AssetPaths).Distinct().ToList();

    // The main body, and therefore its animations, are the donor's, so the timings have to be the donor's too.
    public override float AttackAnimDelay => BodyDonor.AttackAnimDelay;

    public override float CastAnimDelay => BodyDonor.CastAnimDelay;

    public override Color EnergyLabelOutlineColor => BodyDonor.EnergyLabelOutlineColor;

    public override Color DialogueColor => BodyDonor.DialogueColor;

    public override Color MapDrawingColor => BodyDonor.MapDrawingColor;

    public override Color RemoteTargetingLineColor => BodyDonor.RemoteTargetingLineColor;

    public override Color RemoteTargetingLineOutline => BodyDonor.RemoteTargetingLineOutline;

    public override List<string> GetArchitectAttackVfx()
    {
        return CombinedCharacters.SelectMany((character) => character.GetArchitectAttackVfx()).Distinct().ToList();
    }

    private static bool IsFromBaseGame(CharacterModel character)
    {
        return character.GetType().Assembly == typeof(CharacterModel).Assembly;
    }
}
