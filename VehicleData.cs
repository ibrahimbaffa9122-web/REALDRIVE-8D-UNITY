using System;
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public enum VehicleClass { Sedan, Muscle, Supercar, Bus, Truck }

    [Serializable]
    public class VehicleData
    {
        public string id;
        public string displayName;
        public VehicleClass vehicleClass;
        [Min(0)] public int pricePC;
        public float massKg = 1500f;
        public float maxSpeedKph = 180f;
        public float enginePower = 120f;
    }

    [CreateAssetMenu(menuName = "REALDRIVE 8D/Vehicle Catalogue")]
    public class VehicleCatalogue : ScriptableObject
    {
        public VehicleData[] vehicles;
    }
}
