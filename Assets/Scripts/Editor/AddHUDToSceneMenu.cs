using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using ARAnatomy.UI;

namespace ARAnatomy.Editor
{
    public static class AddHUDToSceneMenu
    {
        [MenuItem("Anatomy/Attach Anatomy HUD to Current Scene")]
        public static void AttachHUDToActiveScene()
        {
            var existingHUD = Object.FindObjectOfType<AnatomySceneHUD>();
            if (existingHUD != null)
            {
                Debug.Log($"[AnatomySceneHUD] Already present on GameObject: '{existingHUD.gameObject.name}'.");
                Selection.activeGameObject = existingHUD.gameObject;
                return;
            }

            GameObject hudGO = new GameObject("AnatomySceneHUD_Controller");
            hudGO.transform.SetParent(null);
            Undo.RegisterCreatedObjectUndo(hudGO, "Create AnatomySceneHUD_Controller");

            var hud = hudGO.AddComponent<AnatomySceneHUD>();
            hud.FindSceneReferences();
            hud.CacheAnimationComponents();

            Selection.activeGameObject = hudGO;
            Debug.Log("[AnatomySceneHUD] Successfully added AnatomySceneHUD to current scene!");
        }

        [MenuItem("Anatomy/Attach Anatomy HUD to ALL Body Part Scenes")]
        public static void AttachHUDToAllBodyPartScenes()
        {
            string[] scenePaths = new string[]
            {
                "Assets/Scenes/Body_Parts/Human_skull.unity",
                "Assets/Scenes/Body_Parts/Heart.unity",
                "Assets/Scenes/Body_Parts/Kidney.unity",
                "Assets/Scenes/Body_Parts/Lungs.unity",
                "Assets/Scenes/Body_Parts/Brain.unity",
                "Assets/Scenes/Body_Parts/Eye.unity"
            };

            string activeScenePath = EditorSceneManager.GetActiveScene().path;

            foreach (var path in scenePaths)
            {
                if (!System.IO.File.Exists(path)) continue;

                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                if (Object.FindObjectOfType<AnatomySceneHUD>() == null)
                {
                    GameObject hudGO = new GameObject("AnatomySceneHUD_Controller");
                    hudGO.transform.SetParent(null);
                    hudGO.AddComponent<AnatomySceneHUD>();
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[AnatomySceneHUD] Successfully attached HUD to '{scene.name}'.");
                }
            }

            if (!string.IsNullOrEmpty(activeScenePath) && System.IO.File.Exists(activeScenePath))
            {
                EditorSceneManager.OpenScene(activeScenePath, OpenSceneMode.Single);
            }

            Debug.Log("[AnatomySceneHUD] Finished verifying and attaching HUD to all body part scenes!");
        }
    }
}
