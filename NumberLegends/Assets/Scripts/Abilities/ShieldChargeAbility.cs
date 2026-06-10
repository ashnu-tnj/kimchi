using System.Collections;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>Number 5 — Knight: brief invulnerable charge that damages everything it passes.</summary>
    public class ShieldChargeAbility : Ability
    {
        [SerializeField] private float chargeDuration = 0.6f;
        [SerializeField] private float chargeSpeedMultiplier = 3f;
        [SerializeField] private float impactRadius = 1.5f;
        [SerializeField] private float damageMultiplier = 2f;
        [SerializeField] private float crowdedRadius = 3f;
        [SerializeField] private int crowdedCount = 3;

        protected override bool ShouldActivate() => CountEnemiesWithin(crowdedRadius) >= crowdedCount;

        protected override void Activate() => StartCoroutine(Charge());

        private IEnumerator Charge()
        {
            Player.Invulnerable = true;
            float speed = Player.Stats.MoveSpeed * chargeSpeedMultiplier;
            Vector3 direction = Player.transform.forward;
            direction.y = 0f;

            for (float t = 0f; t < chargeDuration; t += Time.deltaTime)
            {
                Player.transform.position += direction.normalized * (speed * Time.deltaTime);
                DamageEnemiesWithin(impactRadius, Player.Stats.Damage * damageMultiplier * Time.deltaTime / chargeDuration);
                yield return null;
            }

            Player.Invulnerable = false;
        }
    }
}
