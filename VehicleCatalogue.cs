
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
        public VehicleData[] vehicles =
        {
            new VehicleData {
                id = "starter_sedan",
                displayName = "Starter Sedan",
                vehicleClass = VehicleClass.Sedan,
                pricePC = 0,
                maxSpeedKph = 120,
                availableFromStart = true
            },

            new VehicleData {
                id = "sedan_bmw", displayName = "BMW Sedan",
                vehicleClass = VehicleClass.Sedan,
                pricePC = 4500, maxSpeedKph = 220,
                acceleration = 6f, handling = 8f
            },
            new VehicleData {
                id = "sedan_audi", displayName = "Audi Sedan",
                vehicleClass = VehicleClass.Sedan,
                pricePC = 4200, maxSpeedKph = 215,
                acceleration = 6.5f, handling = 8f
            },
            new VehicleData {
                id = "sedan_honda", displayName = "Honda Sedan",
                vehicleClass = VehicleClass.Sedan,
                pricePC = 2800, maxSpeedKph = 190,
                acceleration = 8f, handling = 7f
            },
            new VehicleData {
                id = "sedan_toyota", displayName = "Toyota Sedan",
                vehicleClass = VehicleClass.Sedan,
                pricePC = 3000, maxSpeedKph = 185,
                acceleration = 8f, handling = 7f
            },

            new VehicleData {
                id = "muscle_dodge", displayName = "Dodge Muscle",
                vehicleClass = VehicleClass.Muscle,
                pricePC = 6500, maxSpeedKph = 250,
                acceleration = 4.5f, handling = 7f
            },
            new VehicleData {
                id = "muscle_mustang", displayName = "Mustang",
                vehicleClass = VehicleClass.Muscle,
                pricePC = 6800, maxSpeedKph = 255,
                acceleration = 4.3f, handling = 7.5f
            },
            new VehicleData {
                id = "muscle_nissan", displayName = "Nissan Performance",
                vehicleClass = VehicleClass.Muscle,
                pricePC = 7000, maxSpeedKph = 260,
                acceleration = 4.2f, handling = 8f
            },
            new VehicleData {
                id = "muscle_bmw", displayName = "BMW M Performance",
                vehicleClass = VehicleClass.Muscle,
                pricePC = 7200, maxSpeedKph = 265,
                acceleration = 4f, handling = 8.5f
            },

            new VehicleData {
                id = "supercar_ferrari", displayName = "Ferrari",
                vehicleClass = VehicleClass.Supercar,
                pricePC = 15000, maxSpeedKph = 330,
                acceleration = 2.9f, handling = 9.5f
            },
            new VehicleData {
                id = "supercar_porsche", displayName = "Porsche",
                vehicleClass = VehicleClass.Supercar,
                pricePC = 13500, maxSpeedKph = 310,
                acceleration = 3.2f, handling = 9.5f
            },

            new VehicleData {
                id = "bus_coaster", displayName = "Toyota Coaster",
                vehicleClass = VehicleClass.Bus,
                pricePC = 8000, maxSpeedKph = 130,
                acceleration = 12f, handling = 5f,
                massKg = 4500f
            },
            new VehicleData {
                id = "bus_hiace", displayName = "Toyota HiAce",
                vehicleClass = VehicleClass.Bus,
                pricePC = 5500, maxSpeedKph = 160,
                acceleration = 9f, handling = 6f,
                massKg = 2800f
            },

            new VehicleData {
                id = "truck_ram", displayName = "RAM Truck",
                vehicleClass = VehicleClass.Truck,
                pricePC = 7500, maxSpeedKph = 180,
                acceleration = 8f, handling = 6f,
                massKg = 3000f
            },
            new VehicleData {
                id = "truck_ford", displayName = "Ford Truck",
                vehicleClass = VehicleClass.Truck,
                pricePC = 7000, maxSpeedKph = 175,
                acceleration = 8.5f, handling = 6f,
                massKg = 2900f
            },
            new VehicleData {
                id = "truck_hilux", displayName = "Toyota Hilux",
                vehicleClass = VehicleClass.Truck,
                pricePC = 5000, maxSpeedKph = 170,
                acceleration = 9f, handling = 7f,
                massKg = 2200f
            }
        };

        public VehicleData Find(string vehicleId)
        {
            if (string.IsNullOrWhiteSpace(vehicleId) || vehicles == null)
                return null;

            foreach (VehicleData vehicle in vehicles)
            {
                if (vehicle != null &&
                    string.Equals(vehicle.id, vehicleId,
                        StringComparison.OrdinalIgnoreCase))
                    return vehicle;
            }

            return null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (vehicles == null) return;

            foreach (VehicleData vehicle in vehicles)
            {
                if (vehicle == null) continue;

                vehicle.pricePC = Mathf.Max(0, vehicle.pricePC);
                vehicle.maxSpeedKph = Mathf.Max(1, vehicle.maxSpeedKph);
                vehicle.acceleration = Mathf.Max(0f, vehicle.acceleration);
                vehicle.handling = Mathf.Max(0f, vehicle.handling);
                vehicle.massKg = Mathf.Max(1f, vehicle.massKg);
                vehicle.enginePower = Mathf.Max(0f, vehicle.enginePower);
            }
        }
#endif
    }
}
