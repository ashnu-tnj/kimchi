using System;
using UnityEngine;

namespace NumberLegends.Combat
{
    /// <summary>
    /// Health component shared by the player, enemies, and bosses.
    /// </summary>
    public class Damageable : MonoBehaviour
    {
        public delegate void DamageFilter(ref float amount);

        [SerializeField] private float maxHealth = 100f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public float HealthFraction => maxHealth > 0f ? CurrentHealth / maxHealth : 0f;

        /// <summary>Lets owners modify or cancel incoming damage (shields, invulnerability).</summary>
        public event DamageFilter DamageRequested;

        public event Action<float> Damaged; // amount actually applied
        public event Action<float> Healed;
        public event Action Died;

        private void Awake() => CurrentHealth = maxHealth;

        public void SetMaxHealth(float value, bool refill)
        {
            maxHealth = Mathf.Max(1f, value);
            if (refill)
                CurrentHealth = maxHealth;
            else
                CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            DamageRequested?.Invoke(ref amount);
            if (amount <= 0f)
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            Damaged?.Invoke(amount);

            if (CurrentHealth <= 0f)
            {
                IsDead = true;
                Died?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            Healed?.Invoke(amount);
        }
    }
}
