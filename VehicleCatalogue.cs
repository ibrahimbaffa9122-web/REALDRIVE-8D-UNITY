using System;
using System.Collections.Generic;
using UnityEngine;

namespace RealDrive8D.Vehicles
{
    public enum VehicleClass
    {
        Sedan,
        Muscle,
        Supercar,
        Bus,
        Truck
    }

    [Serializable]
    public class VehicleEntry
    {
        public string id;
        public string displayName;
        public VehicleClass vehicleClass;
        [Min(0)] public int pricePC;
        [Min(1)] public int maxSpeedKph = 160;
        [Min(0)] public float acceleration = 8f;
        [Min(0)] public float handling = 5f;
        public bool availableFromStart;
    }

    [CreateAssetMenu(fileName = "VehicleCatalogue", menuName = "REALDRIVE 8D/Vehicle Catalogue")]
    public class VehicleCatalogue : ScriptableObject
    {
        [SerializeField] private List<VehicleEntry> vehicles = new List<VehicleEntry>();
        public IReadOnlyList<VehicleEntry> Vehicles => vehicles;

        public VehicleEntry Find(string vehicleId)
        {
            return vehicles.Find(v => v != null &&
                string.Equals(v.id, vehicleId, StringComparison.OrdinalIgnoreCase));
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            var usedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var vehicle in vehicles)
            {
                if (vehicle == null) continue;

                if (string.IsNullOrWhiteSpace(vehicle.id))
                    vehicle.id = string.IsNullOrWhiteSpace(vehicle.displayName)
                        ? "vehicle"
                        : vehicle.displayName.Trim().ToLowerInvariant().Replace(" ", "-");

                vehicle.id = vehicle.id.Trim();
                if (!usedIds.Add(vehicle.id))
                    Debug.LogWarning($"REALDRIVE 8D: duplicate vehicle ID '{vehicle.id}'.", this);

                vehicle.pricePC = Mathf.Max(0, vehicle.pricePC);
                vehicle.maxSpeedKph = Mathf.Max(1, vehicle.maxSpeedKph);
                vehicle.acceleration = Mathf.Max(0, vehicle.acceleration);
                vehicle.handling = Mathf.Max(0, vehicle.handling);
            }
        }
#endif
    }
}
