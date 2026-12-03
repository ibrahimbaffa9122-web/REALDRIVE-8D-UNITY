
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public sealed class TransmissionController : MonoBehaviour
    {
        [Header("Manual Transmission")]
        [SerializeField, Range(0f, 1f)]
        private float clutchInput = 1f;

        [SerializeField, Range(0f, 1f)]
        private float throttleInput;

        [SerializeField, Range(-1, 6)]
        private int gear;

        [Header("Clutch Bite Point")]
        [SerializeField, Range(0.1f, 0.9f)]
        private float bitePoint = 0.55f;

        [Header("Engine")]
        [SerializeField] private float engineRpm;
        [SerializeField] private float idleRpm = 850f;
        [SerializeField] private float stallRpm = 650f;

        private bool ignitionOn;
        private bool engineRunning;

        public float ClutchInput => clutchInput;
        public float ThrottleInput => throttleInput;
        public int Gear => gear;
        public float EngineRpm => engineRpm;

        public bool IgnitionOn => ignitionOn;
        public bool IsEngineRunning => engineRunning;
        public bool IsStalled { get; private set; }

        public float ClutchEngagement
        {
            get
            {
                float engagement = Mathf.InverseLerp(
                    1f, bitePoint, clutchInput);

                return engagement * engagement *
                       (3f - 2f * engagement);
            }
        }

        public void SetClutch(float value)
        {
            clutchInput = Mathf.Clamp01(value);
        }

        public void SetThrottle(float value)
        {
            throttleInput = Mathf.Clamp01(value);
        }

        public void SetIgnition(bool on)
        {
            ignitionOn = on;

            if (!ignitionOn)
                StopEngine();
        }

        public bool StartEngine()
        {
            if (!ignitionOn ||
                gear != 0 ||
                clutchInput < 0.8f)
                return false;

            engineRunning = true;
            IsStalled = false;
            engineRpm = 900f;

            return true;
        }

        public void StopEngine()
        {
            engineRunning = false;
            IsStalled = false;
            engineRpm = 0f;
        }

        public bool SelectGear(int requestedGear)
        {
            if (requestedGear < -1 || requestedGear > 6)
                return false;

            // Require clutch fully pressed.
            if (clutchInput < 0.8f)
                return false;

            gear = requestedGear;
            return true;
        }

        public void SimulateEngine(float deltaTime, float load)
        {
            if (!engineRunning)
            {
                engineRpm = 0f;
                return;
            }

            float clutchLoad =
                gear != 0 ? ClutchEngagement * 900f : 0f;

            float targetRpm =
                idleRpm +
                throttleInput * 6500f -
                clutchLoad -
                Mathf.Clamp01(load) * 1200f;

            targetRpm = Mathf.Clamp(targetRpm, 0f, 7500f);

            engineRpm = Mathf.MoveTowards(
                engineRpm,
                targetRpm,
                3500f * deltaTime
            );

            if (gear != 0 &&
                ClutchEngagement > 0.9f &&
                throttleInput < 0.08f &&
                engineRpm < stallRpm)
            {
                engineRunning = false;
                IsStalled = true;
                engineRpm = 0f;
            }
        }
    }
}
