using System;
using UnityEngine;

namespace REALDRIVE8D.Vehicles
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
    public class VehicleData
    {
        public string id;
        public string displayName;
        public VehicleClass vehicleClass;

        [Min(0)] public int pricePC;
        [Min(1)] public int maxSpeedKph = 160;
        [Min(0f)] public float acceleration = 8f;
        [Min(0f)] public float handling = 5f;
        [Min(1f)] public float massKg = 1500f;
        [Min(0f)] public float enginePower = 120f;
        public bool availableFromStart;
    }

    [CreateAssetMenu(
        fileName = "VehicleCatalogue",
        menuName = "REALDRIVE 8D/Vehicle Catalogue")]
    public class VehicleCatalogue : ScriptableObject
    {
        public VehicleData[] vehicles = Array.Empty<VehicleData>();

        public VehicleData Find(string vehicleId)
        {
            if (string.IsNullOrWhiteSpace(vehicleId) || vehicles == null)
                return null;

            foreach (VehicleData vehicle in vehicles)
            {
                if (vehicle != null &&
                    string.Equals(vehicle.id, vehicleId, StringComparison.OrdinalIgnoreCase))
                    return vehicle;
            }

            return null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (vehicles == null)
                vehicles = Array.Empty<VehicleData>();

            foreach (VehicleData vehicle in vehicles)
            {
                if (vehicle == null)
                    continue;

                if (string.IsNullOrWhiteSpace(vehicle.id))
                {
                    vehicle.id = string.IsNullOrWhiteSpace(vehicle.displayName)
                        ? "vehicle"
                        : vehicle.displayName.Trim().ToLowerInvariant().Replace(" ", "-");
                }

                vehicle.id = vehicle.id.Trim();
                vehicle.pricePC = Mathf.Max(0, vehicle.pricePC);
                vehicle.maxSpeedKph = Mathf.Max(1, vehicle.maxSpeedKph);
                vehicle.acceleration = Mathf.Max(0f, vehicle.acceleration);
                vehicle.handling = Mathf.Max(0f, vehicle.handling);
                vehicle.massKg = Mathf.Max(1f, vehicle.massKg);
                vehicle.enginePower = Mathf.Max(0f, vehicle.enginePower);
            }

            for (int i = 0; i < vehicles.Length; i++)
            {
                if (vehicles[i] == null || string.IsNullOrWhiteSpace(vehicles[i].id))
                    continue;

                for (int j = i + 1; j < vehicles.Length; j++)
                {
                    if (vehicles[j] != null &&
                        string.Equals(vehicles[i].id, vehicles[j].id,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.LogWarning(
                            $"REALDRIVE 8D: duplicate vehicle ID '{vehicles[i].id}'.",
                            this);
                    }
                }
            }
        }
#endif
    }
}
