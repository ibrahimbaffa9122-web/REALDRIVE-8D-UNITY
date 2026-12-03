
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class EngineAudioController : MonoBehaviour
    {
        [Header("Vehicle Systems")]
        [SerializeField]
        private TransmissionController transmission;

        [Header("Engine Sounds")]
        [SerializeField] private AudioClip starterSound;
        [SerializeField] private AudioClip idleSound;
        [SerializeField] private AudioClip accelerationSound;
        [SerializeField] private AudioClip shutdownSound;

        [Header("Audio Settings")]
        [SerializeField, Range(0f, 1f)]
        private float volume = 0.8f;

        [SerializeField] private float idlePitch = 0.8f;
        [SerializeField] private float maximumPitch = 2f;

        private AudioSource audioSource;
        private bool wasRunning;
        private bool starterPlaying;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = 1f;
            audioSource.volume = volume;
        }

        private void Update()
        {
            if (transmission == null)
                return;

            bool running = transmission.IsEngineRunning;

            if (running && !wasRunning)
                StartEngineAudio();

            if (!running && wasRunning)
                StopEngineAudio();

            if (running)
                UpdateRunningAudio();

            wasRunning = running;
        }

        private void StartEngineAudio()
        {
            starterPlaying = true;

            if (starterSound != null)
            {
                audioSource.clip = starterSound;
                audioSource.loop = false;
                audioSource.pitch = 1f;
                audioSource.Play();
            }
            else
            {
                PlayIdleSound();
            }
        }

        private void StopEngineAudio()
        {
            starterPlaying = false;

            if (shutdownSound != null)
            {
                audioSource.Stop();
                audioSource.clip = shutdownSound;
                audioSource.loop = false;
                audioSource.pitch = 1f;
                audioSource.Play();
            }
            else
            {
                audioSource.Stop();
            }
        }

        private void UpdateRunningAudio()
        {
            if (starterPlaying)
            {
                if (audioSource.isPlaying)
                    return;

                starterPlaying = false;
                PlayIdleSound();
                return;
            }

            AudioClip targetClip =
                transmission.EngineRpm > 1800f &&
                accelerationSound != null
                ? accelerationSound
                : idleSound;

            if (targetClip != null && audioSource.clip != targetClip)
            {
                audioSource.Stop();
                audioSource.clip = targetClip;
                audioSource.loop = true;
                audioSource.Play();
            }

            float rpmRatio =
                Mathf.Clamp01(transmission.EngineRpm / 7500f);

            audioSource.pitch = Mathf.Lerp(
                idlePitch,
                maximumPitch,
                rpmRatio
            );

            audioSource.volume = volume;
        }

        private void PlayIdleSound()
        {
            if (idleSound == null)
                return;

            audioSource.clip = idleSound;
            audioSource.loop = true;
            audioSource.pitch = idlePitch;
            audioSource.volume = volume;
            audioSource.Play();
        }
    }
}
