
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public sealed class MobileDrivingControls : MonoBehaviour
    {
        [Header("Vehicle Systems")]
        [SerializeField] private VehiclePhysicsController vehicle;
        [SerializeField] private TransmissionController transmission;

        [Header("Mobile Inputs")]
        [SerializeField, Range(-1f, 1f)] private float steering;
        [SerializeField, Range(0f, 1f)] private float accelerator;
        [SerializeField, Range(0f, 1f)] private float brake;
        [SerializeField, Range(0f, 1f)] private float clutch = 1f;

        private bool handbrake;

        public void SetSteering(float value)
        {
            steering = Mathf.Clamp(value, -1f, 1f);
            UpdateVehicle();
        }

        public void SetAccelerator(float value)
        {
            accelerator = Mathf.Clamp01(value);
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
            transmission.SetClutch(clutch);
            UpdateVehicle();
        }

        public void SetHandbrake(bool active)
        {
            handbrake = active;
            vehicle.SetHandbrake(active);
        }

        public void SelectGear(int gear)
        {
            if (transmission.SelectGear(gear))
                UpdateVehicle();
        }

private void Update()
{
    if (transmission == null) return;

    float engineLoad = accelerator * (1f - clutch);

    transmission.SimulateEngine(
        Time.deltaTime,
        engineLoad
    );
}

        private void UpdateVehicle()
        {
            if (vehicle == null || transmission == null)
                return;

            vehicle.SetSteeringInput(steering);
            vehicle.SetBrakeInput(brake);

            bool inGear = transmission.Gear != 0;
bool clutchReleased = clutch < 0.95f;
bool engineRunning = !transmission.IsStalled;

float usableThrottle =
    inGear && clutchReleased && engineRunning
    ? accelerator * (1f - clutch)
    : 0f;
            vehicle.SetThrottleInput(usableThrottle);
            vehicle.SetReverse(transmission.Gear == -1);
        }
    }
}
