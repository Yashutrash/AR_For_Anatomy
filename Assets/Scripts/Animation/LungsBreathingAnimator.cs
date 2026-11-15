using UnityEngine;

namespace ARAnatomy.AnatomyAnimation
{
    /// <summary>
    /// Simulates realistic physiological respiration (inhalation and exhalation cycles).
    /// Features anisotropic thoracic expansion (lungs expand more laterally and anteriorly than vertically)
    /// with gentle elastic recoil during exhalation.
    /// </summary>
    public class LungsBreathingAnimator : MonoBehaviour
    {
        [Header("Respiratory Rhythm")]
        [Tooltip("Breaths per minute (Normal resting adult: 12-18 BPM).")]
        [Range(6f, 40f)]
        public float breathsPerMinute = 15f;

        [Tooltip("Overall breathing depth/expansion amplitude.")]
        [Range(0.02f, 0.25f)]
        public float expansionAmplitude = 0.09f;

        [Header("Anisotropic Expansion Ratios")]
        [Tooltip("Lateral rib-cage expansion (Left/Right).")]
        public float lateralExpansionRatio = 1.0f;

        [Tooltip("Superior/Inferior diaphragm movement (Up/Down).")]
        public float verticalExpansionRatio = 0.5f;

        [Tooltip("Anterior/Posterior depth expansion (Front/Back).")]
        public float depthExpansionRatio = 0.85f;

        [Tooltip("Whether the breathing animation is active.")]
        public bool isBreathing = true;

        private Vector3 initialScale;
        private float respiratoryTimer = 0f;

        private void Start()
        {
            initialScale = transform.localScale;
        }

        private void Update()
        {
            if (!isBreathing)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, initialScale, Time.deltaTime * 3f);
                return;
            }

            // Duration of one complete breath (inspiration + pause + expiration + rest)
            float cycleDuration = 60f / Mathf.Max(breathsPerMinute, 4f);
            respiratoryTimer += Time.deltaTime;
            if (respiratoryTimer >= cycleDuration)
            {
                respiratoryTimer -= cycleDuration;
            }

            float t = respiratoryTimer / cycleDuration;

            // Physiological Asymmetric Respiratory Curve:
            // 0.00 - 0.40: Active Inhalation (smooth sinusoidal expansion)
            // 0.40 - 0.48: Brief end-inspiratory pause (alveolar diffusion)
            // 0.48 - 0.88: Passive Exhalation (exponential/smooth elastic recoil)
            // 0.88 - 1.00: End-expiratory resting pause
            float expansionCurve = 0f;

            if (t < 0.40f)
            {
                // Inhalation (0 to 1)
                float normT = t / 0.40f;
                expansionCurve = (1f - Mathf.Cos(normT * Mathf.PI)) * 0.5f;
            }
            else if (t < 0.48f)
            {
                // Alveolar diffusion peak
                expansionCurve = 1.0f;
            }
            else if (t < 0.88f)
            {
                // Exhalation (1 down to 0)
                float normT = (t - 0.48f) / 0.40f;
                expansionCurve = (1f + Mathf.Cos(normT * Mathf.PI)) * 0.5f;
            }
            else
            {
                // Resting baseline
                expansionCurve = 0f;
            }

            // Apply realistic non-uniform 3D scaling
            Vector3 scaledOffset = new Vector3(
                expansionCurve * expansionAmplitude * lateralExpansionRatio,
                expansionCurve * expansionAmplitude * verticalExpansionRatio,
                expansionCurve * expansionAmplitude * depthExpansionRatio
            );

            transform.localScale = initialScale + Vector3.Scale(initialScale, scaledOffset);
        }

        public void ToggleBreathing()
        {
            isBreathing = !isBreathing;
        }

        public void SetBreathsPerMinute(float bpm)
        {
            breathsPerMinute = Mathf.Clamp(bpm, 4f, 60f);
        }
    }
}
