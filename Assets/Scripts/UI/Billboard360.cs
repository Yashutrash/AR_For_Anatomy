using UnityEngine;

namespace ARAnatomy.UI
{
    /// <summary>
    /// Makes any World-Space UI, text label, or 3D annotation card automatically face the camera
    /// in full 360 degrees as the user rotates or walks around the AR model.
    /// </summary>
    [ExecuteAlways]
    public class Billboard360 : MonoBehaviour
    {
        public enum BillboardAxis
        {
            Full3D,       // Tracks camera in all 3 axes (Pitch, Yaw, Roll)
            YAxisOnly,    // Upright billboard (yaw only - best for standing signs)
            CameraAligned // Strictly matches the camera's forward orientation
        }

        [Header("Billboard Alignment")]
        [Tooltip("How the billboard aligns with the camera.")]
        public BillboardAxis alignmentAxis = BillboardAxis.CameraAligned;

        [Tooltip("Invert forward vector if text appears mirrored or backwards.")]
        public bool invertForward = false;

        [Header("Smoothing")]
        [Tooltip("Enable smooth slerp rotation towards the camera.")]
        public bool smoothRotation = false;

        [Tooltip("Speed of the smooth rotation.")]
        [Range(1f, 30f)]
        public float rotationSpeed = 12f;

        private Camera targetCamera;

        private void Start()
        {
            FindTargetCamera();
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
            {
                FindTargetCamera();
                if (targetCamera == null) return;
            }

            Quaternion targetRotation = Quaternion.identity;

            switch (alignmentAxis)
            {
                case BillboardAxis.CameraAligned:
                    targetRotation = targetCamera.transform.rotation;
                    break;

                case BillboardAxis.Full3D:
                    Vector3 dirToCam = targetCamera.transform.position - transform.position;
                    if (dirToCam.sqrMagnitude > 0.0001f)
                    {
                        targetRotation = Quaternion.LookRotation(invertForward ? dirToCam : -dirToCam, targetCamera.transform.up);
                    }
                    break;

                case BillboardAxis.YAxisOnly:
                    Vector3 dirFlat = targetCamera.transform.position - transform.position;
                    dirFlat.y = 0;
                    if (dirFlat.sqrMagnitude > 0.0001f)
                    {
                        targetRotation = Quaternion.LookRotation(invertForward ? dirFlat : -dirFlat, Vector3.up);
                    }
                    break;
            }

            if (smoothRotation && Application.isPlaying)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
            else
            {
                transform.rotation = targetRotation;
            }
        }

        private void FindTargetCamera()
        {
            targetCamera = Camera.main;
            if (targetCamera == null)
            {
                targetCamera = FindObjectOfType<Camera>();
            }
        }
    }
}