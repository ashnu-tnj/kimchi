using NumberLegends.Player;
using UnityEngine;

namespace NumberLegends.Progression
{
    public enum UpgradeStat
    {
        Health,
        Damage,
        Speed,
        XPGain,
        AttackSpeed,
        MagnetRadius,
        CriticalChance
    }

    /// <summary>
    /// One in-run upgrade card. Cards are highly visual with icons rather than
    /// text-heavy descriptions (PDR §3: no reading-heavy gameplay).
    /// </summary>
    [CreateAssetMenu(menuName = "Number Legends/Upgrade Option", fileName = "Upgrade_Damage")]
    public class UpgradeOption : ScriptableObject
    {
        public string displayName = "Power Up!";
        public Sprite icon;
        public UpgradeStat stat = UpgradeStat.Damage;
        [Tooltip("Additive bonus, e.g. 0.15 = +15%.")]
        public float bonus = 0.15f;

        public void Apply(PlayerStats stats)
        {
            switch (stat)
            {
                case UpgradeStat.Health:
                    stats.HealthMultiplier += bonus;
                    break;
                case UpgradeStat.Damage:
                    stats.DamageMultiplier += bonus;
                    break;
                case UpgradeStat.Speed:
                    stats.SpeedMultiplier += bonus;
                    break;
                case UpgradeStat.XPGain:
                    stats.XPGainMultiplier += bonus;
                    break;
                case UpgradeStat.AttackSpeed:
                    stats.AttackSpeedMultiplier += bonus;
                    break;
                case UpgradeStat.MagnetRadius:
                    stats.MagnetRadiusMultiplier += bonus;
                    break;
                case UpgradeStat.CriticalChance:
                    stats.CriticalChance = Mathf.Clamp01(stats.CriticalChance + bonus);
                    break;
            }
        }
    }
}
