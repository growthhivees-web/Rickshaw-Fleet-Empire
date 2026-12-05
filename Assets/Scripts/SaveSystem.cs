using System;
using UnityEngine;

namespace RickshawFleetEmpire
{
    [Serializable]
    public class SaveData
    {
        public float cash = 500f;
        public int rickshaws = 1;
        public int drivers = 1;
        public int routes = 1;
        public int[] upgrades = new int[6];
        public long lastSaveTime;
    }

    public static class SaveSystem
    {
        private const string SaveKey = "RickshawFleetEmpire_Save_v1";

        public static SaveData Current { get; private set; } = new SaveData();

        public static void SaveGame()
        {
            EconomyManager economy = EconomyManager.Instance;
            if (economy == null) return;
            Current.cash = economy.Cash;
            Current.rickshaws = economy.RickshawCount;
            Current.drivers = economy.DriverCount;
            Current.routes = economy.RouteCount;
            Current.upgrades = economy.UpgradeLevels;
            Current.lastSaveTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Current));
            PlayerPrefs.Save();
        }

        public static void LoadGame()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                SaveData loaded = JsonUtility.FromJson<SaveData>(json);
                if (loaded != null) Current = loaded;
            }
            else
            {
                Current = new SaveData();
            }
            if (EconomyManager.Instance != null)
                EconomyManager.Instance.LoadFromSave(Current);
        }

        public static float SecondsSinceLastSave()
        {
            if (Current == null || Current.lastSaveTime <= 0) return 0f;
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return Mathf.Max(0f, now - Current.lastSaveTime);
        }

        public static void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            Current = new SaveData();
            if (EconomyManager.Instance != null)
                EconomyManager.Instance.LoadFromSave(Current);
        }
    }
}
