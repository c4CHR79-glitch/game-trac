using UnityEngine;
using UnityEngine.InputSystem;

namespace GameTrac
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Roues (WheelCollider)")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Réglages de conduite")]
        [SerializeField] private float motorTorque = 1900f;
        [SerializeField] private float brakeTorque = 4000f;
        [SerializeField] private float handbrakeTorque = 6500f;
        [SerializeField] private float maxSteerAngle = 31f;
        [SerializeField] private float topSpeedKmh = 230f;
        [SerializeField] private Transform resetPoint;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool handbrake;

        public float SpeedKmh => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;
        public int Gear => SpeedKmh < 1f ? 0 : Mathf.Clamp(Mathf.FloorToInt(SpeedKmh / 42f) + 1, 1, 6);

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.45f, 0f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        public void ConfigureWheels(WheelCollider leftFront, WheelCollider rightFront, WheelCollider leftRear, WheelCollider rightRear)
        {
            frontLeft = leftFront;
            frontRight = rightFront;
            rearLeft = leftRear;
            rearRight = rightRear;
        }

        public void SetResetPoint(Transform point) => resetPoint = point;

        private void Update()
        {
            ReadInput(out throttle, out steering, out handbrake);
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) ResetVehicle();
            if (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame) ResetVehicle();
        }

        private static void ReadInput(out float acceleration, out float turn, out bool brakeHandbrake)
        {
            acceleration = 0f;
            turn = 0f;
            brakeHandbrake = false;

            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                acceleration = pad.rightTrigger.ReadValue() - pad.leftTrigger.ReadValue();
                turn = pad.leftStick.x.ReadValue();
                brakeHandbrake = pad.rightShoulder.isPressed;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) acceleration = Mathf.Max(acceleration, 1f);
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) acceleration = Mathf.Min(acceleration, -1f);
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) turn = Mathf.Min(turn, -1f);
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) turn = Mathf.Max(turn, 1f);
                brakeHandbrake |= keyboard.spaceKey.isPressed;
            }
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
            if (body == null) return;
            Transform target = resetPoint != null ? resetPoint : transform;
            body.position = target.position + Vector3.up * 1.5f;
            body.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
