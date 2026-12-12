using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace TheSquad;

public sealed class SquadPotionPool : PotionPoolModel
{
    private static PotionPoolModel DonorPool => Squad.BodyDonor.PotionPool;

    private static IEnumerable<PotionPoolModel> CombinedPools =>
        Squad.CombinedCharacters.Select((character) => character.PotionPool);

    public override string EnergyColorName => DonorPool.EnergyColorName;

    public override Color LabOutlineColor => DonorPool.LabOutlineColor;

    protected override IEnumerable<PotionModel> GenerateAllPotions()
    {
        return CombinedPools.SelectMany((pool) => pool.AllPotions).Distinct().ToList();
    }

    public override IEnumerable<PotionModel> GetUnlockedPotions(UnlockState unlockState)
    {
        return CombinedPools.SelectMany((pool) => pool.GetUnlockedPotions(unlockState)).Distinct().ToList();
    }
}
