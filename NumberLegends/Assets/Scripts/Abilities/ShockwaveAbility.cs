using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>Number 35 — Commander: ground slam that damages and knocks back a wide ring.</summary>
    public class ShockwaveAbility : Ability
    {
        [SerializeField] private float waveRadius = 6f;
        [SerializeField] private float damageMultiplier = 3f;
        [SerializeField] private float knockbackDistance = 2f;
        [SerializeField] private int minTargets = 3;
        [SerializeField] private GameObject shockwaveVfxPrefab;

        protected override bool ShouldActivate() => CountEnemiesWithin(waveRadius) >= minTargets;

        protected override void Activate()
        {
            float damage = Player.Stats.Damage * damageMultiplier;
            float sqr = waveRadius * waveRadius;

            foreach (var enemy in FindObjectsByType<Combat.Enemy>(FindObjectsSortMode.None))
            {
                Vector3 offset = enemy.transform.position - Player.transform.position;
                offset.y = 0f;
                if (offset.sqrMagnitude > sqr)
                    continue;

                enemy.Health.TakeDamage(damage);
                enemy.transform.position += offset.normalized * knockbackDistance;
                GameEvents.RaiseDamageDealt(damage, enemy.transform.position, false);
            }

            if (shockwaveVfxPrefab != null)
                Instantiate(shockwaveVfxPrefab, Player.transform.position, Quaternion.identity);
        }
    }
}
