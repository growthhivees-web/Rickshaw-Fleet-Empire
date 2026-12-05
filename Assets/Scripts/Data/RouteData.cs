using UnityEngine;

namespace RickshawFleetEmpire
{
    [CreateAssetMenu(fileName = "Route", menuName = "RickshawFleet/Route")]
    public class RouteData : ScriptableObject
    {
        public string routeName;
        public string startPoint;
        public string endPoint;
        public float distanceKm;
        public int baseFare;
        public int unlockCost;
        public int requiredLevel;
        public Color zoneColor = Color.white;
    }
}
