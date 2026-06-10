using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Player
{
    /// <summary>
    /// Aggregates the hero's effective stats from base values, the current
    /// evolution stage, in-run upgrades, and permanent meta upgrades (PDR §19).
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("Base values (Number 1)")]
        [SerializeField] private float baseMaxHealth = 100f;
        [SerializeField] private float baseDamage = 10f;
        [SerializeField] private float baseMoveSpeed = 5f;
        [SerializeField] private float baseAttackInterval = 0.8f;
        [SerializeField] private float baseXPMagnetRadius = 2f;

        [Header("Permanent upgrade gain per rank")]
        [SerializeField] private float healthPerRank = 0.1f;
        [SerializeField] private float damagePerRank = 0.1f;
        [SerializeField] private float speedPerRank = 0.05f;
        [SerializeField] private float xpGainPerRank = 0.1f;

        // In-run multipliers, modified by upgrade choices and abilities.
        public float HealthMultiplier { get; set; } = 1f;
        public float DamageMultiplier { get; set; } = 1f;
        public float SpeedMultiplier { get; set; } = 1f;
        public float XPGainMultiplier { get; set; } = 1f;
        public float AttackSpeedMultiplier { get; set; } = 1f;
        public float MagnetRadiusMultiplier { get; set; } = 1f;

        /// <summary>Set by the current evolution stage.</summary>
        public float StagePowerMultiplier { get; set; } = 1f;

        /// <summary>Number 67's Double Damage passive (PDR §10).</summary>
        public bool DoubleDamage { get; set; }

        [Range(0f, 1f)]
        public float CriticalChance = 0.1f;
        public float CriticalMultiplier = 2f;

        public float MaxHealth =>
            baseMaxHealth * StagePowerMultiplier * HealthMultiplier *
            (1f + SaveSystem.Data.healthRank * healthPerRank);

        public float Damage =>
            baseDamage * StagePowerMultiplier * DamageMultiplier *
            (1f + SaveSystem.Data.damageRank * damagePerRank) *
            (DoubleDamage ? 2f : 1f);

        public float MoveSpeed =>
            baseMoveSpeed * SpeedMultiplier *
            (1f + SaveSystem.Data.speedRank * speedPerRank);

        public float AttackInterval => baseAttackInterval / Mathf.Max(0.1f, AttackSpeedMultiplier);

        public float XPGain => XPGainMultiplier * (1f + SaveSystem.Data.xpGainRank * xpGainPerRank);

        public float XPMagnetRadius => baseXPMagnetRadius * MagnetRadiusMultiplier;

        /// <summary>Rolls a hit, returning the damage dealt and whether it was critical.</summary>
        public float RollDamage(out bool isCritical)
        {
            isCritical = Random.value < CriticalChance;
            return isCritical ? Damage * CriticalMultiplier : Damage;
        }
    }
}
