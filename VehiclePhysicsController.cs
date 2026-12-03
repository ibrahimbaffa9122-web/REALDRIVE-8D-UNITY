
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehiclePhysicsController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider[] steeringWheels;
        [SerializeField] private WheelCollider[] driveWheels;
        [SerializeField] private WheelCollider[] allWheels;

        [Header("Wheel Visuals")]
        [SerializeField] private Transform[] wheelMeshes;

        [Header("Driving Settings")]
        [SerializeField] private float motorTorque = 2200f;
        [SerializeField] private float brakeTorque = 3500f;
        [SerializeField] private float engineBrakingTorque = 450f;
        [SerializeField] private float maxSteerAngle = 30f;
        [SerializeField] private float maxSpeedKph = 180f;
        [SerializeField] private float handbrakeTorque = 6000f;

        [Header("Vehicle Balance")]
        [SerializeField] private Vector3 centerOfMass =
            new Vector3(0f, -0.45f, 0f);

        private Rigidbody rb;

        private float steeringInput;
        private float throttleInput;
        private float brakeInput;
        private float engineBrakingInput;

        private bool handbrake;
        private bool reverse;

        public float SpeedKph =>
            rb == null ? 0f : rb.linearVelocity.magnitude * 3.6f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.centerOfMass = centerOfMass;
        }

        private void FixedUpdate()
        {
            ApplySteering();
            ApplyMotor();
            ApplyBrakes();
        }

        private void ApplySteering()
        {
            float speedFactor = Mathf.Clamp01(
                1f - SpeedKph / (maxSpeedKph * 1.2f)
            );

            float angle = steeringInput *
                          maxSteerAngle *
                          Mathf.Lerp(0.4f, 1f, speedFactor);

            if (steeringWheels == null) return;

            foreach (WheelCollider wheel in steeringWheels)
            {
                if (wheel != null)
                    wheel.steerAngle = angle;
            }
        }

        private void ApplyMotor()
        {
            float torque = SpeedKph >= maxSpeedKph
                ? 0f
                : throttleInput * motorTorque;

            if (reverse)
                torque = -torque;

            if (driveWheels == null) return;

            foreach (WheelCollider wheel in driveWheels)
            {
                if (wheel != null)
                    wheel.motorTorque = torque;
            }
        }

        private void ApplyBrakes()
        {
            if (allWheels == null) return;

            foreach (WheelCollider wheel in allWheels)
            {
                if (wheel == null) continue;

                wheel.brakeTorque = brakeInput * brakeTorque;

                if (handbrake &&
                    wheel.transform.localPosition.z < 0f)
                {
                    wheel.brakeTorque = handbrakeTorque;
                }
            }

            if (driveWheels == null) return;

            foreach (WheelCollider wheel in driveWheels)
            {
                if (wheel == null) continue;

                wheel.brakeTorque +=
                    engineBrakingInput * engineBrakingTorque;
            }
        }

        public void SetSteeringInput(float value)
        {
            steeringInput = Mathf.Clamp(value, -1f, 1f);
        }

        public void SetThrottleInput(float value)
        {
            throttleInput = Mathf.Clamp01(value);
        }

        public void SetBrakeInput(float value)
        {
            brakeInput = Mathf.Clamp01(value);
        }

        public void SetEngineBraking(float value)
        {
            engineBrakingInput = Mathf.Clamp01(value);
        }

        public void SetHandbrake(bool active)
        {
            handbrake = active;
        }

        public void SetReverse(bool active)
        {
            reverse = active;
        }

        private void LateUpdate()
        {
            if (allWheels == null || wheelMeshes == null)
                return;

            int count = Mathf.Min(
                allWheels.Length,
                wheelMeshes.Length
            );

            for (int i = 0; i < count; i++)
            {
                if (allWheels[i] == null || wheelMeshes[i] == null)
                    continue;

                allWheels[i].GetWorldPose(
                    out Vector3 position,
                    out Quaternion rotation
                );

                wheelMeshes[i].SetPositionAndRotation(
                    position,
                    rotation
                );
            }
        }
    }
}
