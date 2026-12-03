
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
                drivingControls.SetIgnition(false);
                return;
            }

            drivingControls.SetIgnition(true);
            drivingControls.StartEngine();
        }
    }
}
