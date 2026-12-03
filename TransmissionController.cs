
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

        [Header("Gear Safety")]
        [SerializeField] private float reverseShiftSpeedLimit = 2f;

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

        public bool SelectGear(int requestedGear, float speedKph)
        {
            if (requestedGear < -1 || requestedGear > 6)
                return false;

            // Clutch must be fully pressed for every gear change.
            if (clutchInput < 0.8f)
                return false;

            // Reverse is only allowed when almost stopped.
            if (requestedGear == -1 &&
                Mathf.Abs(speedKph) > reverseShiftSpeedLimit)
                return false;

            gear = requestedGear;
            return true;
        }

        private float GetGearRpmFactor()
        {
            switch (gear)
            {
                case -1: return 85f;
                case 1: return 90f;
                case 2: return 60f;
                case 3: return 43f;
                case 4: return 33f;
                case 5: return 27f;
                case 6: return 23f;
                default: return 0f;
            }
        }

        public void SimulateEngine(
            float deltaTime,
            float load,
            float speedKph)
        {
            if (!engineRunning)
            {
                engineRpm = 0f;
                return;
            }

            float freeEngineRpm =
                idleRpm +
                throttleInput * 6500f -
                Mathf.Clamp01(load) * 1200f;

            freeEngineRpm = Mathf.Clamp(
                freeEngineRpm, 0f, 7500f);

            float wheelDrivenRpm = 0f;

            if (gear != 0)
            {
                wheelDrivenRpm =
                    Mathf.Abs(speedKph) *
                    GetGearRpmFactor();

                wheelDrivenRpm = Mathf.Clamp(
                    wheelDrivenRpm, 0f, 7500f);
            }

            float targetRpm = gear == 0
                ? freeEngineRpm
                : Mathf.Lerp(
                    freeEngineRpm,
                    wheelDrivenRpm,
                    ClutchEngagement);

            engineRpm = Mathf.MoveTowards(
                engineRpm,
                targetRpm,
                3500f * deltaTime
            );

            if (gear != 0 &&
                Mathf.Abs(speedKph) < 2.5f &&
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
