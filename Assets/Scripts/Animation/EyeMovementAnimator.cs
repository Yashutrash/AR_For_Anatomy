using UnityEngine;

namespace ARAnatomy.AnatomyAnimation
{
    /// <summary>
    /// Simulates natural physiological ocular movements (saccades, microsaccades, and smooth gaze drift).
    /// Gives the 3D eye model lifelike presence rather than a static mannequin appearance.
    /// </summary>
    public class EyeMovementAnimator : MonoBehaviour
    {
        [Header("Gaze Limits")]
        [Tooltip("Max horizontal gaze deviation angle (degrees).")]
        [Range(2f, 25f)]
        public float maxHorizontalAngle = 14f;

        [Tooltip("Max vertical gaze deviation angle (degrees).")]
        [Range(2f, 20f)]
        public float maxVerticalAngle = 10f;

        [Header("Timing")]
        [Tooltip("Minimum seconds between natural eye saccades.")]
        public float minSaccadeInterval = 1.2f;

        [Tooltip("Maximum seconds between natural eye saccades.")]
        public float maxSaccadeInterval = 3.5f;

        [Tooltip("Speed of the smooth eye turn.")]
        public float turnSpeed = 8f;

        [Tooltip("Whether dynamic eye tracking/scanning is active.")]
        public bool isTracking = true;

        private Quaternion baseRotation;
        private Quaternion targetRotation;
        private float nextSaccadeTimer = 0f;

        private void Start()
        {
            baseRotation = transform.localRotation;
            targetRotation = baseRotation;
            ScheduleNextSaccade();
        }

        private void Update()
        {
            if (!isTracking)
            {
                transform.localRotation = Quaternion.Slerp(transform.localRotation, baseRotation, Time.deltaTime * 4f);
                return;
            }

            nextSaccadeTimer -= Time.deltaTime;
            if (nextSaccadeTimer <= 0f)
            {
                TriggerNewGazeTarget();
                ScheduleNextSaccade();
            }

            // Smooth organic interpolation to the target gaze direction
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * turnSpeed);
        }

        private void TriggerNewGazeTarget()
        {
            // Pick a new subtle organic gaze point (biased towards center)
            float yaw = Random.Range(-maxHorizontalAngle, maxHorizontalAngle);
            float pitch = Random.Range(-maxVerticalAngle, maxVerticalAngle);

            // 35% chance to glance straight ahead
            if (Random.value < 0.35f)
            {
                yaw *= 0.2f;
                pitch *= 0.2f;
            }

            Quaternion offset = Quaternion.Euler(pitch, yaw, 0f);
            targetRotation = baseRotation * offset;
        }

        private void ScheduleNextSaccade()
        {
            nextSaccadeTimer = Random.Range(minSaccadeInterval, maxSaccadeInterval);
        }

        public void ToggleTracking()
        {
            isTracking = !isTracking;
        }
    }
}
