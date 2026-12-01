using UnityEngine;

namespace GameTrac
{
    /// <summary>Scaffold for testing the city and vehicle before importing licensed art.</summary>
    public sealed class OpenWorldBootstrap : MonoBehaviour
    {
        private void Start()
        {
            if (!FindFirstObjectByType<Light>())
            {
                GameObject sun = new GameObject("Sun");
                Light light = sun.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.2f;
                sun.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            }
            if (!FindFirstObjectByType<CityGenerator>()) new GameObject("GeneratedCity").AddComponent<CityGenerator>();
            if (!FindFirstObjectByType<VehicleController>()) CreateDemoVehicle();
        }

        private void CreateDemoVehicle()
        {
            GameObject car = new GameObject("90s Sports Car - placeholder model");
            car.transform.position = new Vector3(0f, 0.75f, -250f);
            Rigidbody rb = car.AddComponent<Rigidbody>();
            rb.mass = 1320f;
            rb.linearDamping = 0.04f;
            rb.angularDamping = 0.6f;
            BoxCollider chassis = car.AddComponent<BoxCollider>();
            chassis.center = new Vector3(0f, 0.08f, 0f);
            chassis.size = new Vector3(1.75f, 0.7f, 4.1f);

            var bodyMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(0.65f, 0.08f, 0.04f) };
            GameObject bodyVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bodyVisual.name = "Temporary body visual (replace with licensed 1990s car model)";
            bodyVisual.transform.SetParent(car.transform, false);
            bodyVisual.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            bodyVisual.transform.localScale = new Vector3(1.8f, 0.65f, 4.15f);
            bodyVisual.GetComponent<Renderer>().sharedMaterial = bodyMaterial;
            Destroy(bodyVisual.GetComponent<Collider>());

            VehicleController controller = car.AddComponent<VehicleController>();
            WheelCollider fl = CreateWheel(car.transform, "FrontLeft", new Vector3(-0.88f, -0.18f, 1.32f));
            WheelCollider fr = CreateWheel(car.transform, "FrontRight", new Vector3(0.88f, -0.18f, 1.32f));
            WheelCollider rl = CreateWheel(car.transform, "RearLeft", new Vector3(-0.88f, -0.18f, -1.32f));
            WheelCollider rr = CreateWheel(car.transform, "RearRight", new Vector3(0.88f, -0.18f, -1.32f));
            controller.ConfigureWheels(fl, fr, rl, rr);
            controller.SetResetPoint(car.transform);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<FollowCamera>().SetTarget(car.transform);
        }

        private static WheelCollider CreateWheel(Transform parent, string name, Vector3 position)
        {
            GameObject wheelObject = new GameObject(name);
            wheelObject.transform.SetParent(parent, false);
            wheelObject.transform.localPosition = position;
            WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
            wheel.radius = 0.34f;
            wheel.suspensionDistance = 0.18f;
            wheel.mass = 25f;
            return wheel;
        }
    }
}
