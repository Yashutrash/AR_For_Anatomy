using UnityEngine;
using UnityEngine.EventSystems;

namespace ARAnatomy
{
    /// <summary>
    /// Performs raycasting from the AR Camera towards the placed 3D Anatomy Model
    /// to detect taps on individual anatomical components and display their medical details.
    /// </summary>
    public class AnatomyPartInspector : MonoBehaviour
    {
        [Header("Layer & Distance")]
        [Tooltip("Layer mask containing anatomical mesh colliders.")]
        [SerializeField] private LayerMask anatomyLayer = ~0;

        [Tooltip("Maximum raycast distance for selecting anatomy parts.")]
        [SerializeField] private float maxRaycastDistance = 10f;

        [Header("UI Reference")]
        [SerializeField] private ARUIController uiController;

        private Camera arCamera;
        private AnatomyPartData currentlySelectedPart;

        private void Awake()
        {
            arCamera = Camera.main;
            if (uiController == null)
            {
                uiController = FindObjectOfType<ARUIController>();
            }
        }

        private void Update()
        {
            HandleTapToInspect();

            #if UNITY_EDITOR
            HandleEditorClickToInspect();
            #endif
        }

        private void HandleTapToInspect()
        {
            if (Input.touchCount != 1) return;

            Touch touch = Input.GetTouch(0);

            // Only inspect on initial touch release or tap
            if (touch.phase == TouchPhase.Ended && touch.deltaPosition.magnitude < 5f)
            {
                if (IsTouchOverUI(touch)) return;

                Ray ray = arCamera.ScreenPointToRay(touch.position);
                ProcessRaycast(ray);
            }
        }

        #if UNITY_EDITOR
        private void HandleEditorClickToInspect()
        {
            if (Input.GetMouseButtonUp(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

                Ray ray = arCamera.ScreenPointToRay(Input.mousePosition);
                ProcessRaycast(ray);
            }
        }
        #endif

        private void ProcessRaycast(Ray ray)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, maxRaycastDistance, anatomyLayer))
            {
                AnatomyPartData partData = hit.collider.GetComponent<AnatomyPartData>();
                if (partData == null)
                {
                    partData = hit.collider.GetComponentInParent<AnatomyPartData>();
                }

                if (partData != null)
                {
                    SelectPart(partData);
                }
            }
        }

        public void SelectPart(AnatomyPartData partData)
        {
            if (currentlySelectedPart != null && currentlySelectedPart != partData)
            {
                currentlySelectedPart.SetHighlighted(false);
            }

            currentlySelectedPart = partData;
            currentlySelectedPart.SetHighlighted(true);

            if (uiController != null)
            {
                uiController.DisplayAnatomyInfo(partData);
            }
        }

        public void DeselectCurrentPart()
        {
            if (currentlySelectedPart != null)
            {
                currentlySelectedPart.SetHighlighted(false);
                currentlySelectedPart = null;
            }

            if (uiController != null)
            {
                uiController.HideAnatomyInfo();
            }
        }

        private bool IsTouchOverUI(Touch touch)
        {
            if (EventSystem.current == null) return false;
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = touch.position
            };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }
    }
}
