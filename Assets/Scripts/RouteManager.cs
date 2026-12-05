using System;
using System.Collections.Generic;
using UnityEngine;

namespace RickshawFleetEmpire
{
    [Serializable]
    public class RouteInfo
    {
        public string routeName;
        public int unlockCost;
        public int fare;
        public float distanceKm;
        public bool isUnlocked;
        public List<string> deployedRickshaws = new List<string>();

        public int DeployedCount => deployedRickshaws.Count;
    }

    public class RouteManager : MonoBehaviour
    {
        public static RouteManager Instance { get; private set; }

        public List<RouteInfo> routes = new List<RouteInfo>();

        public event Action<RouteInfo> OnRouteUnlocked;
        public event Action<string, int> OnRickshawDeployed;

        private RickshawManager rickshawManager;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            routes.Add(new RouteInfo { routeName = "Bada Bazaar Market", unlockCost = 0, fare = 50, distanceKm = 2f, isUnlocked = true });
            routes.Add(new RouteInfo { routeName = "City University Campus", unlockCost = 5000, fare = 120, distanceKm = 5f });
            routes.Add(new RouteInfo { routeName = "Metro International Airport", unlockCost = 25000, fare = 300, distanceKm = 12f });
        }

        private void Start()
        {
            rickshawManager = FindObjectOfType<RickshawManager>();
        }

        public RouteInfo GetRoute(int index)
        {
            if (index < 0 || index >= routes.Count) return null;
            return routes[index];
        }

        public int FareForRoute(int index)
        {
            var route = GetRoute(index);
            return route == null ? 0 : route.fare;
        }

        public bool UnlockRoute(int index)
        {
            var route = GetRoute(index);
            if (route == null || route.isUnlocked) return false;
            if (rickshawManager != null && !rickshawManager.SpendCoins(route.unlockCost)) return false;
            route.isUnlocked = true;
            OnRouteUnlocked?.Invoke(route);
            return true;
        }

        public bool DeployRickshaw(string rickshawId, int routeIndex)
        {
            var route = GetRoute(routeIndex);
            if (route == null || !route.isUnlocked) return false;
            if (route.deployedRickshaws.Contains(rickshawId)) return false;
            foreach (var r in routes) r.deployedRickshaws.Remove(rickshawId);
            route.deployedRickshaws.Add(rickshawId);
            OnRickshawDeployed?.Invoke(rickshawId, routeIndex);
            return true;
        }

        public void RecallRickshaw(string rickshawId)
        {
            foreach (var r in routes) r.deployedRickshaws.Remove(rickshawId);
        }

        public int DeployedOnRoute(int index)
        {
            var route = GetRoute(index);
            return route == null ? 0 : route.DeployedCount;
        }

        public int UnlockedCount => routes.FindAll(r => r.isUnlocked).Count;
    }
}
