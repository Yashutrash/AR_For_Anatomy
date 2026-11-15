using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace ARAnatomy
{
    /// <summary>
    /// Coordinates UI states for Markerless AR:
    /// - Guidance banners ("Scan floor/table", "Tap to place")
    /// - Placement control buttons (Reposition, Reset, Hide Planes)
    /// - Educational Bottom Sheet / Details Card for inspected anatomy parts
    /// </summary>
    public class ARUIController : MonoBehaviour
    {
        [Header("Guidance & Status Overlay")]
        [SerializeField] private GameObject scanningBanner;
        [SerializeField] private TMP_Text statusText;

        [Header("Placement Controls")]
        [SerializeField] private GameObject placementControlBar;
        [SerializeField] private Button repositionButton;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button togglePlanesButton;
        [SerializeField] private Button backButton;

        [Header("Anatomy Info Card / Bottom Sheet")]
        [SerializeField] private GameObject infoCardPanel;
        [SerializeField] private TMP_Text partTitleText;
        [SerializeField] private TMP_Text categoryText;
        [SerializeField] private TMP_Text functionBodyText;
        [SerializeField] private TMP_Text clinicalText;
        [SerializeField] private Button closeInfoCardButton;

        [Header("Home Navigation")]
        [SerializeField] private string homeSceneName = "HomeScreen";

        private ARPlacementManager placementManager;
        private bool arePlanesVisible = true;

        private void Awake()
        {
            placementManager = FindObjectOfType<ARPlacementManager>();

            if (repositionButton != null)
                repositionButton.onClick.AddListener(OnRepositionClicked);

            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetClicked);

            if (togglePlanesButton != null)
                togglePlanesButton.onClick.AddListener(OnTogglePlanesClicked);

            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);

            if (closeInfoCardButton != null)
                closeInfoCardButton.onClick.AddListener(HideAnatomyInfo);
        }

        private void Start()
        {
            // Initial state: Scanning for surfaces
            if (scanningBanner != null) scanningBanner.SetActive(true);
            if (statusText != null) statusText.text = "Slowly point your camera at a flat surface (table or floor)...";
            if (placementControlBar != null) placementControlBar.SetActive(false);
            if (infoCardPanel != null) infoCardPanel.SetActive(false);
        }

        public void OnModelPlaced(GameObject placedModel)
        {
            if (scanningBanner != null) scanningBanner.SetActive(false);
            if (placementControlBar != null) placementControlBar.SetActive(true);
            if (statusText != null) statusText.text = "Model Placed! 1-finger swipe to rotate, 2 fingers to scale, tap any part to inspect.";
        }

        public void OnRepositionStarted()
        {
            if (scanningBanner != null) scanningBanner.SetActive(true);
            if (statusText != null) statusText.text = "Move your camera to find a new placement spot, then tap.";
            if (infoCardPanel != null) infoCardPanel.SetActive(false);
        }

        public void OnPlacementReset()
        {
            if (scanningBanner != null) scanningBanner.SetActive(true);
            if (placementControlBar != null) placementControlBar.SetActive(false);
            if (infoCardPanel != null) infoCardPanel.SetActive(false);
            if (statusText != null) statusText.text = "Scan a flat surface to place the 3D model.";
        }

        public void DisplayAnatomyInfo(AnatomyPartData data)
        {
            if (infoCardPanel != null)
            {
                infoCardPanel.SetActive(true);

                if (partTitleText != null) partTitleText.text = data.partName;
                if (categoryText != null) categoryText.text = data.systemCategory;
                if (functionBodyText != null) functionBodyText.text = data.primaryFunction;
                if (clinicalText != null)
                {
                    clinicalText.text = string.IsNullOrEmpty(data.clinicalSignificance)
                        ? ""
                        : $"<b>Clinical Note:</b> {data.clinicalSignificance}";
                }
            }
        }

        public void HideAnatomyInfo()
        {
            if (infoCardPanel != null)
            {
                infoCardPanel.SetActive(false);
            }
        }

        private void OnRepositionClicked()
        {
            if (placementManager != null)
            {
                placementManager.RepositionModel();
            }
        }

        private void OnResetClicked()
        {
            if (placementManager != null)
            {
                placementManager.ResetPlacement();
            }
        }

        private void OnTogglePlanesClicked()
        {
            if (placementManager != null)
            {
                arePlanesVisible = !arePlanesVisible;
                placementManager.SetPlanesActive(arePlanesVisible);
            }
        }

        private void OnBackClicked()
        {
            SceneManager.LoadScene(homeSceneName);
        }
    }
}
