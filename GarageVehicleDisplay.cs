
using System;
using System.Collections.Generic;
using UnityEngine;
using REALDRIVE8D.Garage;
using REALDRIVE8D.Vehicles;

namespace REALDRIVE8D.UI
{
    public class GarageVehicleDisplay : MonoBehaviour
    {
        [Serializable]
        public class VehiclePrefabEntry
        {
            public string vehicleId;
            public GameObject vehiclePrefab;
        }

        [Header("Vehicle Models")]
        [SerializeField]
        private List<VehiclePrefabEntry> vehiclePrefabs =
            new List<VehiclePrefabEntry>();

        [Header("Showroom Settings")]
        [SerializeField] private float vehicleHeight = 1.2f;
        [SerializeField] private Vector3 vehicleRotation =
            new Vector3(0f, 180f, 0f);
        [SerializeField] private float vehicleScale = 1f;

        [Header("Camera")]
        [SerializeField]
        private GarageShowroomCamera showroomCamera;

        private Transform displayPlatform;
        private GameObject currentVehicle;
        private string lastDisplayedId = "";

        public VehicleDamage ActiveVehicleDamage { get; private set; }

        private void OnEnable()
        {
            GarageService.GarageChanged += RefreshDisplay;
        }

        private void OnDisable()
        {
            GarageService.GarageChanged -= RefreshDisplay;
        }

        private void Start()
        {
            RefreshDisplay();
        }

        private void Update()
        {
            if (displayPlatform == null)
            {
                GameObject platform =
                    GameObject.Find("Rotating Vehicle Display");

                if (platform != null)
                {
                    displayPlatform = platform.transform;
                    RefreshDisplay();
                }
            }
        }

        public void RefreshDisplay()
        {
            if (displayPlatform == null)
                return;

            string selectedId = GarageService.SelectedVehicleId;

            if (string.IsNullOrEmpty(selectedId) ||
                selectedId == lastDisplayedId)
                return;

            VehiclePrefabEntry entry = vehiclePrefabs.Find(
                item => item != null &&
                string.Equals(item.vehicleId, selectedId,
                    StringComparison.OrdinalIgnoreCase));

            if (entry == null || entry.vehiclePrefab == null)
            {
                Debug.LogWarning(
                    "No showroom prefab assigned for: " + selectedId);
                lastDisplayedId = selectedId;
                return;
            }

            if (currentVehicle != null)
                Destroy(currentVehicle);

            ActiveVehicleDamage = null;

            currentVehicle = Instantiate(
                entry.vehiclePrefab, displayPlatform);

            currentVehicle.name = selectedId + "_Showroom";

            currentVehicle.transform.localPosition =
                Vector3.up * vehicleHeight;

            currentVehicle.transform.localRotation =
                Quaternion.Euler(vehicleRotation);

            currentVehicle.transform.localScale =
                Vector3.one * vehicleScale;

            ActiveVehicleDamage =
                currentVehicle.GetComponent<VehicleDamage>();

            if (ActiveVehicleDamage == null)
                ActiveVehicleDamage =
                    currentVehicle.AddComponent<VehicleDamage>();

            if (showroomCamera != null)
                showroomCamera.SetTarget(currentVehicle.transform);

            lastDisplayedId = selectedId;
        }
    }
}
