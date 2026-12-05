using UnityEngine;

namespace RickshawFleetEmpire
{
    public enum UpgradeType
    {
        Rickshaw,
        Engine,
        Garage,
        Route
    }

    [CreateAssetMenu(fileName = "Upgrade", menuName = "RickshawFleet/Upgrade")]
    public class UpgradeData : ScriptableObject
    {
        public string upgradeName;
        public string description;
        public UpgradeType type;
        public int level;
        public int maxLevel = 5;
        public int cost;
        public float effectValue;
    }
}
