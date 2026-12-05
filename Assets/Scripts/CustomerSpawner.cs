using System;
using System.Collections.Generic;
using UnityEngine;

namespace RickshawFleetEmpire
{
    public class CustomerSpawner : MonoBehaviour
    {
        [Header("Setup")]
        public GameObject passengerPrefab;
        public GameObject bubblePrefab;
        public Transform[] stops;
        public int routeIndex = 0;

        [Header("Spawning")]
        public float spawnInterval = 3f;
        public int maxPassengers = 10;
        public float walkSpeed = 2f;
        public float bubbleHeight = 1.6f;

        public event Action<Transform> OnPassengerArrived;
        public event Action<Transform> OnPassengerSpawned;

        private readonly List<Passenger> passengers = new List<Passenger>();
        private float spawnTimer;
        private RouteManager routeManager;
        private RickshawManager rickshawManager;
        private class Passenger
        {
            public Transform transform;
            public List<Vector3> waypoints = new List<Vector3>();
            public int waypointIndex;
            public GameObject bubble;
            public bool arrived;
        }
        private void Start()
        {
            routeManager = FindObjectOfType<RouteManager>();
            rickshawManager = FindObjectOfType<RickshawManager>();
        }
        private void Update()
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                SpawnPassenger();
            }
            MovePassengers();
        }
        public void SpawnPassenger()
        {
            if (passengerPrefab == null || stops == null || stops.Length < 2) return;
            if (passengers.Count >= maxPassengers) return;
            Transform t = Instantiate(passengerPrefab, stops[0].position, Quaternion.identity).transform;
            var passenger = new Passenger { transform = t };
            for (int i = 1; i < stops.Length; i++) passenger.waypoints.Add(stops[i].position);
            if (bubblePrefab != null)
            {
                passenger.bubble = Instantiate(bubblePrefab, t.position + Vector3.up * bubbleHeight, Quaternion.identity, t);
                passenger.bubble.SetActive(false);
            }
            passengers.Add(passenger);
            OnPassengerSpawned?.Invoke(t);
        }
        private void MovePassengers()
        {
            for (int i = passengers.Count - 1; i >= 0; i--)
            {
                var p = passengers[i];
                if (p.arrived) continue;
                if (p.waypointIndex >= p.waypoints.Count)
                {
                    Arrive(p);
                    continue;
                }
                Vector3 target = p.waypoints[p.waypointIndex];
                p.transform.position = Vector3.MoveTowards(p.transform.position, target, walkSpeed * Time.deltaTime);
                if (Vector3.Distance(p.transform.position, target) < 0.05f) p.waypointIndex++;
            }
        }
        private void Arrive(Passenger p)
        {
            p.arrived = true;
            if (p.bubble != null) p.bubble.SetActive(true);
            if (routeManager != null && rickshawManager != null)
                rickshawManager.AddCoins(routeManager.FareForRoute(routeIndex));
            OnPassengerArrived?.Invoke(p.transform);
        }
        public void ClearPassengers()
        {
            foreach (var p in passengers) if (p.transform != null) Destroy(p.transform.gameObject);
            passengers.Clear();
        }

        public int PassengerCount => passengers.Count;
    }
}
