#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace ARAnatomy.Editor
{
    public class CalibrateAllAnatomicalScenes : MonoBehaviour
    {
        [MenuItem("AR Anatomy/Calibrate All Anatomical Cards (Clean & Perfect)")]
        public static void CalibrateAllScenes()
        {
            string currentScenePath = EditorSceneManager.GetActiveScene().path;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            TMP_FontAsset fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/Roboto-Bold SDF");
            if (fontAsset == null) fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            Shader unlitShader = Shader.Find("Sprites/Default");
            if (unlitShader == null) unlitShader = Shader.Find("Unlit/Color");
            Material dotMat = new Material(unlitShader);
            dotMat.color = new Color(0.22f, 0.74f, 0.97f, 1f); // #38bdf8 cyan

            var organConfigs = new Dictionary<string, (string[] possibleModelNames, (string title, string role, bool isLeft, float yRatio)[] pins)>()
            {
                {
                    "Human_skull",
                    (
                        new[] { "Human_Skull", "Skull", "Skull_Model" },
                        new (string, string, bool, float)[]
                        {
                            ("Frontal Bone", "Forehead & supraorbital rim", true, 0.75f),
                            ("Mandible (Jaw)", "Movable TMJ joint for speech", true, 0.22f),
                            ("Parietal Bone", "Superior cranial vault", false, 0.78f),
                            ("Zygomatic Arch", "Cheekbone & eye orbit", false, 0.32f),
                        }
                    )
                },
                {
                    "Heart",
                    (
                        new[] { "Heart", "Human_Heart_Model", "Human_Heart" },
                        new (string, string, bool, float)[]
                        {
                            ("Aorta", "Main systemic arterial trunk", true, 0.85f),
                            ("Superior Vena Cava", "Upper systemic venous return", true, 0.52f),
                            ("Coronary Arteries", "Myocardial arterial supply", true, 0.18f),
                            ("Pulmonary Artery", "Transports blood to lungs for O2", false, 0.75f),
                            ("Left Ventricle", "High-pressure systemic pump", false, 0.22f),
                        }
                    )
                },
                {
                    "Lungs",
                    (
                        new[] { "Lungs With Texture", "Human_Lungs_Model", "Human_Lungs", "Lungs" },
                        new (string, string, bool, float)[]
                        {
                            ("Trachea", "Main cartilaginous airway", true, 0.85f),
                            ("Right Lung (3 Lobes)", "Primary pulmonary gas exchange", true, 0.35f),
                            ("Pulmonary Vessels", "Pulmonary arterial & venous transit", false, 0.72f),
                            ("Left Lung (2 Lobes)", "Bilobed lung with cardiac notch", false, 0.30f),
                        }
                    )
                },
                {
                    "Kidney",
                    (
                        new[] { "Human_Kidney (1)", "Human_Kidney", "Kidney", "Kidney_Model" },
                        new (string, string, bool, float)[]
                        {
                            ("Renal Cortex", "Plasma ultrafiltration layer", true, 0.80f),
                            ("Renal Vein", "Returns filtered blood to IVC", true, 0.35f),
                            ("Renal Artery", "High pressure arterial blood", false, 0.75f),
                            ("Ureter", "Transports urine to bladder", false, 0.22f),
                        }
                    )
                },
                {
                    "Brain",
                    (
                        new[] { "Regions_of_the_brain", "Brain", "Brain_Model" },
                        new (string, string, bool, float)[]
                        {
                            ("Frontal Lobe", "Executive function & motor cortex", true, 0.80f),
                            ("Temporal Lobe", "Auditory cortex & memory", true, 0.45f),
                            ("Parietal Lobe", "Somatosensory touch & space", false, 0.82f),
                            ("Occipital Lobe", "Primary visual cortex (V1)", false, 0.48f),
                            ("Cerebellum", "Balance & motor coordination", false, 0.18f),
                        }
                    )
                }
            };

            foreach (var kvp in organConfigs)
            {
                string scenePath = $"Assets/Scenes/Body_Parts/{kvp.Key}.unity";
                if (!System.IO.File.Exists(scenePath)) continue;

                var scene = EditorSceneManager.OpenScene(scenePath);

                // 1. Hide the old 2D ScrollArea white block so it never blocks the cards
                GameObject scrollArea = GameObject.Find("ScrollArea");
                if (scrollArea != null)
                {
                    scrollArea.SetActive(false);
                    EditorUtility.SetDirty(scrollArea);
                }

                // 2. Remove any previous pin containers
                GameObject oldRoot = GameObject.Find("Callout_Pins_Root");
                if (oldRoot != null) Object.DestroyImmediate(oldRoot);

                GameObject oldPins = GameObject.Find("Callout_Pins");
                if (oldPins != null) Object.DestroyImmediate(oldPins);

                // 3. Locate Model
                GameObject modelObj = null;
                foreach (var name in kvp.Value.possibleModelNames)
                {
                    modelObj = GameObject.Find(name);
                    if (modelObj != null) break;
                }

                if (modelObj == null)
                {
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        if (root.GetComponentInChildren<MeshRenderer>() != null &&
                            !root.name.Contains("Canvas") && !root.name.Contains("XR") && !root.name.Contains("Camera"))
                        {
                            modelObj = root;
                            break;
                        }
                    }
                }

                if (modelObj == null) continue;

                Renderer[] renderers = modelObj.GetComponentsInChildren<Renderer>();
                if (renderers.Length == 0) continue;

                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }

                Vector3 center = bounds.center;
                Vector3 extents = bounds.extents;

                // 4. Create clean World-Space Root
                GameObject pinsRoot = new GameObject("Callout_Pins_Root");
                pinsRoot.transform.position = Vector3.zero;
                pinsRoot.transform.rotation = Quaternion.identity;
                pinsRoot.transform.localScale = Vector3.one;

                float sideMargin = Mathf.Max(extents.x * 0.45f, 0.15f);
                float leftCardX = bounds.min.x - sideMargin;
                float rightCardX = bounds.max.x + sideMargin;

                // Create Anatomy_Anchors container DIRECTLY inside the 3D model
                // This ensures all dots and lines seamlessly rotate and animate with the organ!
                Transform existingAnchors = modelObj.transform.Find("Anatomy_Anchors");
                if (existingAnchors != null) Object.DestroyImmediate(existingAnchors.gameObject);

                GameObject anchorsContainer = new GameObject("Anatomy_Anchors");
                anchorsContainer.transform.SetParent(modelObj.transform, false);
                anchorsContainer.transform.localPosition = Vector3.zero;
                anchorsContainer.transform.localRotation = Quaternion.identity;
                anchorsContainer.transform.localScale = Vector3.one;

                Vector3 modelScale = modelObj.transform.lossyScale;
                Vector3 dotScale = new Vector3(
                    0.012f / Mathf.Max(Mathf.Abs(modelScale.x), 0.0001f),
                    0.012f / Mathf.Max(Mathf.Abs(modelScale.y), 0.0001f),
                    0.012f / Mathf.Max(Mathf.Abs(modelScale.z), 0.0001f)
                );

                foreach (var pin in kvp.Value.pins)
                {
                    string safeName = pin.title.Replace(" ", "_").Replace("(", "").Replace(")", "").Replace("&", "and");
                    GameObject pinObj = new GameObject($"Pin_{safeName}");
                    pinObj.transform.SetParent(pinsRoot.transform, false);

                    float yPos = Mathf.Lerp(bounds.min.y + extents.y * 0.15f, bounds.max.y - extents.y * 0.15f, pin.yRatio);
                    float surfaceX = pin.isLeft ? (center.x - extents.x * 0.72f) : (center.x + extents.x * 0.72f);
                    float surfaceZ = center.z + extents.z * 0.25f;
                    Vector3 worldAnchor = new Vector3(surfaceX, yPos, surfaceZ);

                    float cardX = pin.isLeft ? leftCardX : rightCardX;
                    Vector3 worldCard = new Vector3(cardX, yPos, center.z);

                    // 1. LineRenderer (Cyan leader line)
                    LineRenderer lr = pinObj.AddComponent<LineRenderer>();
                    lr.useWorldSpace = true;
                    lr.startWidth = 0.0016f;
                    lr.endWidth = 0.0010f;
                    lr.positionCount = 2;
                    lr.SetPosition(0, worldAnchor);
                    lr.SetPosition(1, worldCard);
                    lr.material = dotMat;

                    // 2. Glowing Anchor Dot attached to the Model (moves & rotates with the organ!)
                    GameObject dotObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    dotObj.name = $"Anchor_{safeName}";
                    dotObj.transform.position = worldAnchor;
                    dotObj.transform.SetParent(anchorsContainer.transform, true); // true keeps world position!
                    dotObj.transform.localScale = dotScale;
                    var col = dotObj.GetComponent<Collider>();
                    if (col != null) Object.DestroyImmediate(col);
                    var rend = dotObj.GetComponent<Renderer>();
                    if (rend != null) rend.material = dotMat;

                    // 3. Floating 360 Billboard Badge Card
                    GameObject cardObj = new GameObject("Badge_Card");
                    cardObj.transform.SetParent(pinObj.transform, false);
                    cardObj.transform.position = worldCard;
                    cardObj.transform.localScale = new Vector3(0.00075f, 0.00075f, 0.00075f);

                    Canvas canvas = cardObj.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.WorldSpace;
                    cardObj.AddComponent<CanvasScaler>();
                    cardObj.AddComponent<GraphicRaycaster>();

                    RectTransform canvasRect = cardObj.GetComponent<RectTransform>();
                    canvasRect.sizeDelta = new Vector2(230, 62);

                    // 360 Billboard (smoothly faces camera)
                    var bb = cardObj.AddComponent<ARAnatomy.UI.Billboard360>();
                    bb.alignmentAxis = ARAnatomy.UI.Billboard360.BillboardAxis.CameraAligned;

                    // Background Pill (dark navy glass)
                    GameObject bgObj = new GameObject("Card_BG");
                    bgObj.transform.SetParent(cardObj.transform, false);
                    Image bg = bgObj.AddComponent<Image>();
                    bg.color = new Color(0.05f, 0.08f, 0.15f, 0.92f);
                    bg.raycastTarget = false;
                    RectTransform bgRect = bgObj.GetComponent<RectTransform>();
                    bgRect.anchorMin = Vector2.zero;
                    bgRect.anchorMax = Vector2.one;
                    bgRect.offsetMin = Vector2.zero;
                    bgRect.offsetMax = Vector2.zero;

                    // Cyan Indicator Accent Bar on left
                    GameObject barObj = new GameObject("Indicator_Bar");
                    barObj.transform.SetParent(cardObj.transform, false);
                    Image barImg = barObj.AddComponent<Image>();
                    barImg.color = new Color(0.22f, 0.74f, 0.97f, 1f);
                    barImg.raycastTarget = false;
                    RectTransform barRect = barObj.GetComponent<RectTransform>();
                    barRect.anchorMin = new Vector2(0f, 0f);
                    barRect.anchorMax = new Vector2(0f, 1f);
                    barRect.pivot = new Vector2(0f, 0.5f);
                    barRect.sizeDelta = new Vector2(4f, 0f);
                    barRect.anchoredPosition = Vector2.zero;

                    // Text Content (Title + Role)
                    GameObject textObj = new GameObject("Text_TMP");
                    textObj.transform.SetParent(cardObj.transform, false);
                    TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
                    if (fontAsset != null) tmp.font = fontAsset;

                    tmp.text = $"<size=20><color=#38bdf8><b>{pin.title}</b></color></size>\n<size=13><color=#cbd5e1>{pin.role}</color></size>";
                    tmp.color = Color.white;
                    tmp.fontSize = 15;
                    tmp.alignment = TextAlignmentOptions.MidlineLeft;
                    tmp.enableWordWrapping = false;
                    tmp.margin = new Vector4(12, 4, 8, 4);
                    tmp.raycastTarget = false;

                    RectTransform textRect = textObj.GetComponent<RectTransform>();
                    textRect.anchorMin = Vector2.zero;
                    textRect.anchorMax = Vector2.one;
                    textRect.offsetMin = Vector2.zero;
                    textRect.offsetMax = Vector2.zero;

                    // 4. Attach AnatomyCalloutPin so line dynamically tracks whenever dot or card is dragged in Scene view!
                    var pinComp = pinObj.AddComponent<ARAnatomy.UI.AnatomyCalloutPin>();
                    pinComp.anchorDot = dotObj.transform;
                    pinComp.badgeCard = cardObj.transform;
                    pinComp.lineRenderer = lr;
                    pinComp.isLeftColumn = pin.isLeft;
                }

                // 5. Ensure Back Button is cleanly placed in top-left
                GameObject backObj = GameObject.Find("Back");
                if (backObj != null)
                {
                    RectTransform backRect = backObj.GetComponent<RectTransform>();
                    if (backRect != null)
                    {
                        backRect.anchoredPosition = new Vector2(-1056f, 390f);
                    }
                }

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            if (!string.IsNullOrEmpty(currentScenePath))
            {
                EditorSceneManager.OpenScene(currentScenePath);
            }

            Debug.Log("<color=green>[AR Anatomy] Successfully calibrated all anatomical scenes! Cards are clean, ScrollArea is hidden, and nothing overlaps.</color>");
        }
    }
}
#endif
