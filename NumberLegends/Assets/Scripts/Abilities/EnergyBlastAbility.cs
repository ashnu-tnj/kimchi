using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>Number 10 — Energy Warrior: radial burst that clears nearby enemies.</summary>
    public class EnergyBlastAbility : Ability
    {
        [SerializeField] private float blastRadius = 4f;
        [SerializeField] private float damageMultiplier = 2.5f;
        [SerializeField] private int minTargets = 2;
        [SerializeField] private GameObject blastVfxPrefab;

        protected override bool ShouldActivate() => CountEnemiesWithin(blastRadius) >= minTargets;

        protected override void Activate()
        {
            DamageEnemiesWithin(blastRadius, Player.Stats.Damage * damageMultiplier);

            if (blastVfxPrefab != null)
                Instantiate(blastVfxPrefab, Player.transform.position, Quaternion.identity);
        }
    }
}
