using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ARAnatomy.AR
{
    using ARAnatomy.UI;

    /// <summary>
    /// Coordinates which anatomical organ is displayed on the Vuforia Ground Plane Stage.
    /// Dynamically activates the organ requested by the 3D Inspection Viewer (Skull, Heart, Kidney, etc.)
    /// and configures the top Back button to return to the originating 3D scene.
    /// </summary>
    public class AROrganManager : MonoBehaviour
    {
        [Header("Organ Containers under Ground Plane Stage")]
        public GameObject organSkull;
        public GameObject organHeart;
        public GameObject organKidney;
        public GameObject organLungs;
        public GameObject organBrain;

        [Header("AR Navigation UI")]
        public Button backButton;
        public TMP_Text titleBadgeText;

        private void Start()
        {
            ApplyActiveOrganSelection();
            SetupBackButton();
        }

        /// <summary>
        /// Activates the chosen organ container and deactivates others.
        /// </summary>
        public void ApplyActiveOrganSelection()
        {
            string target = ARSceneNavigator.ActiveOrgan.ToLower();

            // Auto-detect children if references weren't manually wired
            AutoDetectOrganContainers();

            bool showSkull = target.Contains("skull");
            bool showHeart = target.Contains("heart");
            bool showKidney = target.Contains("kidney");
            bool showLungs = target.Contains("lung");
            bool showBrain = target.Contains("brain");

            // If nothing matched, default to Skull if available
            if (!showSkull && !showHeart && !showKidney && !showLungs && !showBrain)
            {
                showSkull = true;
            }

            if (organSkull != null) organSkull.SetActive(showSkull);
            if (organHeart != null) organHeart.SetActive(showHeart);
            if (organKidney != null) organKidney.SetActive(showKidney);
            if (organLungs != null) organLungs.SetActive(showLungs);
            if (organBrain != null) organBrain.SetActive(showBrain);

            // Re-bind HUD references so the [Labels: ON/OFF] and [Motion: PLAY/STATIC] buttons control the active organ
            var hud = FindObjectOfType<AnatomySceneHUD>();
            if (hud != null)
            {
                hud.FindSceneReferences();
                hud.CacheAnimationComponents();
            }

            Debug.Log($"[AROrganManager] Active AR Organ set to: {ARSceneNavigator.ActiveOrgan}");
        }

        private void AutoDetectOrganContainers()
        {
            foreach (Transform child in transform)
            {
                string n = child.name.ToLower();
                if (n.Contains("skull") && organSkull == null) organSkull = child.gameObject;
                else if (n.Contains("heart") && organHeart == null) organHeart = child.gameObject;
                else if (n.Contains("kidney") && organKidney == null) organKidney = child.gameObject;
                else if (n.Contains("lung") && organLungs == null) organLungs = child.gameObject;
                else if (n.Contains("brain") && organBrain == null) organBrain = child.gameObject;
            }
        }

        private void SetupBackButton()
        {
            if (backButton == null)
            {
                // Look for existing UI back button
                var btn = GameObject.Find("Btn_Back");
                if (btn != null) backButton = btn.GetComponent<Button>();
            }

            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(OnBackClicked);
            }
        }

        public void OnBackClicked()
        {
            ARSceneNavigator.ReturnFromAR();
        }
    }
}
