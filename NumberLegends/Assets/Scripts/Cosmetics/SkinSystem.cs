using NumberLegends.Core;
using NumberLegends.Progression;
using UnityEngine;

namespace NumberLegends.Cosmetics
{
    /// <summary>Unlocks and equips cosmetic skins. Earned in game only.</summary>
    public class SkinSystem : MonoBehaviour
    {
        [SerializeField] private SkinDefinition[] skins;

        public SkinDefinition[] Skins => skins;

        public bool IsUnlocked(SkinDefinition skin) =>
            SaveSystem.Data.unlockedSkinIds.Contains(skin.id);

        public bool CanUnlock(SkinDefinition skin)
        {
            if (IsUnlocked(skin))
                return false;

            return skin.unlockCondition switch
            {
                SkinUnlockCondition.Coins => CurrencyWallet.Coins >= skin.unlockValue,
                SkinUnlockCondition.Gems => CurrencyWallet.Gems >= skin.unlockValue,
                SkinUnlockCondition.ReachEvolution =>
                    SaveSystem.Data.highestEvolutionReached >= skin.unlockValue,
                SkinUnlockCondition.CompleteWorld =>
                    SaveSystem.Data.highestWorldUnlocked >= skin.unlockValue,
                _ => false
            };
        }

        public bool TryUnlock(SkinDefinition skin)
        {
            if (!CanUnlock(skin))
                return false;

            bool paid = skin.unlockCondition switch
            {
                SkinUnlockCondition.Coins => CurrencyWallet.SpendCoins(skin.unlockValue),
                SkinUnlockCondition.Gems => CurrencyWallet.SpendGems(skin.unlockValue),
                _ => true // achievement-based skins are free once earned
            };

            if (!paid)
                return false;

            SaveSystem.Data.unlockedSkinIds.Add(skin.id);
            SaveSystem.Save();
            return true;
        }

        public void Equip(SkinDefinition skin)
        {
            if (!IsUnlocked(skin))
                return;

            SaveSystem.Data.equippedSkinId = skin.id;
            SaveSystem.Save();
        }
    }
}
