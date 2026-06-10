using NumberLegends.Core;
using NumberLegends.Player;
using NumberLegends.Progression;
using UnityEngine;

namespace NumberLegends.Combat
{
    /// <summary>
    /// Charming-not-scary chaser (PDR §13): walks toward the hero and deals
    /// contact damage on a cooldown. Drops XP gems and occasionally coins.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private float contactDamage = 5f;
        [SerializeField] private float contactRange = 0.8f;
        [SerializeField] private float contactCooldown = 1f;

        [Header("Drops")]
        [SerializeField] private int xpValue = 5;
        [SerializeField] private XPGem xpGemPrefab;
        [SerializeField, Range(0f, 1f)] private float coinDropChance = 0.15f;
        [SerializeField] private int coinValue = 1;

        [Header("Damage feedback (PDR §17: flash + knockback)")]
        [SerializeField] private float knockbackDistance = 0.4f;

        public Damageable Health { get; private set; }

        private float nextContactTime;

        private void Awake() => Health = GetComponent<Damageable>();

        private void OnEnable()
        {
            Health.Died += HandleDeath;
            Health.Damaged += HandleDamaged;
        }

        private void OnDisable()
        {
            Health.Died -= HandleDeath;
            Health.Damaged -= HandleDamaged;
        }

        private void Update()
        {
            var player = PlayerController.Instance;
            if (player == null || Health.IsDead)
                return;

            Vector3 toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.magnitude > contactRange)
            {
                transform.position += toPlayer.normalized * (moveSpeed * Time.deltaTime);
            }
            else if (Time.time >= nextContactTime)
            {
                player.Health.TakeDamage(contactDamage);
                nextContactTime = Time.time + contactCooldown;
            }
        }

        private void HandleDamaged(float _)
        {
            var player = PlayerController.Instance;
            if (player == null)
                return;

            Vector3 away = transform.position - player.transform.position;
            away.y = 0f;
            transform.position += away.normalized * knockbackDistance;
        }

        private void HandleDeath()
        {
            GameEvents.RaiseEnemyDefeated(transform.position);

            if (xpGemPrefab != null)
                Instantiate(xpGemPrefab, transform.position, Quaternion.identity).Initialize(xpValue);

            if (Random.value < coinDropChance)
                CurrencyWallet.AddCoins(coinValue);

            Destroy(gameObject);
        }
    }
}
