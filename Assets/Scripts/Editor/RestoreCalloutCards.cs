#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace ARAnatomy.Editor
{
    [InitializeOnLoad]
    public class RestoreCalloutCards : MonoBehaviour
    {
        [InitializeOnLoadMethod]
        private static void AutoRun()
        {
            EditorApplication.delayCall += () =>
            {
                if (!SessionState.GetBool("RestoreCalloutCards_Done", false))
                {
                    SessionState.SetBool("RestoreCalloutCards_Done", true);
                    RestoreCards();
                }
            };
        }

        [MenuItem("AR Anatomy/Restore Clean Anatomical Cards (Skull & Kidney)")]
        public static void RestoreCards()
        {
            string currentScenePath = EditorSceneManager.GetActiveScene().path;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            TMP_FontAsset fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/Roboto-Bold SDF");
            if (fontAsset == null) fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            Shader unlitShader = Shader.Find("Sprites/Default");
            if (unlitShader == null) unlitShader = Shader.Find("Unlit/Color");
            Material dotMat = new Material(unlitShader);
            dotMat.color = new Color(0.22f, 0.74f, 0.97f, 1f); // #38bdf8 cyan

            var organLabels = new Dictionary<string, (string modelName, (string title, string role, bool isLeft, float yRatio)[] pins)>()
            {
                {
                    "Human_skull",
                    (
                        "Human_Skull",
                        new (string, string, bool, float)[]
                        {
                            ("Frontal Bone", "Forehead & supraorbital rim", true, 0.75f),
                            ("Mandible (Jaw)", "Movable TMJ joint for speech", true, 0.25f),
                            ("Parietal Bone", "Superior cranial vault", false, 0.75f),
                            ("Zygomatic Arch", "Cheekbone & eye orbit", false, 0.35f),
                        }
                    )
                },
                {
                    "Kidney",
                    (
                        "Human_Kidney",
                        new (string, string, bool, float)[]
                        {
                            ("Renal Cortex", "Plasma ultrafiltration layer", true, 0.80f),
                            ("Renal Vein", "Returns purified blood to IVC", true, 0.35f),
                            ("Renal Artery", "High pressure arterial blood", false, 0.75f),
                            ("Ureter", "Transports urine to bladder", false, 0.25f),
                        }
                    )
                }
            };

            foreach (var kvp in organLabels)
            {
                string scenePath = $"Assets/Scenes/Body_Parts/{kvp.Key}.unity";
                if (!System.IO.File.Exists(scenePath)) continue;

                var scene = EditorSceneManager.OpenScene(scenePath);

                // Hide the old large white ScrollArea so it doesn't block the cards!
                GameObject scrollArea = GameObject.Find("ScrollArea");
                if (scrollArea != null)
                {
                    scrollArea.SetActive(false);
                    EditorUtility.SetDirty(scrollArea);
                }

                // Remove existing pins container if any
                GameObject oldPins = GameObject.Find("Callout_Pins_Root");
                if (oldPins != null) Object.DestroyImmediate(oldPins);

                // Locate Model and Calculate True World Bounds
                GameObject modelObj = GameObject.Find(kvp.Value.modelName);
                if (modelObj == null)
                {
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        if (root.name.Contains(kvp.Key) || root.name.Contains("Skull") || root.name.Contains("Kidney"))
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

                // Create clean World-Space Root
                GameObject pinsRoot = new GameObject("Callout_Pins_Root");
                pinsRoot.transform.position = Vector3.zero;
                pinsRoot.transform.rotation = Quaternion.identity;
                pinsRoot.transform.localScale = Vector3.one;

                float sideMargin = Mathf.Max(extents.x * 0.45f, 0.16f);
                float leftCardX = bounds.min.x - sideMargin;
                float rightCardX = bounds.max.x + sideMargin;

                foreach (var pin in kvp.Value.pins)
                {
                    string safeName = pin.title.Replace(" ", "_").Replace("(", "").Replace(")", "");
                    GameObject pinObj = new GameObject($"Pin_{safeName}");
                    pinObj.transform.SetParent(pinsRoot.transform, false);

                    float yPos = Mathf.Lerp(bounds.min.y + extents.y * 0.15f, bounds.max.y - extents.y * 0.15f, pin.yRatio);
                    float surfaceX = pin.isLeft ? (center.x - extents.x * 0.72f) : (center.x + extents.x * 0.72f);
                    float surfaceZ = center.z + extents.z * 0.25f;
                    Vector3 worldAnchor = new Vector3(surfaceX, yPos, surfaceZ);

                    float cardX = pin.isLeft ? leftCardX : rightCardX;
                    Vector3 worldCard = new Vector3(cardX, yPos, center.z);

                    // 1. LineRenderer (Leader Line)
                    LineRenderer lr = pinObj.AddComponent<LineRenderer>();
                    lr.useWorldSpace = true;
                    lr.startWidth = 0.0016f;
                    lr.endWidth = 0.0010f;
                    lr.positionCount = 2;
                    lr.SetPosition(0, worldAnchor);
                    lr.SetPosition(1, worldCard);
                    lr.material = dotMat;

                    // 2. Glowing Anchor Dot
                    GameObject dotObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    dotObj.name = "Anchor_Dot";
                    dotObj.transform.SetParent(pinObj.transform, false);
                    dotObj.transform.position = worldAnchor;
                    dotObj.transform.localScale = new Vector3(0.012f, 0.012f, 0.012f);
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

                    // Attach 360 Billboard
                    var bb = cardObj.AddComponent<ARAnatomy.UI.Billboard360>();
                    bb.alignmentAxis = ARAnatomy.UI.Billboard360.BillboardAxis.CameraAligned;

                    // Background Pill
                    GameObject bgObj = new GameObject("Card_BG");
                    bgObj.transform.SetParent(cardObj.transform, false);
                    Image bg = bgObj.AddComponent<Image>();
                    bg.color = new Color(0.05f, 0.08f, 0.15f, 0.92f); // #0d1527 dark navy glass
                    bg.raycastTarget = false;
                    RectTransform bgRect = bgObj.GetComponent<RectTransform>();
                    bgRect.anchorMin = Vector2.zero;
                    bgRect.anchorMax = Vector2.one;
                    bgRect.offsetMin = Vector2.zero;
                    bgRect.offsetMax = Vector2.zero;

                    // Left Cyan Indicator Bar
                    GameObject barObj = new GameObject("Indicator_Bar");
                    barObj.transform.SetParent(cardObj.transform, false);
                    Image barImg = barObj.AddComponent<Image>();
                    barImg.color = new Color(0.22f, 0.74f, 0.97f, 1f); // #38bdf8 cyan
                    barImg.raycastTarget = false;
                    RectTransform barRect = barObj.GetComponent<RectTransform>();
                    barRect.anchorMin = new Vector2(0f, 0f);
                    barRect.anchorMax = new Vector2(0f, 1f);
                    barRect.pivot = new Vector2(0f, 0.5f);
                    barRect.sizeDelta = new Vector2(4f, 0f);
                    barRect.anchoredPosition = Vector2.zero;

                    // Text Content (Title + Subtitle)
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
                }

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            if (!string.IsNullOrEmpty(currentScenePath))
            {
                EditorSceneManager.OpenScene(currentScenePath);
            }

            Debug.Log("<color=green>[AR Anatomy] Successfully restored clean callout cards for Skull and Kidney, and hid the overlapping ScrollArea!</color>");
        }
    }
}
#endif
