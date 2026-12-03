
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
            }
            else
            {
                drivingControls.SetIgnition(true);
                drivingControls.StartEngine();
            }
        }
    }
}
