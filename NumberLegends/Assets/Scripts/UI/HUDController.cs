using NumberLegends.Core;
using NumberLegends.Evolution;
using NumberLegends.Player;
using NumberLegends.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NumberLegends.UI
{
    /// <summary>
    /// In-run HUD: health bar, XP bar, current Number, coins, and the boss bar.
    /// Highly visual, minimal text (PDR §3).
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private Image healthFill;
        [SerializeField] private Image xpFill;
        [SerializeField] private TMP_Text currentNumberLabel;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private LevelSystem levelSystem;

        [Header("Boss")]
        [SerializeField] private GameObject bossBarRoot;
        [SerializeField] private Image bossHealthFill;
        [SerializeField] private TMP_Text bossNameLabel;

        private Combat.Boss activeBoss;

        private void OnEnable()
        {
            GameEvents.EvolutionUnlocked += HandleEvolution;
            GameEvents.CoinsChanged += HandleCoinsChanged;
            GameEvents.BossSpawned += HandleBossSpawned;
            GameEvents.BossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            GameEvents.EvolutionUnlocked -= HandleEvolution;
            GameEvents.CoinsChanged -= HandleCoinsChanged;
            GameEvents.BossSpawned -= HandleBossSpawned;
            GameEvents.BossDefeated -= HandleBossDefeated;
        }

        private void Start()
        {
            HandleCoinsChanged(CurrencyWallet.Coins);
            if (bossBarRoot != null)
                bossBarRoot.SetActive(false);
        }

        private void Update()
        {
            var player = PlayerController.Instance;
            if (player != null && healthFill != null)
                healthFill.fillAmount = player.Health.HealthFraction;

            if (levelSystem != null && xpFill != null)
                xpFill.fillAmount = levelSystem.LevelProgress;

            if (activeBoss != null && bossHealthFill != null)
                bossHealthFill.fillAmount = activeBoss.Health.HealthFraction;
        }

        private void HandleEvolution(EvolutionStage stage)
        {
            if (currentNumberLabel != null)
                currentNumberLabel.text = stage.number.ToString();
        }

        private void HandleCoinsChanged(int total)
        {
            if (coinsLabel != null)
                coinsLabel.text = total.ToString();
        }

        private void HandleBossSpawned(string bossName)
        {
            activeBoss = FindFirstObjectByType<Combat.Boss>();
            if (bossBarRoot != null)
                bossBarRoot.SetActive(true);
            if (bossNameLabel != null)
                bossNameLabel.text = bossName;
        }

        private void HandleBossDefeated()
        {
            activeBoss = null;
            if (bossBarRoot != null)
                bossBarRoot.SetActive(false);
        }
    }
}
