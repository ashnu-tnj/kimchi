using NumberLegends.Combat;
using UnityEngine;

namespace NumberLegends.Evolution
{
    /// <summary>
    /// Designer-authored definition of one evolution stage (PDR §9–10).
    /// Eight assets are expected: 1, 2, 5, 10, 20, 35, 50, 67.
    /// </summary>
    [CreateAssetMenu(menuName = "Number Legends/Evolution Stage", fileName = "Stage_1")]
    public class EvolutionStage : ScriptableObject
    {
        [Header("Identity")]
        public int number = 1;
        public string theme = "Explorer";

        [Header("Unlock")]
        [Tooltip("Player level at which this stage is reached.")]
        public int requiredLevel = 1;

        [Header("Power")]
        [Tooltip("Multiplies base health and damage. Every evolution must feel meaningful.")]
        public float powerMultiplier = 1f;
        [Tooltip("Hero scale — evolutions visibly grow the character (PDR §10).")]
        public float visualScale = 1f;

        [Header("Visuals")]
        [Tooltip("Spine-rigged character prefab for this stage (armor, effects, personality).")]
        public GameObject characterPrefab;
        public Projectile attackProjectilePrefab;
        [Tooltip("Light pillars + particle storm played on evolution (PDR §16).")]
        public GameObject evolutionVfxPrefab;

        [Header("Ability")]
        [Tooltip("Ability prefab granted at this stage (Dash, Magic Bolt, ...). " +
                 "Stage 67 may grant several.")]
        public GameObject[] abilityPrefabs;

        public bool IsLegendary => number == 67;
    }
}
