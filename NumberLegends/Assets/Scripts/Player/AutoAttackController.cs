using NumberLegends.Combat;
using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Player
{
    /// <summary>
    /// Fully automatic attacks (PDR §7): targets the nearest enemy and fires the
    /// current evolution stage's attack projectile on an interval derived from
    /// PlayerStats. No buttons.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class AutoAttackController : MonoBehaviour
    {
        [SerializeField] private float attackRange = 8f;
        [SerializeField] private Transform muzzle;

        /// <summary>Swapped by EvolutionSystem when the hero evolves.</summary>
        public Projectile ProjectilePrefab { get; set; }

        private PlayerStats stats;
        private float nextAttackTime;

        private void Awake() => stats = GetComponent<PlayerStats>();

        private void Update()
        {
            if (GameManager.Instance != null &&
                GameManager.Instance.State is not (GameState.Playing or GameState.BossBattle))
                return;

            if (ProjectilePrefab == null || Time.time < nextAttackTime)
                return;

            Transform target = FindNearestTarget();
            if (target == null)
                return;

            Fire(target);
            nextAttackTime = Time.time + stats.AttackInterval;
        }

        private Transform FindNearestTarget()
        {
            Transform nearest = null;
            float nearestSqr = attackRange * attackRange;

            foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            {
                float sqr = (enemy.transform.position - transform.position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = enemy.transform;
                }
            }

            if (nearest == null)
            {
                foreach (var boss in FindObjectsByType<Boss>(FindObjectsSortMode.None))
                {
                    float sqr = (boss.transform.position - transform.position).sqrMagnitude;
                    if (sqr < nearestSqr)
                    {
                        nearestSqr = sqr;
                        nearest = boss.transform;
                    }
                }
            }

            return nearest;
        }

        private void Fire(Transform target)
        {
            Vector3 origin = muzzle != null ? muzzle.position : transform.position;
            float damage = stats.RollDamage(out bool isCritical);
            Instantiate(ProjectilePrefab, origin, Quaternion.identity).Launch(damage, isCritical, target);
        }
    }
}
