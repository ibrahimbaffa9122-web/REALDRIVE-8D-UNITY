
using UnityEngine;
using REALDRIVE8D.Vehicles;
using REALDRIVE8D.Garage;
using REALDRIVE8D.Economy;

namespace REALDRIVE8D.UI
{
    public class GarageRepairPanel : MonoBehaviour
    {
        [Header("Automatic Vehicle Connection")]
        [SerializeField]
        private GarageVehicleDisplay showroomDisplay;

        [Header("Optional Manual Connection")]
        [SerializeField]
        private VehicleDamage activeVehicleDamage;

        private string message = "";
        private float messageUntil;

        private VehicleDamage GetActiveDamage()
        {
            if (showroomDisplay != null &&
                showroomDisplay.ActiveVehicleDamage != null)
                return showroomDisplay.ActiveVehicleDamage;

            return activeVehicleDamage;
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(
                new Rect(20, Screen.height - 175,
                    Screen.width - 40, 155),
                "GARAGE REPAIR",
                GUI.skin.window);

            VehicleDamage damage = GetActiveDamage();

            if (damage == null)
            {
                GUILayout.Label("No vehicle damage component connected.");
            }
            else if (!damage.Damage.IsDamaged)
            {
                GUILayout.Label("Vehicle condition: EXCELLENT");
            }
            else
            {
                GUILayout.Label("Vehicle condition: DAMAGED");
                GUILayout.Label("Full repair cost: 500 PC");

                if (GUILayout.Button(
                    "REPAIR VEHICLE - 500 PC",
                    GUILayout.Height(45)))
                {
                    if (GarageService.TryPayRepair())
                    {
                        damage.RepairAll();
                        ShowMessage("Vehicle fully repaired!");
                    }
                    else
                    {
                        ShowMessage("Not enough Prime Coins!");
                    }
                }
            }

            if (Time.unscaledTime < messageUntil)
                GUILayout.Label(message);

            GUILayout.EndArea();
        }

        private void ShowMessage(string text)
        {
            message = text;
            messageUntil = Time.unscaledTime + 3f;
        }
    }
}
