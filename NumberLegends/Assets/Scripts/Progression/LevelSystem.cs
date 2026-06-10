using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Progression
{
    /// <summary>
    /// Accumulates XP and raises level-ups. The XP curve is tuned so something
    /// new unlocks every few minutes (PDR §2). Level-ups open the upgrade choice
    /// screen via UpgradeSystem.
    /// </summary>
    public class LevelSystem : MonoBehaviour
    {
        [SerializeField] private int baseXPToLevel = 50;
        [SerializeField] private float xpCurveExponent = 1.25f;

        public int CurrentLevel { get; private set; } = 1;
        public int CurrentXP { get; private set; }
        public int XPToNextLevel => Mathf.RoundToInt(baseXPToLevel * Mathf.Pow(CurrentLevel, xpCurveExponent));
        public float LevelProgress => (float)CurrentXP / XPToNextLevel;

        private void OnEnable() => GameEvents.XPCollected += HandleXPCollected;
        private void OnDisable() => GameEvents.XPCollected -= HandleXPCollected;

        private void HandleXPCollected(int amount)
        {
            CurrentXP += amount;

            while (CurrentXP >= XPToNextLevel)
            {
                CurrentXP -= XPToNextLevel;
                CurrentLevel++;
                GameEvents.RaisePlayerLeveledUp(CurrentLevel);
            }
        }
    }
}
