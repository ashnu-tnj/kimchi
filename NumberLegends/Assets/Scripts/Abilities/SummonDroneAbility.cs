using NumberLegends.Combat;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>
    /// Number 50 — Champion: summons an orbiting drone that fires at nearby
    /// enemies. Summons up to maxDrones, then the cooldown keeps them topped up
    /// if any are destroyed.
    /// </summary>
    public class SummonDroneAbility : Ability
    {
        [SerializeField] private Drone dronePrefab;
        [SerializeField] private int maxDrones = 2;

        private int activeDrones;

        protected override bool ShouldActivate() => dronePrefab != null && activeDrones < maxDrones;

        protected override void Activate()
        {
            var drone = Instantiate(dronePrefab, Player.transform.position + Vector3.up, Quaternion.identity);
            drone.Initialize(Player, OnDroneDestroyed);
            activeDrones++;
        }

        private void OnDroneDestroyed() => activeDrones = Mathf.Max(0, activeDrones - 1);
    }

    /// <summary>Orbits the hero and auto-fires projectiles at the nearest enemy.</summary>
    public class Drone : MonoBehaviour
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private float orbitRadius = 1.5f;
        [SerializeField] private float orbitSpeed = 90f; // degrees per second
        [SerializeField] private float fireInterval = 1.2f;
        [SerializeField] private float range = 8f;
        [SerializeField] private float damageMultiplier = 0.5f;

        private Player.PlayerController owner;
        private System.Action onDestroyed;
        private float orbitAngle;
        private float nextFireTime;

        public void Initialize(Player.PlayerController player, System.Action destroyedCallback)
        {
            owner = player;
            onDestroyed = destroyedCallback;
            orbitAngle = Random.Range(0f, 360f);
        }

        private void Update()
        {
            if (owner == null)
                return;

            orbitAngle += orbitSpeed * Time.deltaTime;
            Vector3 offset = Quaternion.Euler(0f, orbitAngle, 0f) * Vector3.forward * orbitRadius;
            transform.position = owner.transform.position + offset + Vector3.up;

            if (Time.time < nextFireTime || projectilePrefab == null)
                return;

            Enemy nearest = null;
            float nearestSqr = range * range;
            foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            {
                float sqr = (enemy.transform.position - transform.position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = enemy;
                }
            }

            if (nearest == null)
                return;

            float damage = owner.Stats.Damage * damageMultiplier;
            Instantiate(projectilePrefab, transform.position, Quaternion.identity)
                .Launch(damage, false, nearest.transform);
            nextFireTime = Time.time + fireInterval;
        }

        private void OnDestroy() => onDestroyed?.Invoke();
    }
}
