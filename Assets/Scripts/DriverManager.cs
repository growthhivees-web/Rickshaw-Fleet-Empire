using System;
using System.Collections.Generic;
using UnityEngine;

namespace RickshawFleetEmpire
{
    [Serializable]
    public class DriverInfo
    {
        public string name;
        public int level = 1;
        public int salary = 200;
        public string assignedRickshawId = "";
        public bool isHired;

        public bool IsAssigned => !string.IsNullOrEmpty(assignedRickshawId);
    }

    public class DriverManager : MonoBehaviour
    {
        public static DriverManager Instance { get; private set; }
        [Header("Economy")]
        public int hireCost = 300;
        public int baseSalary = 200;
        public int salaryPerLevel = 100;
        public int maxLevel = 5;

        public static readonly string[] DriverNames =
        {
            "Raju", "Imran", "Vikram", "Pappu", "Tariq", "Deepak",
            "Bilal", "Suresh", "Salman", "Rohit", "Armaan", "Manoj"
        };

        public List<DriverInfo> drivers = new List<DriverInfo>();

        public event Action<DriverInfo> OnDriverHired;
        public event Action<DriverInfo> OnDriverAssigned;
        public event Action<int> OnSalariesDue;

        private RickshawManager rickshawManager;
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }
        private void Start()
        {
            rickshawManager = FindObjectOfType<RickshawManager>();
        }
        public int HiredCount => drivers.Count;
        public bool IsHired(string name) => drivers.Exists(d => d.name == name);
        public bool HireDriver(string name)
        {
            if (string.IsNullOrEmpty(name) || IsHired(name) || Array.IndexOf(DriverNames, name) < 0) return false;
            if (rickshawManager != null && !rickshawManager.SpendCoins(hireCost)) return false;
            var driver = new DriverInfo { name = name, salary = baseSalary, isHired = true };
            drivers.Add(driver);
            OnDriverHired?.Invoke(driver);
            return true;
        }
        public DriverInfo GetDriver(string name) => drivers.Find(d => d.name == name);
        public bool AssignDriver(string name, string rickshawId)
        {
            var driver = GetDriver(name);
            if (driver == null || driver.IsAssigned) return false;
            driver.assignedRickshawId = rickshawId;
            if (rickshawManager != null) rickshawManager.AssignDriver(rickshawId, name);
            OnDriverAssigned?.Invoke(driver);
            return true;
        }
        public void UnassignDriver(string name)
        {
            var driver = GetDriver(name);
            if (driver == null) return;
            if (rickshawManager != null) rickshawManager.AssignDriver(driver.assignedRickshawId, "");
            driver.assignedRickshawId = "";
        }
        public int TotalSalary()
        {
            int total = 0;
            foreach (var d in drivers) total += d.salary;
            return total;
        }
        public bool LevelUpDriver(string name)
        {
            var driver = GetDriver(name);
            if (driver == null || driver.level >= maxLevel) return false;
            driver.level++;
            driver.salary = baseSalary + (driver.level - 1) * salaryPerLevel;
            return true;
        }
        public void PayDay() => OnSalariesDue?.Invoke(TotalSalary());
    }
}
