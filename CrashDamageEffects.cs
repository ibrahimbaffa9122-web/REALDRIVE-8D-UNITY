
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    [RequireComponent(typeof(VehicleDamage))]
    public class CrashDamageEffects : MonoBehaviour
    {
        [Header("Crash Settings")]
        [SerializeField] private float minimumImpactSpeed = 4f;
        [SerializeField] private float maximumImpactSpeed = 25f;

        [Header("Smoke Settings")]
        [SerializeField] private Vector3 engineSmokePosition =
            new Vector3(0f, 1f, 1f);

        [SerializeField] private float smokeDamageThreshold = 0.35f;

        private VehicleDamage vehicleDamage;
        private ParticleSystem smoke;
        private ParticleSystem sparks;

        private void Awake()
        {
            vehicleDamage = GetComponent<VehicleDamage>();

            CreateSmokeEffect();
            CreateSparkEffect();
        }

        private void Update()
        {
            if (vehicleDamage == null || smoke == null)
                return;

            var emission = smoke.emission;

            bool engineDamaged =
                vehicleDamage.Damage.engine >= smokeDamageThreshold;

            emission.enabled = engineDamaged;
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impactSpeed = collision.relativeVelocity.magnitude;

            if (impactSpeed < minimumImpactSpeed)
                return;

            float severity = Mathf.InverseLerp(
                minimumImpactSpeed,
                maximumImpactSpeed,
                impactSpeed);

            ContactPoint contact = collision.GetContact(0);

            Vector3 localImpact =
                transform.InverseTransformPoint(contact.point);

            vehicleDamage.ApplyImpact(localImpact, severity);

            if (sparks != null)
            {
                sparks.transform.position = contact.point;
                sparks.transform.rotation =
                    Quaternion.LookRotation(contact.normal);

                sparks.Emit(20);
            }
        }

        private void CreateSmokeEffect()
        {
            GameObject smokeObject =
                new GameObject("Engine Damage Smoke");

            smokeObject.transform.SetParent(transform);
            smokeObject.transform.localPosition =
                engineSmokePosition;

            smoke = smokeObject.AddComponent<ParticleSystem>();

            var main = smoke.main;
            main.duration = 5f;
            main.loop = true;
            main.startLifetime = 2f;
            main.startSpeed = 1.2f;
            main.startSize = 0.5f;
            main.startColor = new Color(0.35f, 0.35f, 0.35f, 0.5f);
            main.maxParticles = 100;

            var emission = smoke.emission;
            emission.rateOverTime = 12f;

            var shape = smoke.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 20f;

            smoke.Play();
        }

        private void CreateSparkEffect()
        {
            GameObject sparkObject =
                new GameObject("Crash Sparks");

            sparks = sparkObject.AddComponent<ParticleSystem>();

            var main = sparks.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 0.4f;
            main.startSpeed = 5f;
            main.startSize = 0.12f;
            main.startColor = new Color(1f, 0.65f, 0.15f);
            main.maxParticles = 100;

            var emission = sparks.emission;
            emission.enabled = false;

            var shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;

            sparks.Stop();
        }

        public void ResetEffects()
        {
            if (smoke != null)
                smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            if (sparks != null)
                sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
