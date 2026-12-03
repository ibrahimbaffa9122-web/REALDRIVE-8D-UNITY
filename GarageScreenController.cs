
using UnityEngine;
using REALDRIVE8D.Vehicles;
using REALDRIVE8D.Garage;
using REALDRIVE8D.Economy;

namespace REALDRIVE8D.UI
{
    public sealed class GarageScreenController : MonoBehaviour
    {
        [SerializeField] private VehicleCatalogue catalogue;

        private VehicleClass selectedClass = VehicleClass.Sedan;
        private Vector2 scroll;
        private string message = "Choose a vehicle.";
        private float messageUntil;

        private GUIStyle titleStyle;
        private GUIStyle normalStyle;
        private GUIStyle buttonStyle;

        private void OnGUI()
        {
            BuildStyles();

            GUILayout.BeginArea(new Rect(
                18, 18, Screen.width - 36, Screen.height - 36));

            GUILayout.BeginHorizontal();
            GUILayout.Label("REALDRIVE 8D  /  GARAGE", titleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label(
                "PRIME COINS: " + PrimeCoinsWallet.Balance + " PC",
                normalStyle);
            GUILayout.EndHorizontal();

            GUILayout.Space(15);

            if (catalogue == null || catalogue.vehicles == null)
            {
                GUILayout.Label("Vehicle Catalogue not assigned.", normalStyle);
                GUILayout.EndArea();
                return;
            }

            GUILayout.BeginHorizontal();
            DrawTab("SEDAN", VehicleClass.Sedan);
            DrawTab("MUSCLE", VehicleClass.Muscle);
            DrawTab("SUPERCAR", VehicleClass.Supercar);
            DrawTab("BUS", VehicleClass.Bus);
            DrawTab("TRUCK", VehicleClass.Truck);
            GUILayout.EndHorizontal();

            GUILayout.Space(12);

            scroll = GUILayout.BeginScrollView(scroll);

            foreach (VehicleData vehicle in catalogue.vehicles)
            {
                if (vehicle == null ||
                    vehicle.vehicleClass != selectedClass)
                    continue;

                DrawVehicle(vehicle);
            }

            GUILayout.EndScrollView();

            if (Time.unscaledTime < messageUntil)
                GUILayout.Label(message, normalStyle);

            GUILayout.EndArea();
        }

        private void BuildStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 25;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.normal.textColor = Color.white;

            normalStyle = new GUIStyle(GUI.skin.label);
            normalStyle.fontSize = 16;
            normalStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 16;
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.fixedHeight = 55;
        }

        private void DrawTab(string label, VehicleClass type)
        {
            if (GUILayout.Button(label, buttonStyle,
                GUILayout.ExpandWidth(true)))
            {
                selectedClass = type;
                scroll = Vector2.zero;
            }
        }

        private void DrawVehicle(VehicleData vehicle)
        {
            bool owned = GarageService.Owns(vehicle.id);
            bool selected = GarageService.SelectedVehicleId == vehicle.id;

            GUILayout.BeginHorizontal("box");

            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));

            GUILayout.Label(vehicle.displayName, titleStyle);
            GUILayout.Label(
                vehicle.maxSpeedKph + " km/h  |  Handling: " +
                vehicle.handling.ToString("0.0"), normalStyle);

            GUILayout.Label(
                owned ? "OWNED" : vehicle.pricePC.ToString("N0") + " PC",
                normalStyle);

            GUILayout.EndVertical();

            if (selected)
            {
                GUILayout.Button("SELECTED", buttonStyle,
                    GUILayout.Width(130));
            }
            else if (GUILayout.Button(owned ? "SELECT" : "BUY",
                buttonStyle, GUILayout.Width(130)))
            {
                if (owned)
                {
                    if (GarageService.TrySelect(vehicle.id))
                        ShowMessage(vehicle.displayName + " selected.");
                }
                else if (GarageService.TryPurchase(
                    vehicle.id, vehicle.pricePC))
                {
                    ShowMessage("Purchase successful!");
                }
                else
                {
                    ShowMessage("Not enough Prime Coins!");
                }
            }

            GUILayout.EndHorizontal();
            GUILayout.Space(8);
        }

        private void ShowMessage(string text)
        {
            message = text;
            messageUntil = Time.unscaledTime + 3f;
        }
    }
}
