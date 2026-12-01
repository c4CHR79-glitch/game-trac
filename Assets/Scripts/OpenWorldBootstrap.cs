using UnityEngine;

namespace GameTrac
{
    public sealed class OpenWorldBootstrap : MonoBehaviour
    {
        [SerializeField] private Material groundMaterial;
        [SerializeField] private int roadLength = 1000;

        private void Start()
        {
            // Sol de prototype afin de pouvoir tester le contrôleur sans asset externe.
            if (!FindFirstObjectByType<Light>())
            {
                GameObject sun = new GameObject("Sun");
                Light light = sun.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.2f;
                sun.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            }
            if (!FindFirstObjectByType<VehicleController>()) CreateDemoVehicle();
        }

        private void CreateDemoVehicle()
        {
            GameObject car = new GameObject("DemoVehicle");
            car.transform.position = new Vector3(0f, 1f, 0f);
            Rigidbody rb = car.AddComponent<Rigidbody>();
            rb.mass = 1450f;
            VehicleController controller = car.AddComponent<VehicleController>();
            CreateWheel(car.transform, "FrontLeft", new Vector3(-0.9f, 0f, 1.35f), controller);
            CreateWheel(car.transform, "FrontRight", new Vector3(0.9f, 0f, 1.35f), controller);
            CreateWheel(car.transform, "RearLeft", new Vector3(-0.9f, 0f, -1.35f), controller);
            CreateWheel(car.transform, "RearRight", new Vector3(0.9f, 0f, -1.35f), controller);
            GameObject cameraObject = new GameObject("FollowCamera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<GameTrac.FollowCamera>();
            cameraObject.GetComponent<GameTrac.FollowCamera>().enabled = true;
            camera.tag = "MainCamera";
            Debug.Log($"GameTrac prototype prêt. Route de démonstration : {roadLength} m.");
        }

        private static void CreateWheel(Transform parent, string name, Vector3 position, VehicleController controller)
        {
            GameObject wheel = new GameObject(name);
            wheel.transform.SetParent(parent);
            wheel.transform.localPosition = position;
            wheel.AddComponent<WheelCollider>();
        }
    }
}
