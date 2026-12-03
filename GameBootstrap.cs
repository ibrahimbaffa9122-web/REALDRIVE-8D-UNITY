using UnityEngine;
using REALDRIVE8D.Economy;
using REALDRIVE8D.SaveSystem;

namespace REALDRIVE8D.Core
{
    /// <summary>Scene-level entry point. Attach to a bootstrap GameObject.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            LocalSaveService.Initialize();
            PrimeCoinsWallet.Initialize();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) LocalSaveService.SaveWallet(PrimeCoinsWallet.Balance);
        }

        private void OnApplicationQuit()
        {
            LocalSaveService.SaveWallet(PrimeCoinsWallet.Balance);
        }
    }
}
