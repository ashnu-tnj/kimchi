using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Progression
{
    public enum PermanentStat
    {
        Health,
        Damage,
        Speed,
        XPGain,
        PetStrength
    }

    /// <summary>
    /// Meta-progression between runs (PDR §19): spend upgrade points on
    /// permanent ranks for health, damage, speed, XP gain, and pet strength.
    /// </summary>
    public static class PermanentUpgrades
    {
        public const int MaxRank = 10;

        public static int GetRank(PermanentStat stat) => stat switch
        {
            PermanentStat.Health => SaveSystem.Data.healthRank,
            PermanentStat.Damage => SaveSystem.Data.damageRank,
            PermanentStat.Speed => SaveSystem.Data.speedRank,
            PermanentStat.XPGain => SaveSystem.Data.xpGainRank,
            PermanentStat.PetStrength => SaveSystem.Data.petStrengthRank,
            _ => 0
        };

        /// <summary>Cost grows linearly so early upgrades feel generous.</summary>
        public static int GetCost(PermanentStat stat) => (GetRank(stat) + 1) * 2;

        public static bool TryUpgrade(PermanentStat stat)
        {
            if (GetRank(stat) >= MaxRank || !CurrencyWallet.SpendUpgradePoints(GetCost(stat)))
                return false;

            switch (stat)
            {
                case PermanentStat.Health: SaveSystem.Data.healthRank++; break;
                case PermanentStat.Damage: SaveSystem.Data.damageRank++; break;
                case PermanentStat.Speed: SaveSystem.Data.speedRank++; break;
                case PermanentStat.XPGain: SaveSystem.Data.xpGainRank++; break;
                case PermanentStat.PetStrength: SaveSystem.Data.petStrengthRank++; break;
            }

            SaveSystem.Save();
            return true;
        }
    }
}
