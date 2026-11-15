using UnityEngine;

namespace ARAnatomy.AnatomyAnimation
{
    public enum SkullAnimationMode
    {
        AnatomicalShowcase,  // Gentle floating levitation & subtle showcase oscillation (Recommended)
        ContinuousTurntable, // Slow 360-degree museum inspection turntable rotation
        JawArticulation,    // Teeth articulation (Only teeth are separate in this 3D model)
        Both
    }

    /// <summary>
    /// Specialized anatomical animation for the Human Skull.
    /// In this specific 3D model, the cranium and jaw bone are fused into one single mesh (Skull_6),
    /// while the teeth are separate. This script provides an elegant museum inspection turntable,
    /// floating levitation, and optional dental articulation.
    /// </summary>
    public class SkullAnimator : MonoBehaviour
    {
        [Header("Animation Mode")]
        public SkullAnimationMode animationMode = SkullAnimationMode.AnatomicalShowcase;

        [Header("360 Turntable / Inspection Orbit")]
        [Tooltip("Degrees per second of slow continuous examination rotation.")]
        [Range(0f, 40f)]
        public float turntableSpeed = 12f;

        [Header("Jaw (Teeth) Articulation")]
        [Tooltip("Child transform of the lower jaw/teeth. Auto-detected if empty.")]
        public Transform mandibleTransform;

        [Tooltip("Speed of jaw opening/closing cycle.")]
        [Range(0.5f, 4.0f)]
        public float jawSpeed = 1.5f;

        [Tooltip("Maximum jaw opening angle in degrees.")]
        [Range(3f, 25f)]
        public float maxJawOpenAngle = 12f;

        [Tooltip("Whether the jaw articulation is active.")]
        public bool isJawMoving = true;

        [Header("Anatomical Showcase Float")]
        [Tooltip("Gentle vertical floating hover distance.")]
        [Range(0.01f, 0.08f)]
        public float hoverHeight = 0.025f;

        [Tooltip("Speed of the hover cycle.")]
        public float hoverSpeed = 1.2f;

        [Tooltip("Subtle yaw oscillation to showcase cranial sutures.")]
        [Range(0f, 15f)]
        public float showcaseYawAngle = 6.0f;

        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private Quaternion initialMandibleRotation;
        private bool hasMandible = false;

        private void Start()
        {
            initialPosition = transform.localPosition;
            initialRotation = transform.localRotation;

            // Auto-detect lower jaw if not explicitly set
            if (mandibleTransform == null)
            {
                Transform found = transform.Find("root/Teeth_Bottom_5");
                if (found == null) found = FindChildRecursive(transform, "Teeth_Bottom_5");
                if (found == null) found = FindChildRecursive(transform, "Mandible");
                if (found == null) found = FindChildRecursive(transform, "mandible");
                if (found == null) found = FindChildRecursive(transform, "Jaw");

                mandibleTransform = found;
            }

            if (mandibleTransform != null)
            {
                initialMandibleRotation = mandibleTransform.localRotation;
                hasMandible = true;
            }
        }

        private void Update()
        {
            // 1. Continuous Turntable (Slow 360 Examination Orbit)
            if (animationMode == SkullAnimationMode.ContinuousTurntable)
            {
                float hoverOffset = Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
                transform.localPosition = initialPosition + new Vector3(0f, hoverOffset, 0f);
                transform.Rotate(Vector3.up, turntableSpeed * Time.deltaTime, Space.Self);
            }
            // 2. Showcase Float (Gentle vertical hover levitation)
            else if (animationMode == SkullAnimationMode.AnatomicalShowcase || animationMode == SkullAnimationMode.Both)
            {
                float hoverOffset = Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
                transform.localPosition = new Vector3(initialPosition.x, initialPosition.y + hoverOffset, initialPosition.z);
            }

            // 3. Mandible (Teeth) Articulation
            if (hasMandible && isJawMoving && 
               (animationMode == SkullAnimationMode.JawArticulation || animationMode == SkullAnimationMode.Both))
            {
                // Smooth opening and closing waveform (0 to 1)
                float jawCycle = (Mathf.Sin(Time.time * jawSpeed * Mathf.PI * 2f) + 1f) * 0.5f;

                // Non-linear jaw curve (stays open briefly to show dental arches)
                float curvedJaw = Mathf.SmoothStep(0f, 1f, jawCycle);

                Quaternion jawRotation = Quaternion.AngleAxis(curvedJaw * maxJawOpenAngle, Vector3.right);
                mandibleTransform.localRotation = initialMandibleRotation * jawRotation;
            }
            else if (hasMandible && mandibleTransform.localRotation != initialMandibleRotation)
            {
                mandibleTransform.localRotation = Quaternion.Slerp(mandibleTransform.localRotation, initialMandibleRotation, Time.deltaTime * 6f);
            }
        }

        public void ToggleJaw()
        {
            isJawMoving = !isJawMoving;
            if (!isJawMoving && hasMandible)
            {
                mandibleTransform.localRotation = initialMandibleRotation;
            }
        }

        private Transform FindChildRecursive(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name.ToLower().Contains(childName.ToLower()))
                    return child;

                Transform result = FindChildRecursive(child, childName);
                if (result != null) return result;
            }
            return null;
        }
    }
}
