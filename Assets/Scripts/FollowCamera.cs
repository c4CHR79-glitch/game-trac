using UnityEngine;

namespace GameTrac
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -7.5f);
        [SerializeField] private float positionSmooth = 8f;
        [SerializeField] private float rotationSmooth = 10f;
        [SerializeField] private float lookHeight = 1.1f;
        [SerializeField] private float zoomSpeed = 1.5f;
        [SerializeField] private float minDistance = 4f;
        [SerializeField] private float maxDistance = 12f;
        private float distance;

        private void Start() => distance = -offset.z;
        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (!target) return;
            if (UnityEngine.InputSystem.Mouse.current != null)
                distance = Mathf.Clamp(distance - UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y * 0.01f * zoomSpeed, minDistance, maxDistance);
            Vector3 desired = target.TransformPoint(new Vector3(offset.x, offset.y, -distance));
            transform.position = Vector3.Lerp(transform.position, desired, positionSmooth * Time.deltaTime);
            Vector3 look = target.position + Vector3.up * lookHeight - transform.position;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), rotationSmooth * Time.deltaTime);
        }
    }
}
