using UnityEngine;

namespace RickshawFleetEmpire
{
    [CreateAssetMenu(fileName = "Driver", menuName = "RickshawFleet/Driver")]
    public class DriverData : ScriptableObject
    {
        public string driverName;
        public int skillLevel = 1;
        public float speedMultiplier = 1f;
        public int hireCost;
        public int dailyWage;
        public bool unlocked;
        public Color shirtColor = Color.white;
    }
}
