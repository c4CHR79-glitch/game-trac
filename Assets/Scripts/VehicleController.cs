using UnityEngine;

namespace GameTrac
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Roues")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Réglages")]
        [SerializeField] private float motorTorque = 1800f;
        [SerializeField] private float brakeTorque = 3500f;
        [SerializeField] private float handbrakeTorque = 6000f;
        [SerializeField] private float maxSteerAngle = 32f;
        [SerializeField] private float topSpeedKmh = 240f;
        [SerializeField] private Transform resetPoint;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool handbrake;

        public float SpeedKmh => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;
        public int Gear => SpeedKmh < 1f ? 0 : Mathf.Clamp(Mathf.FloorToInt(SpeedKmh / 45f) + 1, 1, 6);

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.45f, 0f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            throttle = Input.GetAxis("Vertical");
            steering = Input.GetAxis("Horizontal");
            handbrake = Input.GetKey(KeyCode.Space);
            if (Input.GetKeyDown(KeyCode.R)) ResetVehicle();
        }

        private void FixedUpdate()
        {
            float speedFactor = Mathf.Clamp01(1f - SpeedKmh / topSpeedKmh);
            float torque = throttle > 0f ? throttle * motorTorque * speedFactor : throttle * motorTorque * 0.45f;
            float brake = throttle < -0.05f && SpeedKmh > 3f ? brakeTorque : 0f;

            SetSteer(frontLeft, steering * maxSteerAngle);
            SetSteer(frontRight, steering * maxSteerAngle);
            SetMotor(rearLeft, torque);
            SetMotor(rearRight, torque);
            SetBrake(frontLeft, brake);
            SetBrake(frontRight, brake);
            SetBrake(rearLeft, handbrake ? handbrakeTorque : brake);
            SetBrake(rearRight, handbrake ? handbrakeTorque : brake);
        }

        private static void SetSteer(WheelCollider wheel, float angle) { if (wheel) wheel.steerAngle = angle; }
        private static void SetMotor(WheelCollider wheel, float torque) { if (wheel) wheel.motorTorque = torque; }
        private static void SetBrake(WheelCollider wheel, float torque) { if (wheel) wheel.brakeTorque = torque; }

        public void ResetVehicle()
        {
            Transform target = resetPoint != null ? resetPoint : transform;
            body.position = target.position + Vector3.up * 1.5f;
            body.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
