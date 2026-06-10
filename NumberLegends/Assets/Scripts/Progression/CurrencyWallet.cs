using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Progression
{
    /// <summary>
    /// Coins, gems, and upgrade points (PDR §19). All currencies are earned in
    /// game only — no pay-to-win (PDR §20).
    /// </summary>
    public static class CurrencyWallet
    {
        public static int Coins => SaveSystem.Data.coins;
        public static int Gems => SaveSystem.Data.gems;
        public static int UpgradePoints => SaveSystem.Data.upgradePoints;

        public static void AddCoins(int amount)
        {
            SaveSystem.Data.coins += Mathf.Max(0, amount);
            GameEvents.RaiseCoinsChanged(SaveSystem.Data.coins);
        }

        public static void AddGems(int amount)
        {
            SaveSystem.Data.gems += Mathf.Max(0, amount);
            GameEvents.RaiseGemsChanged(SaveSystem.Data.gems);
        }

        public static void AddUpgradePoints(int amount) =>
            SaveSystem.Data.upgradePoints += Mathf.Max(0, amount);

        public static bool SpendCoins(int amount)
        {
            if (SaveSystem.Data.coins < amount)
                return false;

            SaveSystem.Data.coins -= amount;
            GameEvents.RaiseCoinsChanged(SaveSystem.Data.coins);
            SaveSystem.Save();
            return true;
        }

        public static bool SpendGems(int amount)
        {
            if (SaveSystem.Data.gems < amount)
                return false;

            SaveSystem.Data.gems -= amount;
            GameEvents.RaiseGemsChanged(SaveSystem.Data.gems);
            SaveSystem.Save();
            return true;
        }

        public static bool SpendUpgradePoints(int amount)
        {
            if (SaveSystem.Data.upgradePoints < amount)
                return false;

            SaveSystem.Data.upgradePoints -= amount;
            SaveSystem.Save();
            return true;
        }
    }
}
