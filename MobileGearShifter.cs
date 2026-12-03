
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    public sealed class MobileGearShifter : MonoBehaviour
    {
        [SerializeField] private MobileDrivingControls controls;

        public void SelectReverse()
        {
            Select(-1);
        }

        public void SelectNeutral()
        {
            Select(0);
        }

        public void SelectGear1() { Select(1); }
        public void SelectGear2() { Select(2); }
        public void SelectGear3() { Select(3); }
        public void SelectGear4() { Select(4); }
        public void SelectGear5() { Select(5); }
        public void SelectGear6() { Select(6); }

        private void Select(int gear)
        {
            if (controls == null) return;

            controls.SelectGear(gear);
        }
    }
}
