using UnityEngine;

/// <summary>
/// Handles smooth 360 touch/mouse rotation and strictly clamped zoom scaling for 3D anatomy models.
/// Supports both mobile touch (1-finger rotate, 2-finger pinch) and Unity Editor / Desktop mouse (drag + scroll wheel).
/// </summary>
public class RotateAndZoom_3 : MonoBehaviour
{
    [Header("Target & Rotation")]
    public GameObject targetObject;
    public float rotateSpeed = 120.0f;
    public bool invertRotation = false;

    [Header("Fixed Zoom Limits (Clamped)")]
    [Tooltip("Multiplier for minimum allowed zoom (e.g. 0.4x of original size).")]
    public float minZoomMultiplier = 0.4f;

    [Tooltip("Multiplier for maximum allowed zoom (e.g. 2.5x of original size).")]
    public float maxZoomMultiplier = 2.5f;

    [Tooltip("Sensitivity of pinch-to-zoom on touchscreens.")]
    public float pinchZoomSensitivity = 0.005f;

    [Tooltip("Sensitivity of mouse wheel zoom in the Editor.")]
    public float mouseScrollSensitivity = 0.15f;

    [Tooltip("Legacy zoom speed compatibility.")]
    public float zoomSpeed = 5.0f;

    private Vector3 baseScale;
    private float currentZoomFactor = 1.0f;
    private Vector2 touchPrevPos0;
    private Vector2 touchPrevPos1;
    private Vector3 lastMousePos;
    private bool isDraggingMouse = false;

    private void Start()
    {
        if (targetObject == null)
        {
            targetObject = gameObject;
        }

        baseScale = targetObject.transform.localScale;
    }

    private void Update()
    {
        if (targetObject == null) return;

        HandleTouchInput();
        HandleMouseInput();
    }

    private void HandleTouchInput()
    {
        // 1. One-Finger Touch: Rotate
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                float direction = invertRotation ? 1f : -1f;
                float rotX = touch.deltaPosition.x * rotateSpeed * 0.02f * direction;
                targetObject.transform.Rotate(Vector3.up, rotX, Space.World);
            }
        }
        // 2. Two-Finger Touch: Pinch to Zoom (Fixed Clamped)
        else if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            // Calculate previous positions
            Vector2 touch0Prev = touch0.position - touch0.deltaPosition;
            Vector2 touch1Prev = touch1.position - touch1.deltaPosition;

            float prevDistance = (touch0Prev - touch1Prev).magnitude;
            float currentDistance = (touch0.position - touch1.position).magnitude;

            float deltaDistance = currentDistance - prevDistance;

            if (Mathf.Abs(deltaDistance) > 0.5f)
            {
                ApplyZoomDelta(deltaDistance * pinchZoomSensitivity);
            }
        }
    }

    private void HandleMouseInput()
    {
        // 1. Mouse Drag: Rotate (Left Click or Right Click)
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Input.mousePosition;
            isDraggingMouse = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDraggingMouse = false;
        }

        if (isDraggingMouse && Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            float direction = invertRotation ? 1f : -1f;
            float rotY = delta.x * (rotateSpeed * 0.05f) * direction;
            targetObject.transform.Rotate(Vector3.up, rotY, Space.World);
            lastMousePos = Input.mousePosition;
        }

        // 2. Mouse Scroll Wheel: Zoom (Fixed Clamped)
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            ApplyZoomDelta(scroll * mouseScrollSensitivity);
        }
    }

    /// <summary>
    /// Adjusts the model scale clamped strictly between minZoomMultiplier and maxZoomMultiplier.
    /// </summary>
    private void ApplyZoomDelta(float delta)
    {
        currentZoomFactor += delta;
        currentZoomFactor = Mathf.Clamp(currentZoomFactor, minZoomMultiplier, maxZoomMultiplier);

        targetObject.transform.localScale = baseScale * currentZoomFactor;
    }

    /// <summary>
    /// Resets the model zoom back to 1.0x.
    /// </summary>
    public void ResetZoom()
    {
        currentZoomFactor = 1.0f;
        targetObject.transform.localScale = baseScale;
    }
}