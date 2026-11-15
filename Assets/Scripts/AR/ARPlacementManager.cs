using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARAnatomy
{
    /// <summary>
    /// Handles markerless plane detection, placement reticle tracking,
    /// and spawning/anchoring anatomy 3D models on real-world horizontal surfaces.
    /// </summary>
    [RequireComponent(typeof(ARRaycastManager))]
    [RequireComponent(typeof(ARPlaneManager))]
    public class ARPlacementManager : MonoBehaviour
    {
        [Header("Prefabs & Placement")]
        [Tooltip("The 3D Anatomy Model to place on the detected plane.")]
        [SerializeField] private GameObject anatomyPrefab;

        [Tooltip("Reticle GameObject indicating the target surface position.")]
        [SerializeField] private GameObject placementReticle;

        [Header("Placement Settings")]
        [Tooltip("Initial scale applied to the spawned anatomy model.")]
        [SerializeField] private Vector3 initialModelScale = new Vector3(0.25f, 0.25f, 0.25f);

        [Tooltip("Automatically orient the placed model facing towards the camera.")]
        [SerializeField] private bool faceCameraOnPlacement = true;

        [Tooltip("Hide detected planes after the model is placed for a cleaner view.")]
        [SerializeField] private bool hidePlanesAfterPlacement = true;

        [Header("Events & References")]
        [SerializeField] private ARUIController uiController;

        private ARRaycastManager raycastManager;
        private ARPlaneManager planeManager;
        private Camera arCamera;
        private GameObject spawnedModel;
        private Pose currentPlacementPose;
        private bool isPoseValid = false;
        private bool isObjectPlaced = false;

        private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

        public bool IsObjectPlaced => isObjectPlaced;
        public GameObject SpawnedModel => spawnedModel;

        private void Awake()
        {
            raycastManager = GetComponent<ARRaycastManager>();
            planeManager = GetComponent<ARPlaneManager>();
            arCamera = Camera.main;
        }

        private void Start()
        {
            if (placementReticle != null)
            {
                placementReticle.SetActive(false);
            }

            // If an in-scene object was assigned, hide it until placed on a detected surface
            if (anatomyPrefab != null && anatomyPrefab.scene.IsValid())
            {
                anatomyPrefab.SetActive(false);
            }
        }

        private void Update()
        {
            // If the model is not placed yet (or in repositioning mode), update the reticle
            if (!isObjectPlaced)
            {
                UpdatePlacementPose();
                UpdatePlacementIndicator();
            }

            // Handle touch placement
            HandleTouchPlacement();

            #if UNITY_EDITOR
            // Editor testing fallback: press Space or left click to place
            if (Input.GetKeyDown(KeyCode.Space) && !isObjectPlaced)
            {
                PlaceModelAtPose(new Pose(arCamera.transform.position + arCamera.transform.forward * 1.0f - Vector3.up * 0.3f, Quaternion.identity));
            }
            #endif
        }

        /// <summary>
        /// Casts a ray from the screen center to find planes detected by ARCore / ARKit.
        /// </summary>
        private void UpdatePlacementPose()
        {
            if (arCamera == null)
            {
                arCamera = Camera.main;
                if (arCamera == null) return;
            }

            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

            // Raycast against detected planes (within polygon boundary)
            if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
            {
                isPoseValid = true;
                currentPlacementPose = hits[0].pose;

                if (faceCameraOnPlacement)
                {
                    Vector3 cameraForward = arCamera.transform.forward;
                    Vector3 cameraBearing = new Vector3(cameraForward.x, 0f, cameraForward.z).normalized;
                    currentPlacementPose.rotation = Quaternion.LookRotation(cameraBearing);
                }
            }
            else
            {
                isPoseValid = false;
            }
        }

        /// <summary>
        /// Updates the placement reticle position and visibility based on raycast status.
        /// </summary>
        private void UpdatePlacementIndicator()
        {
            if (placementReticle == null) return;

            if (isPoseValid && !isObjectPlaced)
            {
                placementReticle.SetActive(true);
                placementReticle.transform.SetPositionAndRotation(currentPlacementPose.position, currentPlacementPose.rotation);
            }
            else
            {
                placementReticle.SetActive(false);
            }
        }

        /// <summary>
        /// Checks for user touch input to anchor the anatomy model.
        /// </summary>
        private void HandleTouchPlacement()
        {
            if (isObjectPlaced || !isPoseValid) return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    // Prevent placing if touching an active UI element (e.g. back button, menu)
                    if (IsPointerOverUI(touch)) return;

                    PlaceModelAtPose(currentPlacementPose);
                }
            }
        }

        /// <summary>
        /// Places or repositions the 3D anatomy model at the target pose.
        /// </summary>
        public void PlaceModelAtPose(Pose targetPose)
        {
            if (spawnedModel == null)
            {
                if (anatomyPrefab != null)
                {
                    // Check if anatomyPrefab is an existing scene object or an asset prefab
                    if (anatomyPrefab.scene.IsValid())
                    {
                        spawnedModel = anatomyPrefab;
                        spawnedModel.SetActive(true);
                        spawnedModel.transform.SetPositionAndRotation(targetPose.position, targetPose.rotation);
                    }
                    else
                    {
                        spawnedModel = Instantiate(anatomyPrefab, targetPose.position, targetPose.rotation);
                        spawnedModel.transform.localScale = initialModelScale;
                    }
                }
                else
                {
                    Debug.LogWarning("[ARPlacementManager] No Anatomy Prefab assigned to spawn.");
                    return;
                }
            }
            else
            {
                spawnedModel.SetActive(true);
                spawnedModel.transform.SetPositionAndRotation(targetPose.position, targetPose.rotation);
            }

            // Ensure the spawned model has interaction script attached
            ARModelInteraction interaction = spawnedModel.GetComponent<ARModelInteraction>();
            if (interaction == null)
            {
                interaction = spawnedModel.AddComponent<ARModelInteraction>();
            }

            isObjectPlaced = true;

            if (placementReticle != null)
            {
                placementReticle.SetActive(false);
            }

            if (hidePlanesAfterPlacement)
            {
                SetPlanesActive(false);
            }

            if (uiController != null)
            {
                uiController.OnModelPlaced(spawnedModel);
            }
        }

        /// <summary>
        /// Allows the user to reposition the model by reactivating surface tracking.
        /// </summary>
        public void RepositionModel()
        {
            isObjectPlaced = false;
            SetPlanesActive(true);

            if (uiController != null)
            {
                uiController.OnRepositionStarted();
            }
        }

        /// <summary>
        /// Resets the placed model and clears current scene state.
        /// </summary>
        public void ResetPlacement()
        {
            if (spawnedModel != null)
            {
                Destroy(spawnedModel);
                spawnedModel = null;
            }

            isObjectPlaced = false;
            SetPlanesActive(true);

            if (uiController != null)
            {
                uiController.OnPlacementReset();
            }
        }

        /// <summary>
        /// Toggles plane visibility on or off.
        /// </summary>
        public void SetPlanesActive(bool isActive)
        {
            if (planeManager == null) return;

            planeManager.enabled = isActive;
            foreach (var plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(isActive);
            }
        }

        /// <summary>
        /// Configures a new anatomy model prefab dynamically (e.g., from scene selection).
        /// </summary>
        public void SetAnatomyPrefab(GameObject newPrefab)
        {
            anatomyPrefab = newPrefab;
            if (isObjectPlaced)
            {
                ResetPlacement();
            }
        }

        /// <summary>
        /// Helper to determine if a touch is over a UI element on mobile or desktop.
        /// </summary>
        public static bool IsPointerOverUI(Touch touch)
        {
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = touch.position
            };
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }

        public static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
