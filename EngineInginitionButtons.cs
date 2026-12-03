
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public sealed class EngineIgnitionButtons : MonoBehaviour
    {
        [Header("Engine Control")]
        [SerializeField]
        private MobileDrivingControls drivingControls;

        public void ToggleEngine()
        {
            if (drivingControls == null)
                return;

            if (drivingControls.IsEngineRunning())
            {
                drivingControls.StopEngine();
                drivingControls.SetIgnition(false);
                return;
            }

            if (drivingControls.IsEngineStalled())
            {
                drivingControls.SetIgnition(true);
                drivingControls.StartEngine();
                return;
            }

            // If ignition is already on after a failed start,
            // the next press switches it off.
            if (drivingControls.IsIgnitionOn())
            {
                drivingControls.SetIgnition(false);
                return;
            }

            drivingControls.SetIgnition(true);
            drivingControls.StartEngine();
        }
    }
}
