#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace ARAnatomy.Editor
{
    public class SetupEyeComingSoon : MonoBehaviour
    {
        [MenuItem("AR Anatomy/Setup Eye Coming Soon (Remove Model & Add Popup)")]
        public static void SetupEyeComingSoonFeature()
        {
            string currentScenePath = EditorSceneManager.GetActiveScene().path;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            TMP_FontAsset fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/Roboto-Bold SDF");
            if (fontAsset == null) fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            // ==========================================
            // 1. SETUP COMING SOON MODAL ON HOME SCREEN
            // ==========================================
            string homeScenePath = "Assets/Scenes/HomeScreen.unity";
            if (System.IO.File.Exists(homeScenePath))
            {
                var scene = EditorSceneManager.OpenScene(homeScenePath);

                GameObject canvasObj = GameObject.Find("Canvas");
                GameObject handlerObj = GameObject.Find("ButtonHandler");

                if (canvasObj != null && handlerObj != null)
                {
                    SceneController sc = handlerObj.GetComponent<SceneController>();
                    if (sc == null) sc = handlerObj.AddComponent<SceneController>();

                    // Check if modal already exists
                    Transform existingModal = canvasObj.transform.Find("ComingSoon_Modal");
                    if (existingModal != null) Object.DestroyImmediate(existingModal.gameObject);

                    // Build ComingSoon_Modal
                    GameObject modalRoot = new GameObject("ComingSoon_Modal");
                    modalRoot.transform.SetParent(canvasObj.transform, false);
                    RectTransform rootRect = modalRoot.AddComponent<RectTransform>();
                    rootRect.anchorMin = Vector2.zero;
                    rootRect.anchorMax = Vector2.one;
                    rootRect.offsetMin = Vector2.zero;
                    rootRect.offsetMax = Vector2.zero;

                    CanvasGroup cg = modalRoot.AddComponent<CanvasGroup>();

                    // A. Dark Backdrop
                    GameObject backdropObj = new GameObject("Backdrop");
                    backdropObj.transform.SetParent(modalRoot.transform, false);
                    Image backdropImg = backdropObj.AddComponent<Image>();
                    backdropImg.color = new Color(0.02f, 0.04f, 0.08f, 0.88f); // #050a14 dark overlay
                    RectTransform backdropRect = backdropObj.GetComponent<RectTransform>();
                    backdropRect.anchorMin = Vector2.zero;
                    backdropRect.anchorMax = Vector2.one;
                    backdropRect.offsetMin = Vector2.zero;
                    backdropRect.offsetMax = Vector2.zero;
                    Button backdropBtn = backdropObj.AddComponent<Button>();

                    // B. Central Dialog Card
                    GameObject dialogObj = new GameObject("Dialog_Card");
                    dialogObj.transform.SetParent(modalRoot.transform, false);
                    Image cardImg = dialogObj.AddComponent<Image>();
                    cardImg.color = new Color(0.07f, 0.11f, 0.19f, 0.98f); // #121c30 dark glass
                    RectTransform dialogRect = dialogObj.GetComponent<RectTransform>();
                    dialogRect.sizeDelta = new Vector2(560f, 380f);
                    dialogRect.anchoredPosition = Vector2.zero;

                    // Cyan Accent Top Bar
                    GameObject topBarObj = new GameObject("Top_Accent_Bar");
                    topBarObj.transform.SetParent(dialogObj.transform, false);
                    Image barImg = topBarObj.AddComponent<Image>();
                    barImg.color = new Color(0.22f, 0.74f, 0.97f, 1f); // #38bdf8
                    RectTransform barRect = topBarObj.GetComponent<RectTransform>();
                    barRect.anchorMin = new Vector2(0f, 1f);
                    barRect.anchorMax = new Vector2(1f, 1f);
                    barRect.pivot = new Vector2(0.5f, 1f);
                    barRect.sizeDelta = new Vector2(0f, 4f);
                    barRect.anchoredPosition = Vector2.zero;

                    // Badge Pill (COMING SOON)
                    GameObject badgeObj = new GameObject("Badge_Pill");
                    badgeObj.transform.SetParent(dialogObj.transform, false);
                    Image badgeImg = badgeObj.AddComponent<Image>();
                    badgeImg.color = new Color(0.06f, 0.45f, 0.65f, 0.5f);
                    RectTransform badgeRect = badgeObj.GetComponent<RectTransform>();
                    badgeRect.anchorMin = new Vector2(0.5f, 1f);
                    badgeRect.anchorMax = new Vector2(0.5f, 1f);
                    badgeRect.pivot = new Vector2(0.5f, 1f);
                    badgeRect.sizeDelta = new Vector2(180f, 32f);
                    badgeRect.anchoredPosition = new Vector2(0f, -28f);

                    GameObject badgeTextObj = new GameObject("Badge_TMP");
                    badgeTextObj.transform.SetParent(badgeObj.transform, false);
                    TextMeshProUGUI badgeTMP = badgeTextObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) badgeTMP.font = fontAsset;
                    badgeTMP.text = "COMING SOON";
                    badgeTMP.fontSize = 13;
                    badgeTMP.fontStyle = FontStyles.Bold;
                    badgeTMP.color = new Color(0.56f, 0.89f, 0.99f, 1f); // #90e0ef
                    badgeTMP.alignment = TextAlignmentOptions.Center;
                    RectTransform btRect = badgeTextObj.GetComponent<RectTransform>();
                    btRect.anchorMin = Vector2.zero;
                    btRect.anchorMax = Vector2.one;
                    btRect.offsetMin = Vector2.zero;
                    btRect.offsetMax = Vector2.zero;

                    // Title
                    GameObject titleObj = new GameObject("Title_TMP");
                    titleObj.transform.SetParent(dialogObj.transform, false);
                    TextMeshProUGUI titleTMP = titleObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) titleTMP.font = fontAsset;
                    titleTMP.text = "Human Eye & Vision";
                    titleTMP.fontSize = 24;
                    titleTMP.fontStyle = FontStyles.Bold;
                    titleTMP.color = Color.white;
                    titleTMP.alignment = TextAlignmentOptions.Center;
                    RectTransform titleRect = titleObj.GetComponent<RectTransform>();
                    titleRect.anchorMin = new Vector2(0.5f, 1f);
                    titleRect.anchorMax = new Vector2(0.5f, 1f);
                    titleRect.pivot = new Vector2(0.5f, 1f);
                    titleRect.sizeDelta = new Vector2(480f, 40f);
                    titleRect.anchoredPosition = new Vector2(0f, -80f);

                    // Message Body
                    GameObject msgObj = new GameObject("Message_TMP");
                    msgObj.transform.SetParent(dialogObj.transform, false);
                    TextMeshProUGUI msgTMP = msgObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) msgTMP.font = fontAsset;
                    msgTMP.text = "The interactive 3D anatomical eye model and optical pathway simulations are currently under development.\n\nStay tuned for the upcoming release!";
                    msgTMP.fontSize = 16;
                    msgTMP.color = new Color(0.80f, 0.85f, 0.92f, 1f);
                    msgTMP.alignment = TextAlignmentOptions.Center;
                    msgTMP.lineSpacing = 18f;
                    RectTransform msgRect = msgObj.GetComponent<RectTransform>();
                    msgRect.anchorMin = new Vector2(0.5f, 0.5f);
                    msgRect.anchorMax = new Vector2(0.5f, 0.5f);
                    msgRect.pivot = new Vector2(0.5f, 0.5f);
                    msgRect.sizeDelta = new Vector2(460f, 120f);
                    msgRect.anchoredPosition = new Vector2(0f, -10f);

                    // "Got It" Button
                    GameObject gotItObj = new GameObject("Button_GotIt");
                    gotItObj.transform.SetParent(dialogObj.transform, false);
                    Image btnImg = gotItObj.AddComponent<Image>();
                    btnImg.color = new Color(0.14f, 0.48f, 0.76f, 1f); // #237bc2
                    Button gotItBtn = gotItObj.AddComponent<Button>();
                    RectTransform btnRect = gotItObj.GetComponent<RectTransform>();
                    btnRect.anchorMin = new Vector2(0.5f, 0f);
                    btnRect.anchorMax = new Vector2(0.5f, 0f);
                    btnRect.pivot = new Vector2(0.5f, 0f);
                    btnRect.sizeDelta = new Vector2(200f, 48f);
                    btnRect.anchoredPosition = new Vector2(0f, 32f);

                    GameObject btnTextObj = new GameObject("Btn_TMP");
                    btnTextObj.transform.SetParent(gotItObj.transform, false);
                    TextMeshProUGUI btnTMP = btnTextObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) btnTMP.font = fontAsset;
                    btnTMP.text = "Got It";
                    btnTMP.fontSize = 17;
                    btnTMP.fontStyle = FontStyles.Bold;
                    btnTMP.color = Color.white;
                    btnTMP.alignment = TextAlignmentOptions.Center;
                    RectTransform btr = btnTextObj.GetComponent<RectTransform>();
                    btr.anchorMin = Vector2.zero;
                    btr.anchorMax = Vector2.one;
                    btr.offsetMin = Vector2.zero;
                    btr.offsetMax = Vector2.zero;

                    // Attach ComingSoonModal script
                    var modalComp = modalRoot.AddComponent<ARAnatomy.UI.ComingSoonModal>();
                    modalComp.modalRoot = modalRoot;
                    modalComp.modalDialog = dialogRect;
                    modalComp.canvasGroup = cg;
                    modalComp.titleText = titleTMP;
                    modalComp.badgeText = badgeTMP;
                    modalComp.messageText = msgTMP;
                    modalComp.closeButton = gotItBtn;
                    modalComp.backdropButton = backdropBtn;

                    sc.comingSoonModal = modalComp;
                    EditorUtility.SetDirty(sc);

                    // Connect Eye Card Button OnClick to ShowEyeComingSoon
                    GameObject eyeCard = GameObject.Find("Digestive");
                    if (eyeCard == null) eyeCard = GameObject.Find("Human_Eye");
                    if (eyeCard != null)
                    {
                        Button eyeBtn = eyeCard.GetComponent<Button>();
                        if (eyeBtn == null) eyeBtn = eyeCard.AddComponent<Button>();

                        while (eyeBtn.onClick.GetPersistentEventCount() > 0)
                        {
                            UnityEditor.Events.UnityEventTools.RemovePersistentListener(eyeBtn.onClick, 0);
                        }

                        UnityEditor.Events.UnityEventTools.AddPersistentListener(eyeBtn.onClick, sc.ShowEyeComingSoon);
                        EditorUtility.SetDirty(eyeBtn);
                    }

                    // Start modal inactive
                    modalRoot.SetActive(false);

                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log("<color=green>[AR Anatomy] HomeScreen Coming Soon modal created & wired to Eye card!</color>");
                }
            }

            // ==========================================
            // 2. CLEAN EYE SCENE (REMOVE MODEL & ADD SCREEN)
            // ==========================================
            string eyeScenePath = "Assets/Scenes/Body_Parts/Eye.unity";
            if (System.IO.File.Exists(eyeScenePath))
            {
                var scene = EditorSceneManager.OpenScene(eyeScenePath);

                // Remove 3D model and callout pins
                var toClean = new System.Collections.Generic.List<GameObject>();
                foreach (var root in scene.GetRootGameObjects())
                {
                    string n = root.name;
                    if (n.Contains("Human_Eye") || n.Contains("Eye") || n.Contains("Callout") || n.Contains("Lowpoly") || n.Contains("Highpoly"))
                    {
                        if (!n.Contains("Canvas") && !n.Contains("Camera") && !n.Contains("Origin"))
                        {
                            toClean.Add(root);
                        }
                    }

                    // Check for any remaining mesh renderers outside Canvas/Camera
                    if (root.GetComponentInChildren<MeshRenderer>() != null &&
                        !root.name.Contains("Canvas") && !root.name.Contains("XR") && !root.name.Contains("Camera"))
                    {
                        if (!toClean.Contains(root)) toClean.Add(root);
                    }
                }

                foreach (var obj in toClean)
                {
                    if (obj != null) Object.DestroyImmediate(obj);
                }

                // Add centered Coming Soon Card to Eye Canvas
                GameObject canvasObj = GameObject.Find("Canvas");
                GameObject handlerObj = GameObject.Find("ButtonHandler");
                if (canvasObj != null)
                {
                    Transform oldCard = canvasObj.transform.Find("Eye_ComingSoon_Card");
                    if (oldCard != null) Object.DestroyImmediate(oldCard.gameObject);

                    GameObject cardObj = new GameObject("Eye_ComingSoon_Card");
                    cardObj.transform.SetParent(canvasObj.transform, false);
                    Image cImg = cardObj.AddComponent<Image>();
                    cImg.color = new Color(0.07f, 0.11f, 0.19f, 0.96f);
                    RectTransform cRect = cardObj.GetComponent<RectTransform>();
                    cRect.sizeDelta = new Vector2(600f, 340f);
                    cRect.anchoredPosition = Vector2.zero;

                    // Accent bar
                    GameObject barObj = new GameObject("Bar");
                    barObj.transform.SetParent(cardObj.transform, false);
                    Image bImg = barObj.AddComponent<Image>();
                    bImg.color = new Color(0.22f, 0.74f, 0.97f, 1f);
                    RectTransform br = barObj.GetComponent<RectTransform>();
                    br.anchorMin = new Vector2(0f, 1f);
                    br.anchorMax = new Vector2(1f, 1f);
                    br.pivot = new Vector2(0.5f, 1f);
                    br.sizeDelta = new Vector2(0f, 4f);
                    br.anchoredPosition = Vector2.zero;

                    // Title
                    GameObject titleObj = new GameObject("Title");
                    titleObj.transform.SetParent(cardObj.transform, false);
                    TextMeshProUGUI tTMP = titleObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) tTMP.font = fontAsset;
                    tTMP.text = "Human Eye";
                    tTMP.fontSize = 28;
                    tTMP.fontStyle = FontStyles.Bold;
                    tTMP.color = Color.white;
                    tTMP.alignment = TextAlignmentOptions.Center;
                    RectTransform tr = titleObj.GetComponent<RectTransform>();
                    tr.anchorMin = new Vector2(0.5f, 1f);
                    tr.anchorMax = new Vector2(0.5f, 1f);
                    tr.pivot = new Vector2(0.5f, 1f);
                    tr.sizeDelta = new Vector2(500f, 50f);
                    tr.anchoredPosition = new Vector2(0f, -40f);

                    // Subtitle
                    GameObject subObj = new GameObject("Subtitle");
                    subObj.transform.SetParent(cardObj.transform, false);
                    TextMeshProUGUI sTMP = subObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) sTMP.font = fontAsset;
                    sTMP.text = "<color=#38bdf8><b>COMING SOON</b></color>\n<size=16><color=#cbd5e1>Interactive 3D model and optical pathway simulations are currently under development.</color></size>";
                    sTMP.fontSize = 20;
                    sTMP.alignment = TextAlignmentOptions.Center;
                    RectTransform sr = subObj.GetComponent<RectTransform>();
                    sr.anchorMin = new Vector2(0.5f, 0.5f);
                    sr.anchorMax = new Vector2(0.5f, 0.5f);
                    sr.pivot = new Vector2(0.5f, 0.5f);
                    sr.sizeDelta = new Vector2(520f, 100f);
                    sr.anchoredPosition = new Vector2(0f, 10f);

                    // Back to Home Button
                    GameObject backObj = new GameObject("Back_To_Home_Btn");
                    backObj.transform.SetParent(cardObj.transform, false);
                    Image bbi = backObj.AddComponent<Image>();
                    bbi.color = new Color(0.14f, 0.48f, 0.76f, 1f);
                    Button bbBtn = backObj.AddComponent<Button>();
                    RectTransform bbr = backObj.GetComponent<RectTransform>();
                    bbr.anchorMin = new Vector2(0.5f, 0f);
                    bbr.anchorMax = new Vector2(0.5f, 0f);
                    bbr.pivot = new Vector2(0.5f, 0f);
                    bbr.sizeDelta = new Vector2(240f, 50f);
                    bbr.anchoredPosition = new Vector2(0f, 30f);

                    GameObject bbText = new GameObject("Text");
                    bbText.transform.SetParent(backObj.transform, false);
                    TextMeshProUGUI bbTMP = bbText.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) bbTMP.font = fontAsset;
                    bbTMP.text = "← Back to Home";
                    bbTMP.fontSize = 17;
                    bbTMP.fontStyle = FontStyles.Bold;
                    bbTMP.color = Color.white;
                    bbTMP.alignment = TextAlignmentOptions.Center;
                    RectTransform bbtr = bbText.GetComponent<RectTransform>();
                    bbtr.anchorMin = Vector2.zero;
                    bbtr.anchorMax = Vector2.one;
                    bbtr.offsetMin = Vector2.zero;
                    bbtr.offsetMax = Vector2.zero;

                    if (handlerObj != null)
                    {
                        SceneController sc = handlerObj.GetComponent<SceneController>();
                        if (sc != null)
                        {
                            UnityEditor.Events.UnityEventTools.AddStringPersistentListener(bbBtn.onClick, sc.SwitchScenes, "HomeScreen");
                        }
                    }
                }

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log("<color=green>[AR Anatomy] Eye 3D model removed from Eye.unity & clean Coming Soon card installed!</color>");
            }

            if (!string.IsNullOrEmpty(currentScenePath))
            {
                EditorSceneManager.OpenScene(currentScenePath);
            }

            Debug.Log("<color=green>[AR Anatomy] Human Eye Coming Soon feature fully configured!</color>");
        }
    }
}
#endif
