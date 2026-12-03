using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public enum TransmissionMode { Manual, AssistedManual, Automatic }

    /// <summary>Input/state foundation. Connect to a vehicle physics controller and UI.</summary>
    public sealed class TransmissionController : MonoBehaviour
    {
        [SerializeField] private TransmissionMode mode = TransmissionMode.Manual;
        [SerializeField, Range(0f, 1f)] private float clutchInput = 1f;
        [SerializeField, Range(0f, 1f)] private float throttleInput;
        [SerializeField] private int gear; // -1 reverse, 0 neutral, 1+ forward
        [SerializeField] private float engineRpm = 900f;

        public TransmissionMode Mode => mode;
        public float ClutchInput => clutchInput;
        public float ThrottleInput => throttleInput;
        public int Gear => gear;
        public float EngineRpm => engineRpm;
        public bool IsStalled { get; private set; }

        public void SetClutch(float value) => clutchInput = Mathf.Clamp01(value);
        public void SetThrottle(float value) => throttleInput = Mathf.Clamp01(value);

        public bool SelectGear(int requestedGear)
        {
            if (requestedGear < -1 || requestedGear > 6) return false;
            if (mode == TransmissionMode.Manual && clutchInput < 0.65f) return false;
            gear = requestedGear;
            return true;
        }

        public void SimulateEngine(float deltaTime, float load)
        {
            float target = 850f + throttleInput * 6500f - Mathf.Clamp01(load) * 1200f;
            engineRpm = Mathf.MoveTowards(engineRpm, Mathf.Clamp(target, 0f, 7500f), 3500f * deltaTime);
            if (mode == TransmissionMode.Manual && gear > 0 &&
                clutchInput < 0.15f && throttleInput < 0.08f && engineRpm < 500f)
            {
                IsStalled = true;
                engineRpm = 0f;
            }
            if (clutchInput > 0.8f || gear == 0 || mode == TransmissionMode.Automatic)
                IsStalled = false;
        }
    }
}
