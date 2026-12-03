
using UnityEngine;
using UnityEngine.EventSystems;

namespace REALDRIVE8D.Vehicles
{
    public sealed class MobileTouchControl : MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler,
        IDragHandler
    {
        public enum ControlType
        {
            Accelerator,
            Brake,
            Clutch,
            Handbrake,
            SteeringWheel,
            EngineButton
        }

        [Header("Control Setup")]
        [SerializeField] private MobileDrivingControls controls;
        [SerializeField] private EngineIgnitionButtons engineIgnition;
        [SerializeField] private ControlType controlType;

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (controlType == ControlType.EngineButton)
            {
                if (engineIgnition != null)
                    engineIgnition.ToggleEngine();

                return;
            }

            if (controls == null) return;

            switch (controlType)
            {
                case ControlType.Accelerator:
                    controls.SetAccelerator(1f);
                    break;

                case ControlType.Brake:
                    controls.SetBrake(1f);
                    break;

                case ControlType.Clutch:
                    controls.SetClutch(1f);
                    break;

                case ControlType.Handbrake:
                    controls.SetHandbrake(true);
                    break;

                case ControlType.SteeringWheel:
                    UpdateSteering(eventData);
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (controls == null) return;

            switch (controlType)
            {
                case ControlType.Accelerator:
                    controls.SetAccelerator(0f);
                    break;

                case ControlType.Brake:
                    controls.SetBrake(0f);
                    break;

                case ControlType.Clutch:
                    controls.SetClutch(0f);
                    break;

                case ControlType.Handbrake:
                    controls.SetHandbrake(false);
                    break;

                case ControlType.SteeringWheel:
                    controls.SetSteering(0f);
                    break;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (controlType == ControlType.SteeringWheel)
                UpdateSteering(eventData);
        }

        private void UpdateSteering(PointerEventData eventData)
        {
            if (rectTransform == null || controls == null)
                return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
            );

            float normalized = Mathf.Clamp(
                localPoint.x / (rectTransform.rect.width * 0.5f),
                -1f,
                1f
            );

            controls.SetSteering(normalized);
        }
    }
}
