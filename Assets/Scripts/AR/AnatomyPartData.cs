using UnityEngine;

namespace ARAnatomy
{
    /// <summary>
    /// Attach this component to individual anatomical sub-meshes/colliders
    /// to provide rich educational information when inspected in AR.
    /// </summary>
    public class AnatomyPartData : MonoBehaviour
    {
        [Header("Part Identity")]
        [Tooltip("The formal anatomical name of this organ or component.")]
        public string partName = "Anatomical Structure";

        [Tooltip("Biological system or category (e.g. Nervous System, Cardiovascular, Renal).")]
        public string systemCategory = "Human Anatomy";

        [Header("Educational Information")]
        [TextArea(3, 6)]
        [Tooltip("Primary biological or physiological function.")]
        public string primaryFunction = "Detailed physiological function and role in the human body.";

        [TextArea(2, 4)]
        [Tooltip("Clinical significance, common pathologies, or medical notes.")]
        public string clinicalSignificance = "Clinical relevance and medical insights.";

        [Header("Highlight Material (Optional)")]
        [Tooltip("Optional material or color applied when this part is selected.")]
        public Color highlightColor = new Color(0.2f, 0.7f, 1f, 1f);

        private Material originalMaterial;
        private Renderer partRenderer;

        private void Awake()
        {
            partRenderer = GetComponent<Renderer>();
            if (partRenderer != null)
            {
                originalMaterial = partRenderer.material;
            }
        }

        public void SetHighlighted(bool highlighted)
        {
            if (partRenderer == null) return;

            if (highlighted)
            {
                partRenderer.material.color = highlightColor;
            }
            else if (originalMaterial != null)
            {
                partRenderer.material.color = originalMaterial.color;
            }
        }
    }
}
