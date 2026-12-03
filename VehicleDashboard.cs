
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
            if (speedText == null || vehicle == null)
                return;

            speedText.text =
                Mathf.RoundToInt(vehicle.SpeedKph) + " KM/H";
        }

        private void UpdateRPM()
        {
            if (rpmText == null || transmission == null)
                return;

            rpmText.text =
                Mathf.RoundToInt(transmission.EngineRpm) + " RPM";
        }

        private void UpdateGear()
        {
            if (gearText == null || transmission == null)
                return;

            if (transmission.Gear == -1)
                gearText.text = "R";
            else if (transmission.Gear == 0)
                gearText.text = "N";
            else
                gearText.text = transmission.Gear.ToString();
        }

        private void UpdateEngineStatus()
        {
            if (engineStatusText == null || transmission == null)
                return;

            if (transmission.IsStalled)
                engineStatusText.text = "ENGINE STALLED";
            else if (transmission.IsEngineRunning)
                engineStatusText.text = "ENGINE RUNNING";
            else if (transmission.IgnitionOn)
                engineStatusText.text = "IGNITION ON";
            else
                engineStatusText.text = "ENGINE OFF";
        }
    }
}
