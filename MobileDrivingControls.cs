
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public sealed class MobileDrivingControls : MonoBehaviour
    {
        [Header("Vehicle Systems")]
        [SerializeField] private VehiclePhysicsController vehicle;
        [SerializeField] private TransmissionController transmission;

        [Header("Mobile Inputs")]
        [SerializeField, Range(-1f, 1f)]
        private float steering;

        [SerializeField, Range(0f, 1f)]
        private float accelerator;

        [SerializeField, Range(0f, 1f)]
        private float brake;

        [SerializeField, Range(0f, 1f)]
        private float clutch = 1f;

        public bool IsEngineRunning()
        {
            return transmission != null &&
                   transmission.IsEngineRunning;
        }

        public bool IsEngineStalled()
        {
            return transmission != null &&
                   transmission.IsStalled;
        }

        public bool IsIgnitionOn()
        {
            return transmission != null &&
                   transmission.IgnitionOn;
        }

        public void SetSteering(float value)
        {
            steering = Mathf.Clamp(value, -1f, 1f);
            UpdateVehicle();
        }

        public void SetAccelerator(float value)
        {
            accelerator = Mathf.Clamp01(value);

            if (transmission != null)
                transmission.SetThrottle(accelerator);

            UpdateVehicle();
        }

        public void SetBrake(float value)
        {
            brake = Mathf.Clamp01(value);
            UpdateVehicle();
        }

        public void SetClutch(float value)
        {
            clutch = Mathf.Clamp01(value);

            if (transmission != null)
                transmission.SetClutch(clutch);

            UpdateVehicle();
        }

        public void SetIgnition(bool on)
        {
            if (transmission != null)
                transmission.SetIgnition(on);

            UpdateVehicle();
        }

        public bool StartEngine()
        {
            if (transmission == null)
                return false;

            bool started = transmission.StartEngine();
            UpdateVehicle();

            return started;
        }

        public void StopEngine()
        {
            if (transmission != null)
                transmission.StopEngine();

            UpdateVehicle();
        }

        public void SetHandbrake(bool active)
        {
            if (vehicle != null)
                vehicle.SetHandbrake(active);
        }

        public void SelectGear(int gear)
        {
            if (transmission == null)
                return;

            float currentSpeed =
                vehicle != null ? vehicle.SpeedKph : 0f;

            if (transmission.SelectGear(gear, currentSpeed))
                UpdateVehicle();
        }

        private void Update()
        {
            if (transmission == null)
                return;

            float engineLoad =
                accelerator * transmission.ClutchEngagement;

            float currentSpeed =
                vehicle != null ? vehicle.SpeedKph : 0f;

            transmission.SimulateEngine(
                Time.deltaTime,
                engineLoad,
                currentSpeed
            );

            UpdateVehicle();
        }

        private void UpdateVehicle()
        {
            if (vehicle == null || transmission == null)
                return;

            vehicle.SetSteeringInput(steering);
            vehicle.SetBrakeInput(brake);

            bool inGear = transmission.Gear != 0;
            bool engineRunning = transmission.IsEngineRunning;

            float clutchEngagement =
                transmission.ClutchEngagement;

            float usableThrottle =
                inGear && engineRunning
                ? accelerator * clutchEngagement
                : 0f;

            float engineBraking =
                inGear && engineRunning
                ? (1f - accelerator) * clutchEngagement
                : 0f;

            vehicle.SetThrottleInput(usableThrottle);
            vehicle.SetEngineBraking(engineBraking);
            vehicle.SetReverse(transmission.Gear == -1);
        }
    }
}
