using UnityEngine;

namespace ARAnatomy.UI
{
    /// <summary>
    /// Dynamic Anatomical Callout Pin.
    /// - Anchors parented directly to 3D models (under Anatomy_Anchors) so they rotate 360° and animate seamlessly.
    /// - Leader lines dynamically update in LateUpdate (and in Scene view via [ExecuteAlways]).
    /// - Preserves your exact manually aligned world positions.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(LineRenderer))]
    public class AnatomyCalloutPin : MonoBehaviour
    {
        [Header("Connected Elements")]
        [Tooltip("The glowing anchor dot sphere on the model.")]
        public Transform anchorDot;

        [Tooltip("The floating 360 billboard badge card.")]
        public Transform badgeCard;

        [Tooltip("The 3D model that rotates/animates (auto-detected if empty).")]
        public Transform targetModel;

        [Tooltip("The leader line connecting the dot to the card.")]
        public LineRenderer lineRenderer;

        [Header("Line Connection Settings")]
        [Tooltip("Whether this badge is to the left of the model.")]
        public bool isLeftColumn = true;

        [Tooltip("Half width of the card so line connects cleanly to the inner edge.")]
        public float cardHalfWidth = 0.086f;

        private void OnEnable()
        {
            Setup();
        }

        private void Start()
        {
            Setup();
        }

        public void Setup()
        {
            if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();
            if (badgeCard == null) badgeCard = transform.Find("Badge_Card");

            // 1. Locate Anchor Dot
            if (anchorDot == null)
            {
                anchorDot = transform.Find("Anchor_Dot");
                if (anchorDot == null)
                {
                    string safeName = gameObject.name.Replace("Pin_", "Anchor_");
                    GameObject found = GameObject.Find(safeName);
                    if (found != null) anchorDot = found.transform;
                }
            }

            // 2. Locate 3D Model
            if (targetModel == null && gameObject.scene.isLoaded)
            {
                foreach (var root in gameObject.scene.GetRootGameObjects())
                {
                    if (root.GetComponentInChildren<MeshRenderer>() != null &&
                        !root.name.Contains("Canvas") && 
                        !root.name.Contains("XR") && 
                        !root.name.Contains("Camera") &&
                        !root.name.Contains("Callout"))
                    {
                        targetModel = root.transform;
                        break;
                    }
                }
            }

            // 3. Parent Anchor Dot directly to 3D Model (under Anatomy_Anchors)
            // Using true preserves the EXACT manually placed world coordinates!
            if (anchorDot != null && targetModel != null && !anchorDot.IsChildOf(targetModel))
            {
                Transform anchorsFolder = targetModel.Find("Anatomy_Anchors");
                if (anchorsFolder == null)
                {
                    GameObject folderObj = new GameObject("Anatomy_Anchors");
                    folderObj.transform.SetParent(targetModel, false);
                    folderObj.transform.localPosition = Vector3.zero;
                    folderObj.transform.localRotation = Quaternion.identity;
                    folderObj.transform.localScale = Vector3.one;
                    anchorsFolder = folderObj.transform;
                }

                // Preserve exact world position you aligned!
                anchorDot.SetParent(anchorsFolder, true);
            }

            if (anchorDot != null && badgeCard != null)
            {
                isLeftColumn = badgeCard.position.x < anchorDot.position.x;
            }
        }

        private void LateUpdate()
        {
            UpdateLine();
        }

        public void UpdateLine()
        {
            if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();

            if (lineRenderer != null && anchorDot != null && badgeCard != null)
            {
                // Start of Line: Glued to the moving anchor point on the rotating 3D organ
                Vector3 dotPos = anchorDot.position;

                // End of Line: Connected to the inner edge of the billboard badge card
                Vector3 cardPos = badgeCard.position;
                isLeftColumn = cardPos.x < dotPos.x;

                Vector3 connectionPoint = cardPos;
                if (isLeftColumn)
                {
                    connectionPoint += badgeCard.right * cardHalfWidth;
                }
                else
                {
                    connectionPoint -= badgeCard.right * cardHalfWidth;
                }

                lineRenderer.enabled = true;
                lineRenderer.useWorldSpace = true;
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, dotPos);
                lineRenderer.SetPosition(1, connectionPoint);
            }
        }
    }
}
