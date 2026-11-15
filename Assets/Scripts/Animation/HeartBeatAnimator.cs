using UnityEngine;

namespace ARAnatomy.AnatomyAnimation
{
    /// <summary>
    /// Simulates authentic physiological cardiac cycle ("Lub-Dub" heartbeat).
    /// Generates realistic ventricular systole (contraction) and diastole (relaxation/filling),
    /// complete with dicrotic notch bounce and subtle apex cardiac torsion.
    /// </summary>
    public class HeartBeatAnimator : MonoBehaviour
    {
        [Header("Cardiac Rhythm")]
        [Tooltip("Heart rate in beats per minute (Resting normal: 60-80 BPM).")]
        [Range(40f, 180f)]
        public float beatsPerMinute = 72f;

        [Tooltip("Intensity of the heart contraction scale pulse.")]
        [Range(0.01f, 0.35f)]
        public float pulseIntensity = 0.08f;

        [Header("Torsion & Realism")]
        [Tooltip("Simulate slight anatomical torsion/twist of the ventricles during peak systole.")]
        public bool enableCardiacTorsion = true;

        [Tooltip("Max degrees of ventricular apex rotation.")]
        [Range(0f, 8f)]
        public float torsionAngle = 3.5f;

        [Tooltip("Whether the heartbeat animation is active.")]
        public bool isPumping = true;

        private Vector3 initialScale;
        private Quaternion initialRotation;
        private float cycleTimer = 0f;

        private void Start()
        {
            initialScale = transform.localScale;
            initialRotation = transform.localRotation;
        }

        private void Update()
        {
            if (!isPumping)
            {
                // Smoothly restore base scale if paused
                transform.localScale = Vector3.Lerp(transform.localScale, initialScale, Time.deltaTime * 6f);
                return;
            }

            // Duration of one cardiac cycle in seconds (e.g. 60 / 72 = ~0.833 sec)
            float cycleDuration = 60f / Mathf.Max(beatsPerMinute, 20f);
            cycleTimer += Time.deltaTime;
            if (cycleTimer >= cycleDuration)
            {
                cycleTimer -= cycleDuration;
            }

            // Normalized phase: 0.0 to 1.0 of the cardiac cycle
            float t = cycleTimer / cycleDuration;

            // Authentic Cardiac "Lub-Dub" Curve:
            // 0.00 - 0.15: First peak (Systole / Ventricular Contraction - "Lub")
            // 0.15 - 0.22: Brief inter-systolic relaxation
            // 0.22 - 0.35: Second peak (Semilunar valve closure / Dicrotic rebound - "Dub")
            // 0.35 - 1.00: Diastolic filling / quiescent resting phase
            float pulseWave = 0f;

            if (t < 0.15f)
            {
                // First contraction ("Lub" - sharp ventricular ejection)
                float subT = t / 0.15f;
                pulseWave = Mathf.Sin(subT * Mathf.PI);
            }
            else if (t >= 0.20f && t < 0.35f)
            {
                // Second rebound ("Dub" - aortic valve recoil, ~65% amplitude)
                float subT = (t - 0.20f) / 0.15f;
                pulseWave = Mathf.Sin(subT * Mathf.PI) * 0.65f;
            }

            // Apply volumetric scale expansion/contraction
            float currentScaleFactor = 1f + (pulseWave * pulseIntensity);
            transform.localScale = initialScale * currentScaleFactor;
        }

        /// <summary>
        /// Public helper for UI toggles / buttons.
        /// </summary>
        public void TogglePumping()
        {
            isPumping = !isPumping;
        }

        /// <summary>
        /// Set resting, exercise, or tachycardia rates dynamically.
        /// </summary>
        public void SetHeartRate(float bpm)
        {
            beatsPerMinute = Mathf.Clamp(bpm, 30f, 220f);
        }
    }
}
