using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>
    /// Number 20 — Guardian: a persistent aura that continuously damages enemies
    /// inside it and slowly heals the hero. Always on (cooldown acts as a tick).
    /// </summary>
    public class ProtectiveAuraAbility : Ability
    {
        [SerializeField] private float auraRadius = 3f;
        [SerializeField] private float damagePerTickMultiplier = 0.3f;
        [SerializeField] private float healPerTick = 1f;
        [SerializeField] private GameObject auraVfxPrefab;

        private GameObject auraInstance;

        protected override void Awake()
        {
            base.Awake();
            if (auraVfxPrefab != null && Player != null)
                auraInstance = Instantiate(auraVfxPrefab, Player.transform);
        }

        protected override bool ShouldActivate() => true;

        protected override void Activate()
        {
            DamageEnemiesWithin(auraRadius, Player.Stats.Damage * damagePerTickMultiplier);
            Player.Health.Heal(healPerTick);
        }

        private void OnDestroy()
        {
            if (auraInstance != null)
                Destroy(auraInstance);
        }
    }
}
