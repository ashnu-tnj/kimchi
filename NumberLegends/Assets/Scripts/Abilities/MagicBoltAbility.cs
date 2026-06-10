using NumberLegends.Combat;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>Number 2 — Apprentice Mage: extra homing bolt at the nearest enemy.</summary>
    public class MagicBoltAbility : Ability
    {
        [SerializeField] private Projectile boltPrefab;
        [SerializeField] private float range = 10f;
        [SerializeField] private float damageMultiplier = 1.5f;

        protected override bool ShouldActivate() => CountEnemiesWithin(range) > 0;

        protected override void Activate()
        {
            Enemy nearest = null;
            float nearestSqr = range * range;
            foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            {
                float sqr = (enemy.transform.position - Player.transform.position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = enemy;
                }
            }

            if (nearest == null || boltPrefab == null)
                return;

            float damage = Player.Stats.Damage * damageMultiplier;
            Instantiate(boltPrefab, Player.transform.position, Quaternion.identity)
                .Launch(damage, false, nearest.transform);
        }
    }
}
