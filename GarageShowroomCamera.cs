
using UnityEngine;

namespace REALDRIVE8D.UI
{
    public class GarageShowroomCamera : MonoBehaviour
    {
        [Header("Showroom Target")]
        [SerializeField] private Transform target;

        [Header("Camera Settings")]
        [SerializeField] private float distance = 5f;
        [SerializeField] private float minDistance = 3f;
        [SerializeField] private float maxDistance = 8f;
        [SerializeField] private float heightOffset = 1f;

        [Header("Rotation")]
        [SerializeField] private float swipeSensitivity = 0.2f;
        [SerializeField] private float minPitch = 5f;
        [SerializeField] private float maxPitch = 35f;
        [SerializeField] private float startingPitch = 15f;

        [Header("Smoothing")]
        [SerializeField] private float smoothSpeed = 12f;

        private float yaw;
        private float pitch;

        private void Start()
        {
            pitch = startingPitch;

            if (target != null)
            {
                Vector3 direction = transform.position - target.position;
                yaw = Mathf.Atan2(direction.x, direction.z)
                    * Mathf.Rad2Deg;
            }
        }

        private void Update()
        {
            if (target == null)
                return;

            // Android touch controls
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Moved)
                {
                    yaw += touch.deltaPosition.x * swipeSensitivity;
                }
            }
            // Mouse controls for Unity Editor
            else if (Input.GetMouseButton(0))
            {
                yaw += Input.GetAxis("Mouse X")
                    * swipeSensitivity * 10f;
            }

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

            Vector3 targetPosition =
                target.position + Vector3.up * heightOffset;

            Vector3 desiredPosition =
                targetPosition + rotation * Vector3.back * distance;

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(
                    targetPosition - transform.position
                ),
                smoothSpeed * Time.deltaTime
            );
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
