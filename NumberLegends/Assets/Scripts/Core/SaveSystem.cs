using System;
using System.Collections.Generic;
using UnityEngine;

namespace NumberLegends.Core
{
    [Serializable]
    public class SaveData
    {
        public int coins;
        public int gems;
        public int upgradePoints;
        public int highestWorldUnlocked;
        public int highestEvolutionReached = 1;

        // Permanent upgrade ranks (PDR §19).
        public int healthRank;
        public int damageRank;
        public int speedRank;
        public int xpGainRank;
        public int petStrengthRank;

        public List<string> unlockedSkinIds = new();
        public List<string> unlockedCompanionIds = new();
        public string equippedSkinId = "";
    }

    /// <summary>
    /// Local-only persistence via PlayerPrefs JSON. No accounts, no network —
    /// appropriate for the 6–12 audience.
    /// </summary>
    public static class SaveSystem
    {
        private const string SaveKey = "NumberLegendsSave";

        private static SaveData _data;

        public static SaveData Data => _data ??= Load();

        public static void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            _data = new SaveData();
            Save();
        }

        private static SaveData Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json))
                return new SaveData();

            try
            {
                return JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Corrupt save data, starting fresh: {e.Message}");
                return new SaveData();
            }
        }
    }
}
