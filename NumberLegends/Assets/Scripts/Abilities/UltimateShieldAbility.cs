using System.Collections;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>Number 67: total protection for a few seconds when health runs low.</summary>
    public class UltimateShieldAbility : Ability
    {
        [SerializeField, Range(0f, 1f)] private float triggerHealthFraction = 0.3f;
        [SerializeField] private float shieldDuration = 4f;
        [SerializeField] private GameObject shieldVfxPrefab;

        protected override bool ShouldActivate() =>
            Player.Health.HealthFraction <= triggerHealthFraction && !Player.Invulnerable;

        protected override void Activate() => StartCoroutine(RunShield());

        private IEnumerator RunShield()
        {
            Player.Invulnerable = true;

            GameObject vfx = null;
            if (shieldVfxPrefab != null)
                vfx = Instantiate(shieldVfxPrefab, Player.transform);

            yield return new WaitForSeconds(shieldDuration);

            Player.Invulnerable = false;
            if (vfx != null)
                Destroy(vfx);
        }
    }
}
