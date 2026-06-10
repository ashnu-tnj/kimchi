using System;
using System.Collections.Generic;
using NumberLegends.Core;
using NumberLegends.Player;
using UnityEngine;

namespace NumberLegends.Progression
{
    /// <summary>
    /// On each level-up, pauses the game and offers three random upgrade cards
    /// (core loop: Level Up → Choose Upgrade, PDR §8). The UI subscribes to
    /// ChoicesOffered and calls Choose().
    /// </summary>
    public class UpgradeSystem : MonoBehaviour
    {
        [SerializeField] private UpgradeOption[] upgradePool;
        [SerializeField] private int choicesPerLevel = 3;

        public event Action<IReadOnlyList<UpgradeOption>> ChoicesOffered;

        private readonly List<UpgradeOption> currentChoices = new();

        private void OnEnable() => GameEvents.PlayerLeveledUp += HandleLevelUp;
        private void OnDisable() => GameEvents.PlayerLeveledUp -= HandleLevelUp;

        private void HandleLevelUp(int _)
        {
            if (upgradePool == null || upgradePool.Length == 0)
                return;

            currentChoices.Clear();
            var pool = new List<UpgradeOption>(upgradePool);
            int count = Mathf.Min(choicesPerLevel, pool.Count);
            for (int i = 0; i < count; i++)
            {
                int pick = UnityEngine.Random.Range(0, pool.Count);
                currentChoices.Add(pool[pick]);
                pool.RemoveAt(pick);
            }

            GameManager.Instance?.EnterUpgradeChoice();
            ChoicesOffered?.Invoke(currentChoices);
        }

        public void Choose(UpgradeOption option)
        {
            var player = PlayerController.Instance;
            if (player != null && option != null)
            {
                option.Apply(player.Stats);
                player.Health.SetMaxHealth(player.Stats.MaxHealth, refill: false);
            }

            currentChoices.Clear();
            GameManager.Instance?.ResumePlaying();
        }
    }
}
