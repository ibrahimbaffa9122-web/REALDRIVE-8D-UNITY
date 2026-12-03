
using UnityEngine;

namespace REALDRIVE8D.UI
{
    public class GarageShowroomEnvironment : MonoBehaviour
    {
        [Header("Showroom Dimensions")]
        [SerializeField] private float floorSize = 24f;
        [SerializeField] private float platformRadius = 4f;

        [Header("Display Platform")]
        [SerializeField] private float rotationSpeed = 8f;

        private Transform displayPlatform;

        private Material CreateMaterial(Color color, float metallic,
            float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Standard");

            Material material = new Material(shader);
            material.color = color;

            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", metallic);

            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", smoothness);

            return material;
        }

        private GameObject CreateCube(string objectName,
            Vector3 position, Vector3 scale, Material material)
        {
            GameObject obj = GameObject.CreatePrimitive(
                PrimitiveType.Cube);

            obj.name = objectName;
            obj.transform.SetParent(transform);
            obj.transform.position = position;
            obj.transform.localScale = scale;

            obj.GetComponent<Renderer>().material = material;

            return obj;
        }

        private void Start()
        {
            BuildShowroom();
        }

        private void Update()
        {
            if (displayPlatform != null)
            {
                displayPlatform.Rotate(
                    Vector3.up,
                    rotationSpeed * Time.deltaTime,
                    Space.World);
            }
        }

        private void BuildShowroom()
        {
            Material floorMaterial = CreateMaterial(
                new Color(0.12f, 0.13f, 0.16f),
                0.65f, 0.9f);

            Material wallMaterial = CreateMaterial(
                new Color(0.045f, 0.05f, 0.065f),
                0.25f, 0.6f);

            Material platformMaterial = CreateMaterial(
                new Color(0.18f, 0.19f, 0.22f),
                0.8f, 0.85f);

            Material goldMaterial = CreateMaterial(
                new Color(0.85f, 0.55f, 0.18f),
                0.75f, 0.9f);

            // Polished showroom floor
            CreateCube("Showroom Floor",
                new Vector3(0, -0.25f, 0),
                new Vector3(floorSize, 0.5f, floorSize),
                floorMaterial);

            // Rear and side walls
            CreateCube("Rear Wall",
                new Vector3(0, 5f, 12f),
                new Vector3(floorSize, 10f, 0.5f),
                wallMaterial);

            CreateCube("Left Wall",
                new Vector3(-12f, 5f, 0),
                new Vector3(0.5f, 10f, floorSize),
                wallMaterial);

            CreateCube("Right Wall",
                new Vector3(12f, 5f, 0),
                new Vector3(0.5f, 10f, floorSize),
                wallMaterial);

            // Rotating vehicle display platform
            GameObject platform = GameObject.CreatePrimitive(
                PrimitiveType.Cylinder);

            platform.name = "Rotating Vehicle Display";
            platform.transform.SetParent(transform);
            platform.transform.position = new Vector3(0, 0.1f, 0);
            platform.transform.localScale = new Vector3(
                platformRadius * 2f, 0.1f,
                platformRadius * 2f);

            platform.GetComponent<Renderer>().material =
                platformMaterial;

            displayPlatform = platform.transform;

            // Gold accent ring
            GameObject ring = GameObject.CreatePrimitive(
                PrimitiveType.Cylinder);

            ring.name = "Gold Display Accent";
            ring.transform.SetParent(displayPlatform);
            ring.transform.localPosition = new Vector3(0, 0.6f, 0);
            ring.transform.localScale = new Vector3(
                platformRadius * 2.04f, 0.025f,
                platformRadius * 2.04f);

            ring.GetComponent<Renderer>().material = goldMaterial;

            // Ceiling
            CreateCube("Showroom Ceiling",
                new Vector3(0, 10f, 0),
                new Vector3(floorSize, 0.5f, floorSize),
                wallMaterial);

            // Cinematic overhead lighting
            CreateSpotlight("Main Vehicle Spotlight",
                new Vector3(0, 8f, -2f),
                new Vector3(90f, 0f, 0f),
                1800f, 55f);

            CreateSpotlight("Left Accent Spotlight",
                new Vector3(-6f, 7f, 0f),
                new Vector3(55f, 0f, -25f),
                1200f, 50f);

            CreateSpotlight("Right Accent Spotlight",
                new Vector3(6f, 7f, 0f),
                new Vector3(55f, 0f, 25f),
                1200f, 50f);

            CreateSpotlight("Rear Vehicle Spotlight",
                new Vector3(0f, 7f, 6f),
                new Vector3(55f, 180f, 0f),
                1000f, 45f);
        }

        private void CreateSpotlight(string lightName,
            Vector3 position, Vector3 rotation,
            float intensity, float angle)
        {
            GameObject lightObject = new GameObject(lightName);
            lightObject.transform.SetParent(transform);
            lightObject.transform.position = position;
            lightObject.transform.eulerAngles = rotation;

            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.intensity = intensity;
            light.spotAngle = angle;
            light.range = 18f;
            light.shadows = LightShadows.Soft;
        }
    }
}
