using NumberLegends.Combat;
using UnityEngine;

namespace NumberLegends.Worlds
{
    /// <summary>
    /// One of the five worlds (PDR §12): Sunny Meadows, Candy Kingdom,
    /// Crystal Caverns, Sky Islands, Kingdom of 67.
    /// </summary>
    [CreateAssetMenu(menuName = "Number Legends/World", fileName = "World_1_SunnyMeadows")]
    public class WorldDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string displayName = "Sunny Meadows";
        public string theme = "Adventure Begins";
        [Tooltip("Scene to load for this world (registered in Build Settings / Addressables).")]
        public string sceneName = "World1_SunnyMeadows";

        [Header("Enemies (charming, never scary — PDR §13)")]
        public Enemy[] enemyPrefabs;
        public Boss bossPrefab;

        [Header("Audio (PDR §18: dynamic layers)")]
        public AudioClip explorationMusic;
        public AudioClip combatPercussionLayer;
        public AudioClip bossMusic;
    }
}
