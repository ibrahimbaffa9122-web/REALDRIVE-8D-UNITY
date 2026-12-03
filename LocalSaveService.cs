using System;
using System.IO;
using UnityEngine;

namespace REALDRIVE8D.SaveSystem
{
    [Serializable]
    public class CareerSaveData
    {
        public int primeCoins;
        public bool welcomeBonusGranted;
        public string selectedVehicleId = "starter_sedan";
        public string[] ownedVehicleIds = { "starter_sedan" };
        public int careerLevel;
    }

    /// <summary>Simple local JSON save. Add versioning/migration before production.</summary>
    public static class LocalSaveService
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "realdrive8d_save.json");
        private static CareerSaveData cached;

        public static void Initialize() => Load();

        public static CareerSaveData Load()
        {
            if (cached != null) return cached;
            try
            {
                if (File.Exists(SavePath))
                    cached = JsonUtility.FromJson<CareerSaveData>(File.ReadAllText(SavePath));
            }
            catch (Exception e) { Debug.LogWarning($"Save load failed: {e.Message}"); }
            if (cached == null) cached = new CareerSaveData();
            return cached;
        }

        public static void Save(CareerSaveData data)
        {
            cached = data ?? new CareerSaveData();
            try
            {
                string temp = SavePath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(cached, true));
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(temp, SavePath);
            }
            catch (Exception e) { Debug.LogError($"Save failed: {e.Message}"); }
        }

        public static void SaveWallet(int balance)
        {
            var data = Load();
            data.primeCoins = Mathf.Max(0, balance);
            Save(data);
        }
    }
}
