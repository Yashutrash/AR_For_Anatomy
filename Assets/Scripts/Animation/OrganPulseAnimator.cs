using UnityEngine;

namespace ARAnatomy.AnatomyAnimation
{
    public enum OrganAnimationType
    {
        BrainNeuralWave,
        KidneyFiltrationPulse,
        DigestivePeristalsis,
        GentleSubtlePulse
    }

    /// <summary>
    /// Versatile organic procedural animation for Brain, Kidneys, and Digestive tract.
    /// Provides gentle physiological pulsation or peristaltic undulating movement.
    /// </summary>
    public class OrganPulseAnimator : MonoBehaviour
    {
        [Header("Organ Type")]
        public OrganAnimationType organType = OrganAnimationType.BrainNeuralWave;

        [Header("Animation Parameters")]
        [Tooltip("Speed/frequency of the organic cycle.")]
        [Range(0.2f, 3.0f)]
        public float frequency = 0.8f;

        [Tooltip("Amplitude of the scale pulsation.")]
        [Range(0.01f, 0.12f)]
        public float amplitude = 0.035f;

        [Tooltip("Whether the animation is active.")]
        public bool isPulsing = true;

        private Vector3 initialScale;
        private Vector3 initialPosition;

        private void Start()
        {
            initialScale = transform.localScale;
            initialPosition = transform.localPosition;
            ConfigureDefaults();
        }

        private void ConfigureDefaults()
        {
            switch (organType)
            {
                case OrganAnimationType.BrainNeuralWave:
                    frequency = 0.65f; // Slow, calm cranial rhythm (~40 bpm)
                    amplitude = 0.025f;
                    break;
                case OrganAnimationType.KidneyFiltrationPulse:
                    frequency = 1.1f;  // Pulsatile renal arterial flow
                    amplitude = 0.035f;
                    break;
                case OrganAnimationType.DigestivePeristalsis:
                    frequency = 0.45f; // Slow deep smooth undulating peristalsis wave
                    amplitude = 0.045f;
                    break;
            }
        }

        private void Update()
        {
            if (!isPulsing)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, initialScale, Time.deltaTime * 4f);
                return;
            }

            float time = Time.time * frequency * Mathf.PI * 2f;

            if (organType == OrganAnimationType.DigestivePeristalsis)
            {
                // Non-uniform peristaltic wave: expands lateral, compresses depth alternately
                float waveX = Mathf.Sin(time) * amplitude;
                float waveY = Mathf.Sin(time + 1.0f) * (amplitude * 0.7f);
                float waveZ = Mathf.Cos(time) * (amplitude * 0.8f);

                transform.localScale = new Vector3(
                    initialScale.x * (1f + waveX),
                    initialScale.y * (1f + waveY),
                    initialScale.z * (1f + waveZ)
                );
            }
            else
            {
                // Smooth sinusoidal harmonic pulse
                float pulse = (Mathf.Sin(time) + 0.3f * Mathf.Sin(time * 2f)) * amplitude;
                transform.localScale = initialScale * (1f + pulse);
            }
        }

        public void TogglePulsing()
        {
            isPulsing = !isPulsing;
        }
    }
}
