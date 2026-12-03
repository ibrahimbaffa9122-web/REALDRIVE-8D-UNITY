
using UnityEngine;
using UnityEngine.UI;

namespace REALDRIVE8D.Vehicles
{
    public sealed class VehicleDashboard : MonoBehaviour
    {
        [Header("Vehicle Systems")]
        [SerializeField] private VehiclePhysicsController vehicle;
        [SerializeField] private TransmissionController transmission;

        [Header("Dashboard Displays")]
        [SerializeField] private Text speedText;
        [SerializeField] private Text rpmText;
        [SerializeField] private Text gearText;
        [SerializeField] private Text engineStatusText;

        private void Update()
        {
            UpdateSpeed();
            UpdateRPM();
            UpdateGear();
            UpdateEngineStatus();
        }

        private void UpdateSpeed()
        {
            if (vehicle == null || speedText == null) return;

            speedText.text = Mathf.RoundToInt(vehicle.SpeedKph)
                .ToString("000") + " KM/H";
        }

        private void UpdateRPM()
        {
            if (transmission == null || rpmText == null) return;

            rpmText.text = Mathf.RoundToInt(transmission.EngineRpm)
                .ToString("0000") + " RPM";
        }

        private void UpdateGear()
        {
            if (transmission == null || gearText == null) return;

            int gear = transmission.Gear;

            if (gear == -1)
                gearText.text = "R";
            else if (gear == 0)
                gearText.text = "N";
            else
                gearText.text = gear.ToString();
        }

        private void UpdateEngineStatus()
        {
            if (transmission == null || engineStatusText == null)
                return;

            engineStatusText.text = transmission.IsStalled
                ? "ENGINE STALLED"
                : "ENGINE ON";
        }
    }
}
