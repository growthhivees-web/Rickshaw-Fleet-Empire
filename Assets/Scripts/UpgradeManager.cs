using System;
using UnityEngine;

namespace RickshawFleetEmpire
{
    /// <summary>Four fleet upgrades with 1.15x cost scaling per level. Coins are kept here; derived stats and events expose the results, so no other script is required.</summary>
    public class UpgradeManager : MonoBehaviour
    {
        [Serializable]
        public class UpgradeDefinition
        {
            public string id;
            public string displayName;
            public int baseCost = 100;
            public int maxLevel = 10;
        }

        [Header("Upgrades")]
        public UpgradeDefinition[] upgrades =
        {
            new UpgradeDefinition { id = "rickshaw", displayName = "Buy New Rickshaw", baseCost = 100, maxLevel = 20 },
            new UpgradeDefinition { id = "driver", displayName = "Hire Driver", baseCost = 150, maxLevel = 20 },
            new UpgradeDefinition { id = "engine", displayName = "Engine Speed", baseCost = 200, maxLevel = 10 },
            new UpgradeDefinition { id = "fare", displayName = "Fare / Seat", baseCost = 120, maxLevel = 10 },
        };

        [Header("Economy")]
        public float costScaling = 1.15f;
        public int coins;

        public int RickshawCount => 1 + GetLevel("rickshaw");
        public int DriverCount => GetLevel("driver");
        public float EngineSpeedMultiplier => 1f + GetLevel("engine") * 0.1f;
        public int FarePerSeat => 10 + GetLevel("fare") * 5;

        public event Action<string, int> OnUpgradePurchased;
        public event Action<int> OnCoinsChanged;

        private int[] levels;

        private void Awake() { levels = new int[upgrades.Length]; }

        public int GetLevel(string id)
        {
            int index = IndexOf(id);
            return index < 0 ? 0 : levels[index];
        }

        public int GetLevel(int index) { return IsValidIndex(index) ? levels[index] : 0; }

        public int GetCost(int index)
        {
            if (!IsValidIndex(index)) return int.MaxValue;
            return Mathf.RoundToInt(upgrades[index].baseCost * Mathf.Pow(costScaling, levels[index]));
        }

        public bool CanAfford(int index)
        {
            return IsValidIndex(index) && levels[index] < upgrades[index].maxLevel && coins >= GetCost(index);
        }

        public bool BuyUpgrade(int index)
        {
            if (!CanAfford(index)) return false;
            coins -= GetCost(index);
            levels[index]++;
            OnCoinsChanged?.Invoke(coins);
            OnUpgradePurchased?.Invoke(upgrades[index].id, levels[index]);
            return true;
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            coins += amount;
            OnCoinsChanged?.Invoke(coins);
        }

        private int IndexOf(string id)
        {
            for (int i = 0; i < upgrades.Length; i++)
                if (upgrades[i].id == id) return i;
            return -1;
        }

        private bool IsValidIndex(int index) { return index >= 0 && index < upgrades.Length; }
    }
}
