using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ARAnatomy.UI
{
    using ARAnatomy.AnatomyAnimation;

    /// <summary>
    /// Unified HUD Controller for all anatomical body part scenes.
    /// Provides two interactive toggle controls:
    /// 1. Labels Toggle: Instantly hides/shows all callout cards, leader lines, and anchor dots.
    /// 2. Motion Freeze Toggle: Freezes all animations (heartbeat, breathing, jaw, pulse, hover) to make the 3D model completely static.
    /// 
    /// Can be dropped onto any scene object. If UI buttons are not assigned in the Inspector,
    /// it automatically constructs a sleek modern floating toolbar on the active Canvas.
    /// </summary>
    public class AnatomySceneHUD : MonoBehaviour
    {
        [Header("Scene References (Optional - Auto-detected if empty)")]
        [Tooltip("Root container of all callout pins and badge cards.")]
        [SerializeField] private GameObject calloutPinsRoot;

        [Tooltip("Root container of anchor dots placed on the 3D model.")]
        [SerializeField] private GameObject anatomyAnchorsRoot;

        [Header("UI Button References (Optional - Auto-created if empty)")]
        [SerializeField] private Button toggleLabelsButton;
        [SerializeField] private TMP_Text labelsButtonText;

        [SerializeField] private Button toggleAnimationButton;
        [SerializeField] private TMP_Text animationButtonText;

        [Header("Initial State Settings")]
        [SerializeField] private bool labelsVisibleOnStart = true;
        [SerializeField] private bool animationActiveOnStart = true;

        // Runtime state tracking
        private bool isLabelsVisible = true;
        private bool isAnimationFrozen = false;

        // Cached animation components
        private List<Animator> cachedAnimators = new List<Animator>();
        private List<SkullAnimator> cachedSkullAnimators = new List<SkullAnimator>();
        private List<HeartBeatAnimator> cachedHeartAnimators = new List<HeartBeatAnimator>();
        private List<LungsBreathingAnimator> cachedLungsAnimators = new List<LungsBreathingAnimator>();
        private List<OrganPulseAnimator> cachedPulseAnimators = new List<OrganPulseAnimator>();
        private List<EyeMovementAnimator> cachedEyeAnimators = new List<EyeMovementAnimator>();

        // Cached Callout elements for robust visibility toggling
        private List<GameObject> cachedCalloutObjects = new List<GameObject>();
        private List<LineRenderer> cachedLineRenderers = new List<LineRenderer>();

        // References to runtime created HUD elements so they are NEVER hidden
        private GameObject toolbarGO;
        private GameObject hudCanvasGO;

        private void Awake()
        {
            FindSceneReferences();
            CacheAnimationComponents();
        }

        private void Start()
        {
            // If buttons were not wired in the Inspector, build a sleek floating toolbar automatically
            if (toggleLabelsButton == null || toggleAnimationButton == null)
            {
                CreateRuntimeFloatingHUD();
            }
            else
            {
                WireExistingButtons();
            }

            // Apply starting states
            SetLabelsVisibility(labelsVisibleOnStart);
            SetAnimationFrozen(!animationActiveOnStart);
        }

        /// <summary>
        /// Automatically locates callouts, anchors, and cards in the scene.
        /// </summary>
        public void FindSceneReferences()
        {
            cachedCalloutObjects.Clear();
            cachedLineRenderers.Clear();

            // 1. Locate Callout_Pins_Root
            if (calloutPinsRoot == null)
            {
                calloutPinsRoot = GameObject.Find("Callout_Pins_Root");
            }
            if (calloutPinsRoot != null && !cachedCalloutObjects.Contains(calloutPinsRoot))
            {
                cachedCalloutObjects.Add(calloutPinsRoot);
            }

            // 2. Locate Anatomy_Anchors
            if (anatomyAnchorsRoot == null)
            {
                anatomyAnchorsRoot = GameObject.Find("Anatomy_Anchors");
            }
            if (anatomyAnchorsRoot != null && !cachedCalloutObjects.Contains(anatomyAnchorsRoot))
            {
                cachedCalloutObjects.Add(anatomyAnchorsRoot);
            }

            // 3. Fallback discovery: Find all AnatomyCalloutPin components
            AnatomyCalloutPin[] pins = FindObjectsOfType<AnatomyCalloutPin>(true);
            foreach (var pin in pins)
            {
                if (pin != null)
                {
                    if (!cachedCalloutObjects.Contains(pin.gameObject))
                        cachedCalloutObjects.Add(pin.gameObject);

                    if (pin.anchorDot != null && !cachedCalloutObjects.Contains(pin.anchorDot.gameObject))
                        cachedCalloutObjects.Add(pin.anchorDot.gameObject);

                    if (pin.badgeCard != null && !cachedCalloutObjects.Contains(pin.badgeCard.gameObject))
                        cachedCalloutObjects.Add(pin.badgeCard.gameObject);
                }
            }

            // 4. Cache all LineRenderers
            LineRenderer[] lines = FindObjectsOfType<LineRenderer>(true);
            foreach (var line in lines)
            {
                if (line != null && !cachedLineRenderers.Contains(line))
                    cachedLineRenderers.Add(line);
            }
        }

        /// <summary>
        /// Locates all Animators and anatomical animation scripts.
        /// </summary>
        public void CacheAnimationComponents()
        {
            cachedAnimators = new List<Animator>(FindObjectsOfType<Animator>(true));
            cachedSkullAnimators = new List<SkullAnimator>(FindObjectsOfType<SkullAnimator>(true));
            cachedHeartAnimators = new List<HeartBeatAnimator>(FindObjectsOfType<HeartBeatAnimator>(true));
            cachedLungsAnimators = new List<LungsBreathingAnimator>(FindObjectsOfType<LungsBreathingAnimator>(true));
            cachedPulseAnimators = new List<OrganPulseAnimator>(FindObjectsOfType<OrganPulseAnimator>(true));
            cachedEyeAnimators = new List<EyeMovementAnimator>(FindObjectsOfType<EyeMovementAnimator>(true));
        }

        #region Public Toggle Actions

        /// <summary>
        /// Toggles callout labels, leader lines, and anchor dots on/off.
        /// </summary>
        public void ToggleLabels()
        {
            SetLabelsVisibility(!isLabelsVisible);
        }

        /// <summary>
        /// Sets labels and leader lines visibility explicitly.
        /// </summary>
        public void SetLabelsVisibility(bool visible)
        {
            isLabelsVisible = visible;

            // Toggle roots
            if (calloutPinsRoot != null) calloutPinsRoot.SetActive(visible);
            if (anatomyAnchorsRoot != null) anatomyAnchorsRoot.SetActive(visible);

            // Toggle individual cached elements (excluding the HUD toolbar and buttons)
            foreach (var obj in cachedCalloutObjects)
            {
                if (obj == null) continue;
                if (obj == gameObject) continue;
                if (toolbarGO != null && (obj == toolbarGO || toolbarGO.transform.IsChildOf(obj.transform))) continue;
                if (hudCanvasGO != null && (obj == hudCanvasGO || hudCanvasGO.transform.IsChildOf(obj.transform))) continue;
                if (toggleLabelsButton != null && toggleLabelsButton.transform.IsChildOf(obj.transform)) continue;
                if (toggleAnimationButton != null && toggleAnimationButton.transform.IsChildOf(obj.transform)) continue;

                obj.SetActive(visible);
            }

            foreach (var line in cachedLineRenderers)
            {
                if (line != null) line.enabled = visible;
            }

            UpdateLabelsButtonUI();
        }

        /// <summary>
        /// Toggles all organ animations between active and frozen (static).
        /// </summary>
        public void ToggleAnimation()
        {
            SetAnimationFrozen(!isAnimationFrozen);
        }

        /// <summary>
        /// Sets animation state explicitly: frozen (static) or active.
        /// </summary>
        public void SetAnimationFrozen(bool freeze)
        {
            isAnimationFrozen = freeze;

            // 1. Unity Standard Animators
            foreach (var anim in cachedAnimators)
            {
                if (anim != null)
                {
                    anim.speed = freeze ? 0f : 1f;
                }
            }

            // 2. Skull Animator
            foreach (var skull in cachedSkullAnimators)
            {
                if (skull != null)
                {
                    skull.enabled = !freeze;
                }
            }

            // 3. HeartBeat Animator
            foreach (var heart in cachedHeartAnimators)
            {
                if (heart != null)
                {
                    heart.isPumping = !freeze;
                    heart.enabled = !freeze;
                }
            }

            // 4. Lungs Breathing Animator
            foreach (var lung in cachedLungsAnimators)
            {
                if (lung != null)
                {
                    lung.isBreathing = !freeze;
                    lung.enabled = !freeze;
                }
            }

            // 5. Organ Pulse Animator (Brain, Kidney, etc.)
            foreach (var pulse in cachedPulseAnimators)
            {
                if (pulse != null)
                {
                    pulse.isPulsing = !freeze;
                    pulse.enabled = !freeze;
                }
            }

            // 6. Eye Movement Animator
            foreach (var eye in cachedEyeAnimators)
            {
                if (eye != null)
                {
                    eye.enabled = !freeze;
                }
            }

            UpdateAnimationButtonUI();
        }

        #endregion

        #region UI Button Wireup & Creation

        private void WireExistingButtons()
        {
            if (toggleLabelsButton != null)
            {
                toggleLabelsButton.onClick.RemoveAllListeners();
                toggleLabelsButton.onClick.AddListener(ToggleLabels);
            }

            if (toggleAnimationButton != null)
            {
                toggleAnimationButton.onClick.RemoveAllListeners();
                toggleAnimationButton.onClick.AddListener(ToggleAnimation);
            }

            UpdateLabelsButtonUI();
            UpdateAnimationButtonUI();
        }

        private void UpdateLabelsButtonUI()
        {
            if (labelsButtonText != null)
            {
                labelsButtonText.text = isLabelsVisible ? "Labels: ON" : "Labels: OFF";
            }

            if (toggleLabelsButton != null)
            {
                var colors = toggleLabelsButton.colors;
                colors.normalColor = isLabelsVisible 
                    ? new Color(0.12f, 0.45f, 0.75f, 0.85f) 
                    : new Color(0.20f, 0.22f, 0.28f, 0.70f);
                toggleLabelsButton.colors = colors;
            }
        }

        private void UpdateAnimationButtonUI()
        {
            if (animationButtonText != null)
            {
                animationButtonText.text = isAnimationFrozen ? "Motion: STATIC" : "Motion: PLAY";
            }

            if (toggleAnimationButton != null)
            {
                var colors = toggleAnimationButton.colors;
                colors.normalColor = isAnimationFrozen 
                    ? new Color(0.85f, 0.50f, 0.15f, 0.85f) 
                    : new Color(0.15f, 0.65f, 0.45f, 0.85f);
                toggleAnimationButton.colors = colors;
            }
        }

        /// <summary>
        /// Automatically registers a global scene-load listener so that ANY body part scene
        /// opened from HomeScreen or directly automatically receives this HUD.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitSceneLoadedHook()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoadedHandler;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoadedHandler;
        }

        private static void OnSceneLoadedHandler(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            string sceneName = scene.name;
            if (string.IsNullOrEmpty(sceneName) || sceneName.Contains("Home") || sceneName.Contains("Example") || sceneName.Contains("Finger") || sceneName.Contains("Lean"))
                return;

            // Wait until next frame or check if HUD exists
            if (FindObjectOfType<AnatomySceneHUD>() == null)
            {
                GameObject autoHUD = new GameObject("AnatomySceneHUD_AutoManager");
                autoHUD.AddComponent<AnatomySceneHUD>();
            }
        }

        /// <summary>
        /// Builds a sleek floating bottom toolbar with glassmorphism styling
        /// positioned at the bottom center of the device screen.
        /// </summary>
        private void CreateRuntimeFloatingHUD()
        {
            // 0. Crucial: Ensure an EventSystem exists in the scene so clicks and touches are registered!
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject esGO = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
            }

            // 1. Strictly locate or create a ScreenSpaceOverlay Canvas (NOT a 3D World Space Card Canvas)
            Canvas targetCanvas = null;
            Canvas[] allCanvases = FindObjectsOfType<Canvas>(true);
            foreach (var c in allCanvases)
            {
                if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && !c.name.Contains("Badge") && !c.name.Contains("Card"))
                {
                    targetCanvas = c;
                    break;
                }
            }

            if (targetCanvas == null)
            {
                GameObject canvasGO = new GameObject("HUD_ScreenSpaceCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvasGO.transform.SetParent(null); // Ensure top-level root in scene
                targetCanvas = canvasGO.GetComponent<Canvas>();
                targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                targetCanvas.sortingOrder = 999; // Ensure it floats on top of everything

                var scaler = canvasGO.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;

                hudCanvasGO = canvasGO;
            }
            else
            {
                hudCanvasGO = targetCanvas.gameObject;
            }

            // 2. Toolbar Container - Positioned strictly at Bottom-Center
            GameObject barGO = new GameObject("HUD_FloatingToolbar", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            barGO.transform.SetParent(targetCanvas.transform, false);
            toolbarGO = barGO;

            RectTransform barRT = barGO.GetComponent<RectTransform>();
            barRT.anchorMin = new Vector2(0.5f, 0f); // Bottom center anchor
            barRT.anchorMax = new Vector2(0.5f, 0f);
            barRT.pivot = new Vector2(0.5f, 0f);     // Bottom center pivot
            barRT.anchoredPosition = new Vector2(0f, 35f); // 35px from bottom edge
            barRT.sizeDelta = new Vector2(430f, 64f);

            // Sleek translucent dark glass pill backdrop (raycastTarget = false so it doesn't block buttons)
            Image barBg = barGO.GetComponent<Image>();
            barBg.color = new Color(0.04f, 0.08f, 0.15f, 0.78f);
            barBg.raycastTarget = false;

            var layout = barGO.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 14f;
            layout.padding = new RectOffset(10, 10, 6, 6);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;

            // 3. Create Labels Toggle Button (Left)
            toggleLabelsButton = CreateStyledButton(barGO.transform, "Btn_ToggleLabels", "Labels: ON", out labelsButtonText);
            toggleLabelsButton.onClick.AddListener(ToggleLabels);

            // 4. Create Animation Freeze Toggle Button (Right)
            toggleAnimationButton = CreateStyledButton(barGO.transform, "Btn_ToggleAnimation", "Motion: PLAY", out animationButtonText);
            toggleAnimationButton.onClick.AddListener(ToggleAnimation);

            // 5. Contextual AR Navigation Button
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            bool isARScene = currentScene.Contains("Vuforia") || currentScene.Contains("AR_");

            if (!isARScene)
            {
                // In 3D Viewer: Create Top-Right "View in AR" button
                GameObject arBtnGO = new GameObject("Btn_ViewInAR", typeof(RectTransform), typeof(Image), typeof(Button));
                arBtnGO.transform.SetParent(targetCanvas.transform, false);

                RectTransform arRT = arBtnGO.GetComponent<RectTransform>();
                arRT.anchorMin = new Vector2(1f, 1f); // Top Right
                arRT.anchorMax = new Vector2(1f, 1f);
                arRT.pivot = new Vector2(1f, 1f);
                arRT.anchoredPosition = new Vector2(-40f, -40f);
                arRT.sizeDelta = new Vector2(170f, 50f);

                Image arImg = arBtnGO.GetComponent<Image>();
                arImg.color = new Color(0.08f, 0.45f, 0.85f, 0.90f);
                arImg.raycastTarget = true;

                Button arBtn = arBtnGO.GetComponent<Button>();
                arBtn.onClick.AddListener(() =>
                {
                    ARAnatomy.AR.ARSceneNavigator.LaunchARForCurrentScene(currentScene);
                });

                GameObject arTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                arTxtGO.transform.SetParent(arBtnGO.transform, false);
                RectTransform arTxtRT = arTxtGO.GetComponent<RectTransform>();
                arTxtRT.anchorMin = Vector2.zero;
                arTxtRT.anchorMax = Vector2.one;
                arTxtRT.sizeDelta = Vector2.zero;

                var arTxt = arTxtGO.GetComponent<TextMeshProUGUI>();
                arTxt.text = "⛶ View in AR";
                arTxt.alignment = TextAlignmentOptions.Center;
                arTxt.fontSize = 18;
                arTxt.fontStyle = FontStyles.Bold;
                arTxt.color = Color.white;
                arTxt.raycastTarget = false;
            }
            else
            {
                // In AR Scene: Create Top-Left "< 3D Mode" button
                GameObject backBtnGO = new GameObject("Btn_ARBack", typeof(RectTransform), typeof(Image), typeof(Button));
                backBtnGO.transform.SetParent(targetCanvas.transform, false);

                RectTransform backRT = backBtnGO.GetComponent<RectTransform>();
                backRT.anchorMin = new Vector2(0f, 1f); // Top Left
                backRT.anchorMax = new Vector2(0f, 1f);
                backRT.pivot = new Vector2(0f, 1f);
                backRT.anchoredPosition = new Vector2(40f, -40f);
                backRT.sizeDelta = new Vector2(130f, 48f);

                Image backImg = backBtnGO.GetComponent<Image>();
                backImg.color = new Color(0.12f, 0.16f, 0.22f, 0.85f);
                backImg.raycastTarget = true;

                Button backBtn = backBtnGO.GetComponent<Button>();
                backBtn.onClick.AddListener(() =>
                {
                    ARAnatomy.AR.ARSceneNavigator.ReturnTo3DViewer(currentScene);
                });

                GameObject backTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                backTxtGO.transform.SetParent(backBtnGO.transform, false);
                RectTransform backTxtRT = backTxtGO.GetComponent<RectTransform>();
                backTxtRT.anchorMin = Vector2.zero;
                backTxtRT.anchorMax = Vector2.one;
                backTxtRT.sizeDelta = Vector2.zero;

                var backTxt = backTxtGO.GetComponent<TextMeshProUGUI>();
                backTxt.text = "< 3D Mode";
                backTxt.alignment = TextAlignmentOptions.Center;
                backTxt.fontSize = 18;
                backTxt.fontStyle = FontStyles.Bold;
                backTxt.color = Color.white;
                backTxt.raycastTarget = false;
            }

            UpdateLabelsButtonUI();
            UpdateAnimationButtonUI();
        }

        private Button CreateStyledButton(Transform parent, string name, string label, out TMP_Text textComp)
        {
            GameObject btnGO = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGO.transform.SetParent(parent, false);

            RectTransform rt = btnGO.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(175, 52);

            Image img = btnGO.GetComponent<Image>();
            img.color = new Color(0.12f, 0.45f, 0.75f, 0.85f);
            img.raycastTarget = true;

            Button btn = btnGO.GetComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = new Color(0.20f, 0.60f, 0.95f, 1f);
            cb.pressedColor = new Color(0.08f, 0.35f, 0.60f, 1f);
            btn.colors = cb;

            // Child Text
            GameObject txtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGO.transform.SetParent(btnGO.transform, false);

            RectTransform txtRT = txtGO.GetComponent<RectTransform>();
            txtRT.anchorMin = Vector2.zero;
            txtRT.anchorMax = Vector2.one;
            txtRT.sizeDelta = Vector2.zero;

            textComp = txtGO.GetComponent<TextMeshProUGUI>();
            textComp.text = label;
            textComp.alignment = TextAlignmentOptions.Center;
            textComp.fontSize = 20;
            textComp.fontStyle = FontStyles.Bold;
            textComp.color = Color.white;
            textComp.raycastTarget = false; // Important: do not intercept raycasts from button!

            return btn;
        }

        #endregion
    }
}
