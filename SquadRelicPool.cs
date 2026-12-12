using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace TheSquad;

public sealed class SquadRelicPool : RelicPoolModel
{
    private static RelicPoolModel DonorPool => Squad.BodyDonor.RelicPool;

    private static IEnumerable<RelicPoolModel> CombinedPools =>
        Squad.CombinedCharacters.Select((character) => character.RelicPool);

    public override string EnergyColorName => DonorPool.EnergyColorName;

    public override Color LabOutlineColor => DonorPool.LabOutlineColor;

    protected override IEnumerable<RelicModel> GenerateAllRelics()
    {
        return CombinedPools.SelectMany((pool) => pool.AllRelics).Distinct().ToList();
    }

    public override IEnumerable<RelicModel> GetUnlockedRelics(UnlockState unlockState)
    {
        return CombinedPools.SelectMany((pool) => pool.GetUnlockedRelics(unlockState)).Distinct().ToList();
    }
}
