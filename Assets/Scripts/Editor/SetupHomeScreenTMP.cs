#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace ARAnatomy.Editor
{
    public class SetupHomeScreenTMP : MonoBehaviour
    {
        [MenuItem("AR Anatomy/Upgrade UI to TextMeshPro")]
        public static void UpgradeUI()
        {
            string homeScenePath = "Assets/Scenes/HomeScreen.unity";
            var activeScene = EditorSceneManager.GetActiveScene();
            if (activeScene.path != homeScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                activeScene = EditorSceneManager.OpenScene(homeScenePath);
            }

            // 1. Configure Canvas Scaler
            Canvas canvas = Object.FindAnyObjectByType<Canvas>();
            if (canvas != null)
            {
                CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(2960, 1440);
                    scaler.matchWidthOrHeight = 0.5f;
                    EditorUtility.SetDirty(scaler);
                }
            }

            // 2. Configure Background
            GameObject bgObj = GameObject.Find("Background");
            if (bgObj != null)
            {
                RectTransform bgRect = bgObj.GetComponent<RectTransform>();
                if (bgRect != null)
                {
                    bgRect.localScale = Vector3.one;
                    bgRect.anchorMin = Vector2.zero;
                    bgRect.anchorMax = Vector2.one;
                    bgRect.offsetMin = Vector2.zero;
                    bgRect.offsetMax = Vector2.zero;
                    EditorUtility.SetDirty(bgRect);
                }
            }

            // 3. Find Font Asset
            TMP_FontAsset fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/Roboto-Bold SDF");
            if (fontAsset == null)
            {
                fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }

            // 4. Upgrade Heading
            GameObject headingObj = GameObject.Find("Heading");
            if (headingObj != null)
            {
                Image img = headingObj.GetComponent<Image>();
                if (img != null) Object.DestroyImmediate(img);

                TextMeshProUGUI tmp = headingObj.GetComponent<TextMeshProUGUI>();
                if (tmp == null) tmp = headingObj.AddComponent<TextMeshProUGUI>();

                if (fontAsset != null) tmp.font = fontAsset;
                tmp.text = "<size=36><color=#38bdf8>•  INTERACTIVE 3D & AR REFERENCE ATLAS</color></size>\n<size=72><b>Welcome to Anatomy On-the-Go</b></size>";
                tmp.color = Color.white;
                tmp.alignment = TextAlignmentOptions.TopLeft;
                tmp.enableWordWrapping = false;
                tmp.raycastTarget = false;

                RectTransform rect = headingObj.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(100, -80);
                rect.sizeDelta = new Vector2(1400, 160);

                EditorUtility.SetDirty(headingObj);
            }

            // 5. Upgrade Sub-heading
            GameObject subHeadingObj = GameObject.Find("Sub-heading");
            if (subHeadingObj != null)
            {
                Image img = subHeadingObj.GetComponent<Image>();
                if (img != null) Object.DestroyImmediate(img);

                TextMeshProUGUI tmp = subHeadingObj.GetComponent<TextMeshProUGUI>();
                if (tmp == null) tmp = subHeadingObj.AddComponent<TextMeshProUGUI>();

                if (fontAsset != null) tmp.font = fontAsset;
                tmp.text = "Interactive 3D visualization and AR exploration of the human body";
                tmp.fontSize = 28;
                tmp.color = new Color(0.68f, 0.78f, 0.90f, 1f);
                tmp.alignment = TextAlignmentOptions.TopLeft;
                tmp.enableWordWrapping = false;
                tmp.raycastTarget = false;

                RectTransform rect = subHeadingObj.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(100, -250);
                rect.sizeDelta = new Vector2(1400, 60);

                EditorUtility.SetDirty(subHeadingObj);
            }

            // 6. Connect Eye Button OnClick
            GameObject eyeCard = GameObject.Find("Digestive");
            if (eyeCard == null) eyeCard = GameObject.Find("Human_Eye");
            if (eyeCard != null)
            {
                Button eyeBtn = eyeCard.GetComponent<Button>();
                if (eyeBtn == null) eyeBtn = eyeCard.AddComponent<Button>();

                GameObject handler = GameObject.Find("ButtonHandler");
                if (handler != null)
                {
                    SceneController sc = handler.GetComponent<SceneController>();
                    if (sc != null)
                    {
                        UnityEditor.Events.UnityEventTools.RemovePersistentListener(eyeBtn.onClick, 0);
                        UnityEditor.Events.UnityEventTools.AddStringPersistentListener(eyeBtn.onClick, sc.SwitchScenes, "Eye");
                    }
                }
                EditorUtility.SetDirty(eyeBtn);
            }

            // 7. Upgrade Card Buttons with Auto-fitting TextMeshPro
            var cardTitles = new System.Collections.Generic.Dictionary<string, (string title, string subtitle)>()
            {
                { "Human_skull", ("Human Skull", "Cranial Skeletal Structure") },
                { "Regions_of_brain", ("Brain Regions", "Neuroanatomy & Cortex") },
                { "Gastro_tract", ("Digestive System", "Gastrointestinal Tract") },
                { "Digestive_system", ("Digestive System", "Gastrointestinal Tract") },
                { "Digestive_System", ("Digestive System", "Gastrointestinal Tract") },
                { "Kidney", ("Human Kidneys", "Renal Filtration System") },
                { "Lungs", ("Human Lungs", "Pulmonary Gas Exchange") },
                { "Digestive", ("Human Eye", "Visual & Optical Sensory") },
                { "Human_Eye", ("Human Eye", "Visual & Optical Sensory") },
                { "Eye", ("Human Eye", "Visual & Optical Sensory") },
            };

            foreach (var kvp in cardTitles)
            {
                GameObject cardObj = GameObject.Find(kvp.Key);
                if (cardObj == null) continue;

                // Title Text
                Transform titleT = cardObj.transform.Find("TMP_Title");
                GameObject titleObj = titleT != null ? titleT.gameObject : new GameObject("TMP_Title");
                titleObj.transform.SetParent(cardObj.transform, false);

                TextMeshProUGUI titleTMP = titleObj.GetComponent<TextMeshProUGUI>();
                if (titleTMP == null) titleTMP = titleObj.AddComponent<TextMeshProUGUI>();

                if (fontAsset != null) titleTMP.font = fontAsset;
                titleTMP.text = $"<b>{kvp.Value.title}</b>";
                titleTMP.enableAutoSizing = true;
                titleTMP.fontSizeMin = 6f;
                titleTMP.fontSizeMax = 9.5f;
                titleTMP.color = Color.white;
                titleTMP.alignment = TextAlignmentOptions.Center;
                titleTMP.enableWordWrapping = false;
                titleTMP.margin = new Vector4(3, 0, 3, 0);
                titleTMP.raycastTarget = false;

                RectTransform titleRect = titleObj.GetComponent<RectTransform>();
                titleRect.anchorMin = new Vector2(0.05f, 0.15f);
                titleRect.anchorMax = new Vector2(0.95f, 0.32f);
                titleRect.pivot = new Vector2(0.5f, 0.5f);
                titleRect.offsetMin = Vector2.zero;
                titleRect.offsetMax = Vector2.zero;

                // Subtitle Text
                Transform subT = cardObj.transform.Find("TMP_Subtitle");
                GameObject subObj = subT != null ? subT.gameObject : new GameObject("TMP_Subtitle");
                subObj.transform.SetParent(cardObj.transform, false);

                TextMeshProUGUI subTMP = subObj.GetComponent<TextMeshProUGUI>();
                if (subTMP == null) subTMP = subObj.AddComponent<TextMeshProUGUI>();

                if (fontAsset != null) subTMP.font = fontAsset;
                subTMP.text = kvp.Value.subtitle;
                subTMP.enableAutoSizing = true;
                subTMP.fontSizeMin = 4.5f;
                subTMP.fontSizeMax = 6.2f;
                subTMP.color = new Color(0.22f, 0.74f, 0.97f, 1f); // #38bdf8 neon cyan
                subTMP.alignment = TextAlignmentOptions.Center;
                subTMP.enableWordWrapping = false;
                subTMP.margin = new Vector4(2, 0, 2, 0);
                subTMP.raycastTarget = false;

                RectTransform subRect = subObj.GetComponent<RectTransform>();
                subRect.anchorMin = new Vector2(0.05f, 0.04f);
                subRect.anchorMax = new Vector2(0.95f, 0.15f);
                subRect.pivot = new Vector2(0.5f, 0.5f);
                subRect.offsetMin = Vector2.zero;
                subRect.offsetMax = Vector2.zero;

                EditorUtility.SetDirty(cardObj);
            }

            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
            Debug.Log("[AR Anatomy] Successfully updated HomeScreen UI to TextMeshPro!");
        }

        [MenuItem("AR Anatomy/Setup Eye and Heart Models")]
        public static void SetupEyeAndHeart()
        {
            string currentScenePath = EditorSceneManager.GetActiveScene().path;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // --- 0. Setup Lungs Prefab & Scene ---
            string lungsScenePath = "Assets/Scenes/Body_Parts/Lungs.unity";
            if (System.IO.File.Exists(lungsScenePath))
            {
                var lungsScene = EditorSceneManager.OpenScene(lungsScenePath);
                var existingLungs = GameObject.Find("Human_Lungs_Model");
                if (existingLungs != null) Object.DestroyImmediate(existingLungs);

                GameObject lungsFBX = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Import/realistic-human-lungs/source/Lungs With Texture.fbx");
                Material mat1 = AssetDatabase.LoadAssetAtPath<Material>("Assets/Import/realistic-human-lungs/materials/thairoid01_lungh_part01.mat");
                Material mat2 = AssetDatabase.LoadAssetAtPath<Material>("Assets/Import/realistic-human-lungs/materials/thairoid01_lungh_part02.mat");

                if (lungsFBX != null)
                {
                    GameObject lungsInstance = PrefabUtility.InstantiatePrefab(lungsFBX) as GameObject;
                    if (lungsInstance != null)
                    {
                        lungsInstance.name = "Human_Lungs_Model";
                        lungsInstance.transform.position = new Vector3(0, -0.2f, 1.5f);
                        lungsInstance.transform.rotation = Quaternion.Euler(0, 180, 0);
                        lungsInstance.transform.localScale = new Vector3(1f, 1f, 1f);

                        Renderer[] rends = lungsInstance.GetComponentsInChildren<Renderer>();
                        if (rends.Length >= 2 && mat1 != null && mat2 != null)
                        {
                            rends[0].material = mat1;
                            rends[1].material = mat2;
                        }
                        else if (mat1 != null)
                        {
                            foreach (var r in rends) r.material = mat1;
                        }

                        foreach (var rend in rends)
                        {
                            if (rend.GetComponent<Collider>() == null)
                            {
                                MeshCollider mc = rend.gameObject.AddComponent<MeshCollider>();
                                mc.convex = true;
                            }
                        }

                        RotateAndZoom_3 rz = lungsInstance.AddComponent<RotateAndZoom_3>();
                        rz.targetObject = lungsInstance;
                        rz.rotateSpeed = 10f;
                        rz.zoomSpeed = 5f;

                        var data = lungsInstance.AddComponent<AnatomyPartData>();
                        data.partName = "Human Lungs & Tracheobronchial Tree";
                        data.systemCategory = "Respiratory System";
                        data.primaryFunction = "Pulmonary gas exchange (oxygen uptake and CO2 elimination) via 300 million alveoli.";
                        data.clinicalSignificance = "Pneumonia, COPD, Asthma, Pulmonary Embolism, Pleural Effusion.";

                        // Save as reusable Prefab
                        PrefabUtility.SaveAsPrefabAsset(lungsInstance, "Assets/Import/realistic-human-lungs/Human_Lungs.prefab");
                    }
                }

                GameObject lungsText = GameObject.Find("Text (TMP)");
                if (lungsText != null)
                {
                    TextMeshProUGUI tmp = lungsText.GetComponent<TextMeshProUGUI>();
                    if (tmp != null)
                    {
                        tmp.text = "<b>Human Lungs & Respiratory System</b>\n\nThe lungs are essential organs of respiration situated within the thoracic cavity flanking the mediastinum. Their primary function is gas exchange: oxygen from atmospheric air diffuses into the pulmonary capillaries across the thin alveolar-capillary barrier, while metabolic carbon dioxide diffuses from blood into alveolar spaces for expiration.";
                    }
                }

                EditorSceneManager.MarkSceneDirty(lungsScene);
                EditorSceneManager.SaveScene(lungsScene);
            }

            // --- 1. Setup Eye Prefab & Scene ---
            string eyeScenePath = "Assets/Scenes/Body_Parts/Eye.unity";
            var eyeScene = EditorSceneManager.OpenScene(eyeScenePath);

            var oldEye = GameObject.Find("Lungs With Texture");
            if (oldEye != null) Object.DestroyImmediate(oldEye);
            var oldEyeModel = GameObject.Find("Human_Eye_Model");
            if (oldEyeModel != null) Object.DestroyImmediate(oldEyeModel);

            GameObject eyePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Import/human-eye/source/Sketchfab/Eye/FBX/Lowpoly.fbx");
            Material eyeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Import/human-eye/materials/Eye_Mat.mat");

            if (eyePrefab != null)
            {
                GameObject eyeInstance = PrefabUtility.InstantiatePrefab(eyePrefab) as GameObject;
                if (eyeInstance != null)
                {
                    eyeInstance.name = "Human_Eye_Model";
                    eyeInstance.transform.position = new Vector3(0, -0.1f, 1.3f);
                    eyeInstance.transform.rotation = Quaternion.Euler(0, 180, 0);
                    eyeInstance.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);

                    if (eyeMat != null)
                    {
                        foreach (var rend in eyeInstance.GetComponentsInChildren<Renderer>())
                        {
                            rend.material = eyeMat;
                            if (rend.GetComponent<Collider>() == null)
                            {
                                MeshCollider mc = rend.gameObject.AddComponent<MeshCollider>();
                                mc.convex = true;
                            }
                        }
                    }

                    RotateAndZoom_3 rz = eyeInstance.AddComponent<RotateAndZoom_3>();
                    rz.targetObject = eyeInstance;
                    rz.rotateSpeed = 10f;
                    rz.zoomSpeed = 5f;

                    var data = eyeInstance.AddComponent<AnatomyPartData>();
                    data.partName = "Human Eye & Optical Apparatus";
                    data.systemCategory = "Sensory / Nervous System";
                    data.primaryFunction = "Focuses light onto the neural retina and converts visual photons into nerve impulses.";
                    data.clinicalSignificance = "Cataracts, Glaucoma, Macular Degeneration, Retinal Detachment, Diabetic Retinopathy.";

                    // Save as reusable Prefab
                    PrefabUtility.SaveAsPrefabAsset(eyeInstance, "Assets/Import/human-eye/Human_Eye.prefab");
                }
            }

            // Update Text in Eye Scene
            GameObject eyeTextObj = GameObject.Find("Text (TMP)");
            if (eyeTextObj != null)
            {
                TextMeshProUGUI tmp = eyeTextObj.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = "<b>Human Eye & Visual Pathway</b>\n\nThe eye is a specialized sensory organ responsible for vision. Light passes through the cornea and pupil, focused by the crystalline lens onto the retina. Photoreceptors (rods and cones) convert light energy into neurochemical signals transmitted through the optic nerve (CN II) to the visual cortex.";
                }
            }

            EditorSceneManager.MarkSceneDirty(eyeScene);
            EditorSceneManager.SaveScene(eyeScene);

            // --- 2. Setup Heart Prefab & Scene ---
            string heartScenePath = "Assets/Scenes/Body_Parts/Heart.unity";
            var heartScene = EditorSceneManager.OpenScene(heartScenePath);

            var oldHeart = GameObject.Find("Lungs With Texture");
            if (oldHeart != null) Object.DestroyImmediate(oldHeart);
            var oldHeartModel = GameObject.Find("Human_Heart_Model");
            if (oldHeartModel != null) Object.DestroyImmediate(oldHeartModel);

            GameObject heartPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Import/realistic-human-heart/source/Heart.fbx");
            Material heartMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Import/realistic-human-heart/materials/Heart_Mat.mat");

            if (heartPrefab != null)
            {
                GameObject heartInstance = PrefabUtility.InstantiatePrefab(heartPrefab) as GameObject;
                if (heartInstance != null)
                {
                    heartInstance.name = "Human_Heart_Model";
                    heartInstance.transform.position = new Vector3(0, -0.2f, 1.4f);
                    heartInstance.transform.rotation = Quaternion.Euler(-90, 0, 0);
                    heartInstance.transform.localScale = new Vector3(0.015f, 0.015f, 0.015f);

                    if (heartMat != null)
                    {
                        foreach (var rend in heartInstance.GetComponentsInChildren<Renderer>())
                        {
                            rend.material = heartMat;
                            if (rend.GetComponent<Collider>() == null)
                            {
                                MeshCollider mc = rend.gameObject.AddComponent<MeshCollider>();
                                mc.convex = true;
                            }
                        }
                    }

                    RotateAndZoom_3 rz = heartInstance.AddComponent<RotateAndZoom_3>();
                    rz.targetObject = heartInstance;
                    rz.rotateSpeed = 10f;
                    rz.zoomSpeed = 5f;

                    var data = heartInstance.AddComponent<AnatomyPartData>();
                    data.partName = "Human Heart & Myocardium";
                    data.systemCategory = "Cardiovascular System";
                    data.primaryFunction = "Pumps deoxygenated blood to pulmonary circulation and oxygenated blood throughout systemic arterial tree.";
                    data.clinicalSignificance = "Myocardial Infarction, Heart Failure, Arrhythmias, Coronary Artery Disease, Valvular Stenosis.";

                    // Save as reusable Prefab
                    PrefabUtility.SaveAsPrefabAsset(heartInstance, "Assets/Import/realistic-human-heart/Human_Heart.prefab");
                }
            }

            // Update Text in Heart Scene
            GameObject heartTextObj = GameObject.Find("Text (TMP)");
            if (heartTextObj != null)
            {
                TextMeshProUGUI tmp = heartTextObj.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = "<b>Human Heart & Cardiovascular System</b>\n\nThe heart is a muscular organ that pumps oxygenated blood and essential nutrients throughout the systemic circulation while transporting deoxygenated blood to the lungs for gas exchange. It comprises four functional chambers: the right and left atria and ventricles, regulated by the cardiac conduction system.";
                }
            }

            EditorSceneManager.MarkSceneDirty(heartScene);
            EditorSceneManager.SaveScene(heartScene);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Return to previous scene or Heart
            if (!string.IsNullOrEmpty(currentScenePath))
            {
                EditorSceneManager.OpenScene(currentScenePath);
            }
            else
            {
                EditorSceneManager.OpenScene("Assets/Scenes/Body_Parts/Heart.unity");
            }

            Debug.Log("[AR Anatomy] Successfully configured Eye, Heart, and Lungs prefabs, materials, colliders, and scenes!");
        }

        [MenuItem("AR Anatomy/Add Organ Animations (Heartbeat, Breathing, Eye)")]
        public static void SetupOrganAnimations()
        {
            string currentScenePath = EditorSceneManager.GetActiveScene().path;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // 1. Heart Animation
            string heartScenePath = "Assets/Scenes/Body_Parts/Heart.unity";
            if (System.IO.File.Exists(heartScenePath))
            {
                var scene = EditorSceneManager.OpenScene(heartScenePath);
                var heartObj = GameObject.Find("Human_Heart_Model");
                if (heartObj == null) heartObj = GameObject.Find("Human_Heart");
                if (heartObj != null)
                {
                    var anim = heartObj.GetComponent<ARAnatomy.AnatomyAnimation.HeartBeatAnimator>();
                    if (anim == null) anim = heartObj.AddComponent<ARAnatomy.AnatomyAnimation.HeartBeatAnimator>();
                    anim.beatsPerMinute = 72f;
                    anim.pulseIntensity = 0.08f;
                    anim.enableCardiacTorsion = true;
                    anim.torsionAngle = 3.5f;
                    anim.isPumping = true;
                    EditorUtility.SetDirty(heartObj);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            // 2. Lungs Animation
            string lungsScenePath = "Assets/Scenes/Body_Parts/Lungs.unity";
            if (System.IO.File.Exists(lungsScenePath))
            {
                var scene = EditorSceneManager.OpenScene(lungsScenePath);
                var lungsObj = GameObject.Find("Human_Lungs_Model");
                if (lungsObj == null) lungsObj = GameObject.Find("Human_Lungs");
                if (lungsObj != null)
                {
                    var anim = lungsObj.GetComponent<ARAnatomy.AnatomyAnimation.LungsBreathingAnimator>();
                    if (anim == null) anim = lungsObj.AddComponent<ARAnatomy.AnatomyAnimation.LungsBreathingAnimator>();
                    anim.breathsPerMinute = 15f;
                    anim.expansionAmplitude = 0.085f;
                    anim.isBreathing = true;
                    EditorUtility.SetDirty(lungsObj);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            // 3. Eye Animation
            string eyeScenePath = "Assets/Scenes/Body_Parts/Eye.unity";
            if (System.IO.File.Exists(eyeScenePath))
            {
                var scene = EditorSceneManager.OpenScene(eyeScenePath);
                var eyeObj = GameObject.Find("Human_Eye_Model");
                if (eyeObj == null) eyeObj = GameObject.Find("Human_Eye");
                if (eyeObj != null)
                {
                    var anim = eyeObj.GetComponent<ARAnatomy.AnatomyAnimation.EyeMovementAnimator>();
                    if (anim == null) anim = eyeObj.AddComponent<ARAnatomy.AnatomyAnimation.EyeMovementAnimator>();
                    anim.maxHorizontalAngle = 14f;
                    anim.maxVerticalAngle = 10f;
                    anim.turnSpeed = 8f;
                    anim.isTracking = true;
                    EditorUtility.SetDirty(eyeObj);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            // 4. Brain Neural Pulsation
            string brainScenePath = "Assets/Scenes/Body_Parts/Brain.unity";
            if (System.IO.File.Exists(brainScenePath))
            {
                var scene = EditorSceneManager.OpenScene(brainScenePath);
                var brainObj = GameObject.Find("Regions_of_the_brain");
                if (brainObj != null)
                {
                    var anim = brainObj.GetComponent<ARAnatomy.AnatomyAnimation.OrganPulseAnimator>();
                    if (anim == null) anim = brainObj.AddComponent<ARAnatomy.AnatomyAnimation.OrganPulseAnimator>();
                    anim.organType = ARAnatomy.AnatomyAnimation.OrganAnimationType.BrainNeuralWave;
                    anim.frequency = 0.65f;
                    anim.amplitude = 0.025f;
                    anim.isPulsing = true;
                    EditorUtility.SetDirty(brainObj);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            // 5. Kidney Filtration Pulse
            string kidneyScenePath = "Assets/Scenes/Body_Parts/Kidney.unity";
            if (System.IO.File.Exists(kidneyScenePath))
            {
                var scene = EditorSceneManager.OpenScene(kidneyScenePath);
                var kidneyObj = GameObject.Find("Human_Kidney");
                if (kidneyObj != null)
                {
                    var anim = kidneyObj.GetComponent<ARAnatomy.AnatomyAnimation.OrganPulseAnimator>();
                    if (anim == null) anim = kidneyObj.AddComponent<ARAnatomy.AnatomyAnimation.OrganPulseAnimator>();
                    anim.organType = ARAnatomy.AnatomyAnimation.OrganAnimationType.KidneyFiltrationPulse;
                    anim.frequency = 1.0f;
                    anim.amplitude = 0.03f;
                    anim.isPulsing = true;
                    EditorUtility.SetDirty(kidneyObj);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            // 6. Skull Anatomical Showcase & Orbit
            string skullScenePath = "Assets/Scenes/Body_Parts/Human_skull.unity";
            if (System.IO.File.Exists(skullScenePath))
            {
                var scene = EditorSceneManager.OpenScene(skullScenePath);
                var skullObj = GameObject.Find("Human_Skull");
                if (skullObj != null)
                {
                    var anim = skullObj.GetComponent<ARAnatomy.AnatomyAnimation.SkullAnimator>();
                    if (anim == null) anim = skullObj.AddComponent<ARAnatomy.AnatomyAnimation.SkullAnimator>();
                    anim.animationMode = ARAnatomy.AnatomyAnimation.SkullAnimationMode.AnatomicalShowcase;
                    anim.hoverHeight = 0.025f;
                    anim.hoverSpeed = 1.2f;
                    anim.showcaseYawAngle = 8f;
                    EditorUtility.SetDirty(skullObj);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            // Return to current scene
            if (!string.IsNullOrEmpty(currentScenePath))
            {
                EditorSceneManager.OpenScene(currentScenePath);
            }

            Debug.Log("[AR Anatomy] Successfully attached physiological animations to Heart, Lungs, Eye, Brain, Kidney, and Skull!");
        }
    }
}
#endif
