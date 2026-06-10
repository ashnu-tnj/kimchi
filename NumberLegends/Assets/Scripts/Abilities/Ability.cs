using NumberLegends.Core;
using NumberLegends.Player;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>
    /// Base class for stage abilities. Abilities are attached to the player by
    /// EvolutionSystem and auto-cast on cooldown — the one-finger control scheme
    /// has no buttons (PDR §7), so every ability triggers itself when useful.
    /// </summary>
    public abstract class Ability : MonoBehaviour
    {
        [SerializeField] private float cooldown = 5f;

        protected PlayerController Player { get; private set; }
        protected float NextReadyTime { get; private set; }

        protected virtual void Awake() => Player = GetComponentInParent<PlayerController>();

        protected virtual void Update()
        {
            if (Player == null || Time.time < NextReadyTime)
                return;

            if (GameManager.Instance != null &&
                GameManager.Instance.State is not (GameState.Playing or GameState.BossBattle))
                return;

            if (!ShouldActivate())
                return;

            Activate();
            NextReadyTime = Time.time + cooldown;
        }

        /// <summary>Auto-cast condition — e.g. "enemies nearby" or "player is moving".</summary>
        protected abstract bool ShouldActivate();

        protected abstract void Activate();

        protected int CountEnemiesWithin(float radius)
        {
            int count = 0;
            float sqr = radius * radius;
            foreach (var enemy in FindObjectsByType<Combat.Enemy>(FindObjectsSortMode.None))
            {
                if ((enemy.transform.position - Player.transform.position).sqrMagnitude <= sqr)
                    count++;
            }
            return count;
        }

        protected void DamageEnemiesWithin(float radius, float damage)
        {
            float sqr = radius * radius;
            foreach (var enemy in FindObjectsByType<Combat.Enemy>(FindObjectsSortMode.None))
            {
                if ((enemy.transform.position - Player.transform.position).sqrMagnitude <= sqr)
                {
                    enemy.Health.TakeDamage(damage);
                    GameEvents.RaiseDamageDealt(damage, enemy.transform.position, false);
                }
            }

            foreach (var boss in FindObjectsByType<Combat.Boss>(FindObjectsSortMode.None))
            {
                if ((boss.transform.position - Player.transform.position).sqrMagnitude <= sqr)
                {
                    boss.Health.TakeDamage(damage);
                    GameEvents.RaiseDamageDealt(damage, boss.transform.position, false);
                }
            }
        }
    }
}
