using UnityEngine;

namespace ARAnatomy
{
    /// <summary>
    /// Animates the markerless AR placement indicator (reticle) with a subtle pulse/spin effect
    /// to provide visual feedback that a surface has been detected and is ready for placement.
    /// </summary>
    public class PlacementReticle : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseMagnitude = 0.08f;

        private Vector3 initialScale;

        private void Awake()
        {
            initialScale = transform.localScale;
        }

        private void OnEnable()
        {
            transform.localScale = initialScale;
        }

        private void Update()
        {
            // Subtle slow spin around the plane normal (up axis)
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);

            // Gentle pulsing scale
            float scaleMultiplier = 1f + Mathf.Sin(Time.time * pulseSpeed * Mathf.PI) * pulseMagnitude;
            transform.localScale = initialScale * scaleMultiplier;
        }
    }
}
