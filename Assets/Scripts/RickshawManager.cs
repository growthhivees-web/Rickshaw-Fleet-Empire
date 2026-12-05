using System;
using System.Collections.Generic;
using UnityEngine;

namespace RickshawFleetEmpire
{
    [Serializable]
    public class RickshawData
    {
        public string id;
        public int speedLevel = 1;
        public int capacityLevel = 1;
        public string driverName = "";
        public bool isActive = true;

        public float Speed => 6f + (speedLevel - 1) * 1.5f;
        public int Capacity => 2 + (capacityLevel - 1);
    }

    public class RickshawManager : MonoBehaviour
    {
        public static RickshawManager Instance { get; private set; }

        [Header("Economy")]
        public int coins = 5000;
        public int baseCost = 1000;
        public int maxRickshaws = 12;

        [Header("Upgrades")]
        public int speedUpgradeCost = 400;
        public int capacityUpgradeCost = 600;
        public int maxLevel = 5;

        public List<RickshawData> rickshaws = new List<RickshawData>();

        public event Action<int> OnCoinsChanged;
        public event Action<RickshawData> OnRickshawBought;
        public event Action<RickshawData> OnRickshawUpgraded;

        private int nextId = 1;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public int NextCost => baseCost * (rickshaws.Count + 1);
        public int RickshawCount => rickshaws.Count;
        public bool CanBuy => rickshaws.Count < maxRickshaws && coins >= NextCost;

        public void AddCoins(int amount)
        {
            coins = Mathf.Max(0, coins + amount);
            OnCoinsChanged?.Invoke(coins);
        }
        public bool SpendCoins(int amount)
        {
            if (amount < 0 || coins < amount) return false;
            coins -= amount;
            OnCoinsChanged?.Invoke(coins);
            return true;
        }
        public bool BuyRickshaw()
        {
            if (!CanBuy) return false;
            int cost = NextCost;
            if (!SpendCoins(cost)) return false;
            var rickshaw = new RickshawData { id = "R" + nextId++ };
            rickshaws.Add(rickshaw);
            OnRickshawBought?.Invoke(rickshaw);
            return true;
        }
        public RickshawData GetRickshaw(string id) => rickshaws.Find(r => r.id == id);
        public bool UpgradeSpeed(string id)
        {
            var r = GetRickshaw(id);
            if (r == null || r.speedLevel >= maxLevel) return false;
            if (!SpendCoins(speedUpgradeCost * r.speedLevel)) return false;
            r.speedLevel++;
            OnRickshawUpgraded?.Invoke(r);
            return true;
        }
        public bool UpgradeCapacity(string id)
        {
            var r = GetRickshaw(id);
            if (r == null || r.capacityLevel >= maxLevel) return false;
            if (!SpendCoins(capacityUpgradeCost * r.capacityLevel)) return false;
            r.capacityLevel++;
            OnRickshawUpgraded?.Invoke(r);
            return true;
        }
        public void AssignDriver(string rickshawId, string driverName)
        {
            var r = GetRickshaw(rickshawId);
            if (r != null) r.driverName = driverName;
        }
    }
}
