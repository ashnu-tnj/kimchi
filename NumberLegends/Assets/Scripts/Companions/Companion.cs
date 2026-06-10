using NumberLegends.Combat;
using NumberLegends.Core;
using NumberLegends.Player;
using NumberLegends.Progression;
using UnityEngine;

namespace NumberLegends.Companions
{
    /// <summary>
    /// A pet that floats beside the hero and acts according to its role:
    /// Dragon attacks, Bee gathers coins, Owl boosts XP, Cloud heals,
    /// Robot fires lasers (PDR §15). Power scales with the Pet Strength
    /// permanent upgrade.
    /// </summary>
    public class Companion : MonoBehaviour
    {
        [SerializeField] private Projectile attackProjectilePrefab;
        [SerializeField] private float followDistance = 1.2f;
        [SerializeField] private float followSpeed = 8f;
        [SerializeField] private float bobAmplitude = 0.15f;

        private CompanionDefinition definition;
        private PlayerController owner;
        private float nextActionTime;
        private float appliedXPBonus;

        public void Initialize(CompanionDefinition def, PlayerController player)
        {
            definition = def;
            owner = player;

            if (definition.role == CompanionRole.XPBooster)
            {
                appliedXPBonus = definition.supportPower * PetStrength;
                owner.Stats.XPGainMultiplier += appliedXPBonus;
            }
        }

        private float PetStrength => 1f + SaveSystem.Data.petStrengthRank * 0.1f;

        private void Update()
        {
            if (owner == null || definition == null)
                return;

            FollowOwner();

            if (Time.time < nextActionTime)
                return;

            switch (definition.role)
            {
                case CompanionRole.FireAttacker:
                case CompanionRole.LaserSupport:
                    AttackNearestEnemy();
                    break;
                case CompanionRole.CoinCollector:
                    CollectCoins();
                    break;
                case CompanionRole.ShieldSupport:
                    owner.Health.Heal(definition.supportPower * PetStrength);
                    break;
                case CompanionRole.XPBooster:
                    break; // passive, applied in Initialize
            }

            nextActionTime = Time.time + definition.attackInterval;
        }

        private void FollowOwner()
        {
            Vector3 anchor = owner.transform.position
                             - owner.transform.forward * followDistance
                             + Vector3.up * (1f + Mathf.Sin(Time.time * 2f) * bobAmplitude);
            transform.position = Vector3.Lerp(transform.position, anchor, followSpeed * Time.deltaTime);
        }

        private void AttackNearestEnemy()
        {
            Enemy nearest = null;
            float nearestSqr = definition.supportRadius * definition.supportRadius;
            foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            {
                float sqr = (enemy.transform.position - transform.position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = enemy;
                }
            }

            if (nearest == null || attackProjectilePrefab == null)
                return;

            float damage = definition.attackDamage * PetStrength;
            Instantiate(attackProjectilePrefab, transform.position, Quaternion.identity)
                .Launch(damage, false, nearest.transform);
        }

        private void CollectCoins()
        {
            // The Bee periodically finds bonus coins (kept simple and cheerful).
            CurrencyWallet.AddCoins(Mathf.RoundToInt(PetStrength));
        }

        private void OnDestroy()
        {
            if (owner != null && definition != null && definition.role == CompanionRole.XPBooster)
                owner.Stats.XPGainMultiplier -= appliedXPBonus;
        }
    }
}
