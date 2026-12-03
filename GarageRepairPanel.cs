using UnityEngine;
using REALDRIVE8D.Vehicles;
using REALDRIVE8D.Garage;

namespace REALDRIVE8D.UI
{
    public class GarageRepairPanel : MonoBehaviour
    {
        [SerializeField] private VehicleDamage activeVehicleDamage;

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(
                20, Screen.height - 160,
                Screen.width - 40, 140), "GARAGE REPAIR", GUI.skin.window);

            if (activeVehicleDamage == null)
            {
                GUILayout.Label("Assign VehicleDamage in Inspector.");
            }
            else if (!activeVehicleDamage.Damage.IsDamaged)
            {
                GUILayout.Label("Vehicle condition: EXCELLENT");
            }
            else
            {
                GUILayout.Label("Vehicle is damaged.");
                GUILayout.Label("Full repair cost: 500 PC");

                if (GUILayout.Button("REPAIR VEHICLE - 500 PC",
                    GUILayout.Height(45)))
                {
                    if (GarageService.TryPayRepair())
                    {
                        activeVehicleDamage.RepairAll();
                    }
                    else
                    {
                        Debug.Log("Not enough Prime Coins!");
                    }
                }
            }

            GUILayout.EndArea();
        }
    }
}
