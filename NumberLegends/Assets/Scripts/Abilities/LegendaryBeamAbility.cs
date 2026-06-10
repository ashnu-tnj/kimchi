using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>
    /// Number 67 — Legendary Guardian: a massive sweeping beam that devastates
    /// everything in a long corridor in front of the hero. The ultimate attack
    /// gets dynamic lighting, motion blur, and screen shake (PDR §16).
    /// </summary>
    public class LegendaryBeamAbility : Ability
    {
        [SerializeField] private float beamLength = 12f;
        [SerializeField] private float beamWidth = 3f;
        [SerializeField] private float damageMultiplier = 6f;
        [SerializeField] private int minTargets = 1;
        [SerializeField] private GameObject beamVfxPrefab;

        protected override bool ShouldActivate() => CountEnemiesWithin(beamLength) >= minTargets;

        protected override void Activate()
        {
            Vector3 origin = Player.transform.position;
            Vector3 forward = Player.transform.forward;
            forward.y = 0f;
            forward.Normalize();

            float damage = Player.Stats.Damage * damageMultiplier;

            foreach (var enemy in FindObjectsByType<Combat.Enemy>(FindObjectsSortMode.None))
                TryHit(enemy.Health, enemy.transform.position, origin, forward, damage);

            foreach (var boss in FindObjectsByType<Combat.Boss>(FindObjectsSortMode.None))
                TryHit(boss.Health, boss.transform.position, origin, forward, damage);

            if (beamVfxPrefab != null)
                Instantiate(beamVfxPrefab, origin, Quaternion.LookRotation(forward));

            VFX.CameraShake.Shake(0.4f, 0.3f);
        }

        private void TryHit(Combat.Damageable target, Vector3 position, Vector3 origin, Vector3 forward, float damage)
        {
            Vector3 offset = position - origin;
            offset.y = 0f;

            float along = Vector3.Dot(offset, forward);
            if (along < 0f || along > beamLength)
                return;

            float across = (offset - forward * along).magnitude;
            if (across > beamWidth * 0.5f)
                return;

            target.TakeDamage(damage);
            GameEvents.RaiseDamageDealt(damage, position, true);
        }
    }
}
