using UnityEngine;

namespace NumberLegends.Cosmetics
{
    public enum SkinUnlockCondition
    {
        Coins,
        Gems,
        ReachEvolution,   // e.g. Golden 67 skin requires becoming 67
        CompleteWorld
    }

    /// <summary>
    /// Cosmetic skin (PDR §20): Pirate, Ninja, Robot, Space, Rainbow, Golden 67.
    /// Purely visual — no pay-to-win.
    /// </summary>
    [CreateAssetMenu(menuName = "Number Legends/Skin", fileName = "Skin_Pirate")]
    public class SkinDefinition : ScriptableObject
    {
        public string id = "pirate";
        public string displayName = "Pirate";
        public Sprite icon;
        [Tooltip("Material/attachment override set applied to the Spine rig.")]
        public Material overrideMaterial;

        [Header("Unlock")]
        public SkinUnlockCondition unlockCondition = SkinUnlockCondition.Coins;
        [Tooltip("Coins/gems cost, evolution number, or world index depending on the condition.")]
        public int unlockValue = 500;
    }
}
