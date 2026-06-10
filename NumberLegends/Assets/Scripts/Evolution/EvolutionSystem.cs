using NumberLegends.Core;
using NumberLegends.Player;
using UnityEngine;

namespace NumberLegends.Evolution
{
    /// <summary>
    /// Drives the canonical evolution path 1 → 2 → 5 → 10 → 20 → 35 → 50 → 67.
    /// Listens for level-ups, swaps the character visual, applies the stage power
    /// multiplier, grants the stage ability, and triggers the legendary
    /// transformation when 67 is reached (PDR §9–11).
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class EvolutionSystem : MonoBehaviour
    {
        [Tooltip("Stages in ascending order: 1, 2, 5, 10, 20, 35, 50, 67.")]
        [SerializeField] private EvolutionStage[] stages;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private LegendaryTransformation legendaryTransformation;

        public EvolutionStage CurrentStage { get; private set; }
        public int CurrentStageIndex { get; private set; }

        private PlayerController player;
        private AutoAttackController autoAttack;
        private GameObject currentVisual;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
            autoAttack = GetComponent<AutoAttackController>();
        }

        private void OnEnable() => GameEvents.PlayerLeveledUp += HandleLevelUp;
        private void OnDisable() => GameEvents.PlayerLeveledUp -= HandleLevelUp;

        private void Start()
        {
            if (stages != null && stages.Length > 0)
                ApplyStage(0, playCinematic: false);
        }

        private void HandleLevelUp(int newLevel)
        {
            int next = CurrentStageIndex + 1;
            if (stages == null || next >= stages.Length)
                return;

            if (newLevel >= stages[next].requiredLevel)
                ApplyStage(next, playCinematic: true);
        }

        private void ApplyStage(int index, bool playCinematic)
        {
            CurrentStageIndex = index;
            CurrentStage = stages[index];

            // Power and size — every evolution must feel meaningful.
            player.Stats.StagePowerMultiplier = CurrentStage.powerMultiplier;
            player.Health.SetMaxHealth(player.Stats.MaxHealth, refill: true);

            SwapVisual();
            GrantAbilities();

            if (autoAttack != null && CurrentStage.attackProjectilePrefab != null)
                autoAttack.ProjectilePrefab = CurrentStage.attackProjectilePrefab;

            SaveSystem.Data.highestEvolutionReached =
                Mathf.Max(SaveSystem.Data.highestEvolutionReached, CurrentStage.number);

            if (!playCinematic)
                return;

            GameEvents.RaiseEvolutionUnlocked(CurrentStage);

            if (CurrentStage.evolutionVfxPrefab != null)
                Instantiate(CurrentStage.evolutionVfxPrefab, transform.position, Quaternion.identity);

            // PDR §11: the most important moment in the game.
            if (CurrentStage.IsLegendary && legendaryTransformation != null)
                legendaryTransformation.Play(player);
        }

        private void SwapVisual()
        {
            if (CurrentStage.characterPrefab == null || visualRoot == null)
                return;

            if (currentVisual != null)
                Destroy(currentVisual);

            currentVisual = Instantiate(CurrentStage.characterPrefab, visualRoot);
            visualRoot.localScale = Vector3.one * CurrentStage.visualScale;
        }

        private void GrantAbilities()
        {
            if (CurrentStage.abilityPrefabs == null)
                return;

            foreach (var abilityPrefab in CurrentStage.abilityPrefabs)
            {
                if (abilityPrefab != null)
                    Instantiate(abilityPrefab, transform);
            }
        }
    }
}
