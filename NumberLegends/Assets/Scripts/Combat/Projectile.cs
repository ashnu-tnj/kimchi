using UnityEngine;

namespace NumberLegends.Combat
{
    /// <summary>
    /// Simple homing-capable projectile used by the hero's auto-attack, Magic
    /// Bolt, drones, and companion attacks.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float maxLifetime = 3f;
        [SerializeField] private float hitRadius = 0.5f;

        private float damage;
        private bool isCritical;
        private Transform target;
        private Vector3 direction;

        public void Launch(float damageAmount, bool critical, Transform homingTarget)
        {
            damage = damageAmount;
            isCritical = critical;
            target = homingTarget;
            if (target != null)
                direction = (target.position - transform.position).normalized;
            Destroy(gameObject, maxLifetime);
        }

        public void Launch(float damageAmount, bool critical, Vector3 fixedDirection)
        {
            damage = damageAmount;
            isCritical = critical;
            direction = fixedDirection.normalized;
            Destroy(gameObject, maxLifetime);
        }

        private void Update()
        {
            if (target != null)
                direction = (target.position - transform.position).normalized;

            transform.position += direction * (speed * Time.deltaTime);

            if (target != null && Vector3.Distance(transform.position, target.position) <= hitRadius)
            {
                Hit(target);
                return;
            }

            if (target == null)
                CheckOverlap();
        }

        private void CheckOverlap()
        {
            foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            {
                if (Vector3.Distance(transform.position, enemy.transform.position) <= hitRadius)
                {
                    Hit(enemy.transform);
                    return;
                }
            }
        }

        private void Hit(Transform victim)
        {
            if (victim.TryGetComponent<Damageable>(out var damageable))
            {
                damageable.TakeDamage(damage);
                Core.GameEvents.RaiseDamageDealt(damage, victim.position, isCritical);
            }

            Destroy(gameObject);
        }
    }
}
