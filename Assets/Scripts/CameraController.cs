using UnityEngine;

namespace RickshawFleetEmpire
{
    /// <summary>Isometric follow camera: 45-degree tilt, smooth follow, portrait 9:16 framing and clamped pinch / scroll zoom. Assign any Transform as the target.</summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;

        [Header("Isometric View")]
        public float tiltAngle = 45f;
        public float followDistance = 12f;
        public float followSmoothness = 5f;
        public Vector3 lookAtOffset = new Vector3(0f, 1f, 0f);

        [Header("Zoom")]
        public float minDistance = 8f;
        public float maxDistance = 18f;
        public float zoomSpeed = 2f;
        public float pinchSensitivity = 0.01f;

        [Header("Portrait Framing")]
        public float portraitAspect = 9f / 16f;

        private Camera cam;
        private float previousPinchDistance;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = Camera.main;
        }

        private void Start() { ApplyPortraitAspect(); }

        private void LateUpdate()
        {
            HandleZoom();
            if (target != null) FollowTarget();
        }

        private void ApplyPortraitAspect()
        {
            if (cam == null || Screen.height <= Screen.width) return;
            cam.aspect = portraitAspect;
        }

        private void FollowTarget()
        {
            Quaternion tilt = Quaternion.Euler(tiltAngle, 0f, 0f);
            Vector3 desiredPosition = target.position - tilt * Vector3.forward * followDistance;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmoothness * Time.deltaTime);
            transform.LookAt(target.position + lookAtOffset);
        }

        private void HandleZoom()
        {
            float zoomDelta = -Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
            if (Input.touchCount == 2)
            {
                Touch first = Input.GetTouch(0);
                Touch second = Input.GetTouch(1);
                float pinchDistance = Vector2.Distance(first.position, second.position);
                if (previousPinchDistance > 0f) zoomDelta = (previousPinchDistance - pinchDistance) * pinchSensitivity;
                previousPinchDistance = pinchDistance;
            }
            else previousPinchDistance = 0f;
            followDistance = Mathf.Clamp(followDistance + zoomDelta, minDistance, maxDistance);
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            Quaternion tilt = Quaternion.Euler(tiltAngle, 0f, 0f);
            transform.position = target.position - tilt * Vector3.forward * followDistance;
            transform.LookAt(target.position + lookAtOffset);
        }
    }
}
