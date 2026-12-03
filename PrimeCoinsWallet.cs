using System;
using REALDRIVE8D.SaveSystem;

namespace REALDRIVE8D.Economy
{
    /// <summary>Local-only in-game currency. No real-money value or cash-out.</summary>
    public static class PrimeCoinsWallet
    {
        public const int WelcomeBonus = 1000;
        public static int Balance { get; private set; }
        public static event Action<int> BalanceChanged;

        public static void Initialize()
        {
            var save = LocalSaveService.Load();
            Balance = Math.Max(0, save.primeCoins);
            if (!save.welcomeBonusGranted)
            {
                Balance += WelcomeBonus;
                save.welcomeBonusGranted = true;
                save.primeCoins = Balance;
                LocalSaveService.Save(save);
            }
            BalanceChanged?.Invoke(Balance);
        }

        public static bool TrySpend(int amount)
        {
            if (amount < 0 || Balance < amount) return false;
            Balance -= amount;
            Persist();
            return true;
        }

        public static void Add(int amount)
        {
            if (amount <= 0) return;
            checked { Balance += amount; }
            Persist();
        }

        public static bool TryRepairVehicle()
        {
            const int repairCost = 500;
            return TrySpend(repairCost);
        }

        private static void Persist()
        {
            LocalSaveService.SaveWallet(Balance);
            BalanceChanged?.Invoke(Balance);
        }
    }
}
