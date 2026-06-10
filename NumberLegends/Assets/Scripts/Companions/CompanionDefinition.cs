using UnityEngine;

namespace NumberLegends.Companions
{
    public enum CompanionRole
    {
        FireAttacker,   // Dragon
        CoinCollector,  // Bee
        XPBooster,      // Owl
        ShieldSupport,  // Cloud
        LaserSupport    // Robot
    }

    /// <summary>Designer-authored pet definition (PDR §15).</summary>
    [CreateAssetMenu(menuName = "Number Legends/Companion", fileName = "Companion_Dragon")]
    public class CompanionDefinition : ScriptableObject
    {
        public string id = "dragon";
        public string displayName = "Dragon";
        public Sprite icon;
        public CompanionRole role = CompanionRole.FireAttacker;
        public Companion prefab;

        [Header("Base power (scaled by the Pet Strength permanent upgrade)")]
        public float attackDamage = 5f;
        public float attackInterval = 1.5f;
        public float supportRadius = 6f;
        [Tooltip("XPBooster: bonus XP multiplier. ShieldSupport: heal per tick.")]
        public float supportPower = 0.2f;
    }
}
