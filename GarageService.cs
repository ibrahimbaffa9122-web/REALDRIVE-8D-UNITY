using System;
using System.Collections.Generic;
using REALDRIVE8D.Economy;
using REALDRIVE8D.SaveSystem;

namespace REALDRIVE8D.Garage
{
    /// <summary>
    /// Local garage ownership and selection. Vehicle IDs must match the catalogue IDs.
    /// The starter vehicle is already owned in CareerSaveData.
    /// </summary>
    public static class GarageService
    {
        public const int RepairCostPC = 500;

        public static event Action GarageChanged;

        public static IReadOnlyList<string> OwnedVehicleIds
        {
            get
            {
                var ids = LocalSaveService.Load().ownedVehicleIds;
                return ids ?? Array.Empty<string>();
            }
        }

        public static string SelectedVehicleId =>
            LocalSaveService.Load().selectedVehicleId;

        public static bool Owns(string vehicleId)
        {
            if (string.IsNullOrWhiteSpace(vehicleId)) return false;
            var ids = LocalSaveService.Load().ownedVehicleIds;
            if (ids == null) return false;

            foreach (var id in ids)
                if (string.Equals(id, vehicleId, StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }

        public static bool TryPurchase(string vehicleId, int pricePC)
        {
            if (string.IsNullOrWhiteSpace(vehicleId) || pricePC < 0)
                return false;

            var save = LocalSaveService.Load();
            if (Owns(vehicleId)) return false;
            if (!PrimeCoinsWallet.TrySpend(pricePC)) return false;

            var owned = new List<string>(save.ownedVehicleIds ?? Array.Empty<string>());
            owned.Add(vehicleId);
            save.ownedVehicleIds = owned.ToArray();

            // Automatically select the newly purchased vehicle.
            save.selectedVehicleId = vehicleId;
            LocalSaveService.Save(save);
            GarageChanged?.Invoke();
            return true;
        }

        public static bool TrySelect(string vehicleId)
        {
            if (!Owns(vehicleId)) return false;

            var save = LocalSaveService.Load();
            save.selectedVehicleId = vehicleId;
            LocalSaveService.Save(save);
            GarageChanged?.Invoke();
            return true;
        }

        /// <summary>Spends the agreed flat 500 PC repair fee.</summary>
        public static bool TryPayRepair()
        {
            return PrimeCoinsWallet.TrySpend(RepairCostPC);
        }
    }
}
