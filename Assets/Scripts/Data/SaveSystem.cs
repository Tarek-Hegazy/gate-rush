using System;
using UnityEngine;

namespace GateRush.Data
{
    [Serializable]
    public sealed class SaveData
    {
        public int saveVersion = SaveSystem.CurrentVersion;
        public int gold = 500;
        public int gems = 30;
        public int level = 1;
        public int maxLevel = 1;
        public int totalStars;
        public int fireRateLevel;
        public int powerLevel;
        public int baseHpLevel;
        public int incomeLevel;
        public int cardsOpened;
        public int lastGoldReward;
    }

    /// <summary>
    /// Local save with an explicit version and a migration hook, so a content or app
    /// update never wipes a player's progress.
    /// </summary>
    public static class SaveSystem
    {
        public const int CurrentVersion = 2;
        private const string Key = "gate_rush_save";

        public static SaveData Data { get; private set; }

        public static SaveData Load()
        {
            if (Data != null) return Data;
            string json = PlayerPrefs.GetString(Key, string.Empty);
            SaveData data = null;
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    data = JsonUtility.FromJson<SaveData>(json);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[GateRush] Save unreadable, starting fresh: " + e.Message);
                }
            }

            if (data == null) data = new SaveData();
            data = Migrate(data);
            Data = data;
            return Data;
        }

        private static SaveData Migrate(SaveData data)
        {
            if (data.saveVersion < 1)
            {
                data.gold = 500;
                data.gems = 30;
                data.saveVersion = 1;
            }

            if (data.saveVersion < 2)
            {
                if (data.level < 1) data.level = 1;
                if (data.maxLevel < data.level) data.maxLevel = data.level;
                data.saveVersion = 2;
            }

            return data;
        }

        public static void Save()
        {
            if (Data == null) return;
            Data.saveVersion = CurrentVersion;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public static void Reset()
        {
            Data = new SaveData();
            Save();
        }
    }
}
