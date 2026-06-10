using NumberLegends.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NumberLegends.Worlds
{
    /// <summary>
    /// Loads world scenes and awards completion rewards. Worlds are unlocked in
    /// order; progress persists through SaveSystem.
    /// </summary>
    public class WorldManager : MonoBehaviour
    {
        [SerializeField] private int coinsPerWorldClear = 100;
        [SerializeField] private int gemsPerWorldClear = 5;
        [SerializeField] private int upgradePointsPerWorldClear = 3;

        private void OnEnable()
        {
            GameEvents.WorldStarted += HandleWorldStarted;
            GameEvents.WorldCompleted += HandleWorldCompleted;
        }

        private void OnDisable()
        {
            GameEvents.WorldStarted -= HandleWorldStarted;
            GameEvents.WorldCompleted -= HandleWorldCompleted;
        }

        private void HandleWorldStarted(WorldDefinition world)
        {
            if (!string.IsNullOrEmpty(world.sceneName) &&
                SceneManager.GetActiveScene().name != world.sceneName)
            {
                SceneManager.LoadScene(world.sceneName);
            }
        }

        private void HandleWorldCompleted(WorldDefinition _)
        {
            Progression.CurrencyWallet.AddCoins(coinsPerWorldClear);
            Progression.CurrencyWallet.AddGems(gemsPerWorldClear);
            Progression.CurrencyWallet.AddUpgradePoints(upgradePointsPerWorldClear);
            SaveSystem.Save();
        }
    }
}
