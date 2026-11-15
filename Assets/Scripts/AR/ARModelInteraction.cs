using UnityEngine;
using UnityEngine.EventSystems;

namespace ARAnatomy
{
    /// <summary>
    /// AR-safe interaction controller:
    /// - 1-Finger drag: Smoothly rotates the anatomy model around the Y-axis.
    /// - 2-Finger pinch: Scales localScale between minScale and maxScale (preserves AR Camera FOV!).
    /// - Desktop Editor fallback: Left-drag rotates, Mouse Scroll zooms.
    /// </summary>
    public class ARModelInteraction : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [Tooltip("Speed multiplier for 1-finger rotation.")]
        [SerializeField] private float rotationSpeed = 0.25f;

        [Tooltip("Enable dual-axis tilt (pitch as well as yaw). Default is yaw only.")]
        [SerializeField] private bool allowTilt = false;

        [Tooltip("Smoothing/damping factor for rotational momentum.")]
        [SerializeField] private float rotationDamping = 10f;

        [Header("Scale / Zoom Settings")]
        [Tooltip("Minimum allowed local uniform scale.")]
        [SerializeField] private float minScale = 0.05f;

        [Tooltip("Maximum allowed local uniform scale.")]
        [SerializeField] private float maxScale = 1.5f;

        [Tooltip("Pinch zoom sensitivity.")]
        [SerializeField] private float pinchSensitivity = 0.002f;

        private Vector2 previousTouchDelta;
        private float targetRotationY;
        private float currentRotationY;
        private Vector3 targetScale;

        private void Start()
        {
            currentRotationY = transform.eulerAngles.y;
            targetRotationY = currentRotationY;
            targetScale = transform.localScale;
        }

        private void Update()
        {
            HandleTouchGestures();

            #if UNITY_EDITOR
            HandleEditorInputs();
            #endif

            ApplyTransformSmoothing();
        }

        private void HandleTouchGestures()
        {
            // Do not interact if touch is over a UI button / overlay
            if (Input.touchCount > 0 && IsTouchOverUI(Input.GetTouch(0)))
            {
                return;
            }

            // --- 1 Finger: Smooth Rotate ---
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Moved)
                {
                    float deltaX = touch.deltaPosition.x;
                    targetRotationY -= deltaX * rotationSpeed;

                    if (allowTilt)
                    {
                        float deltaY = touch.deltaPosition.y;
                        transform.Rotate(Vector3.right, deltaY * rotationSpeed, Space.World);
                    }
                }
            }
            // --- 2 Fingers: Pinch to Scale / Zoom ---
            else if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                Vector2 prevPos0 = touch0.position - touch0.deltaPosition;
                Vector2 prevPos1 = touch1.position - touch1.deltaPosition;

                float prevDistance = (prevPos0 - prevPos1).magnitude;
                float currentDistance = (touch0.position - touch1.position).magnitude;
                float deltaDistance = currentDistance - prevDistance;

                float scaleChange = deltaDistance * pinchSensitivity;
                float newScaleFactor = targetScale.x + scaleChange;

                newScaleFactor = Mathf.Clamp(newScaleFactor, minScale, maxScale);
                targetScale = Vector3.one * newScaleFactor;
            }
        }

        private void ApplyTransformSmoothing()
        {
            // Smoothly interpolate rotation
            currentRotationY = Mathf.Lerp(currentRotationY, targetRotationY, Time.deltaTime * rotationDamping);
            transform.rotation = Quaternion.Euler(transform.eulerAngles.x, currentRotationY, transform.eulerAngles.z);

            // Smoothly interpolate scale
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 12f);
        }

        #if UNITY_EDITOR
        private void HandleEditorInputs()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            // Mouse rotation (Left-click drag)
            if (Input.GetMouseButton(0))
            {
                float mouseDeltaX = Input.GetAxis("Mouse X");
                targetRotationY -= mouseDeltaX * 8f;
            }

            // Mouse wheel zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                float newScaleFactor = Mathf.Clamp(targetScale.x + scroll * 0.5f, minScale, maxScale);
                targetScale = Vector3.one * newScaleFactor;
            }
        }
        #endif

        private bool IsTouchOverUI(Touch touch)
        {
            if (EventSystem.current == null) return false;
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = touch.position
            };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }

        /// <summary>
        /// Resets the rotation and scale back to baseline.
        /// </summary>
        public void ResetTransform(Vector3 baselineScale)
        {
            targetScale = baselineScale;
            targetRotationY = 0f;
            currentRotationY = 0f;
            transform.localScale = baselineScale;
            transform.rotation = Quaternion.identity;
        }
    }
}
