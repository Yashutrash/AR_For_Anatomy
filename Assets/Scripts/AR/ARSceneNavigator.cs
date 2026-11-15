using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARAnatomy.AR
{
    /// <summary>
    /// Global coordinator between the 3D Anatomical Inspection Viewers
    /// and their corresponding Vuforia Markerless AR scenes.
    /// Provides 1-to-1 two-way mapping between each 3D viewer and its Vuforia AR scene.
    /// </summary>
    public static class ARSceneNavigator
    {
        public const string HOME_SCENE_NAME = "HomeScreen";

        // Active organ tracking
        public static string ActiveOrgan = "Skull";
        public static string ReturnSceneName = HOME_SCENE_NAME;

        // 3D Scene Name -> Vuforia Scene Name
        private static readonly Dictionary<string, string> sceneToARMap = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "Human_skull", "Vuforia_Skull" },
            { "Heart",       "Vuforia_Heart1" },
            { "Kidney",      "Vuforia_Kidney" },
            { "Lungs",       "Vuforia_Lung" },
            { "Brain",       "Vuforia_Brain" }
        };

        // Vuforia Scene Name -> 3D Scene Name
        private static readonly Dictionary<string, string> arToSceneMap = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "Vuforia_Skull",  "Human_skull" },
            { "Vuforia_Heart1", "Heart" },
            { "Vuforia_Kidney", "Kidney" },
            { "Vuforia_Lung",   "Lungs" },
            { "Vuforia_Brain",  "Brain" }
        };

        /// <summary>
        /// Gets the corresponding Vuforia AR scene name for any 3D organ scene.
        /// </summary>
        public static string GetARSceneName(string current3DScene)
        {
            if (sceneToARMap.TryGetValue(current3DScene, out string arScene))
            {
                return arScene;
            }

            // Fallback heuristics
            string lower = current3DScene.ToLower();
            if (lower.Contains("skull")) return "Vuforia_Skull";
            if (lower.Contains("heart")) return "Vuforia_Heart1";
            if (lower.Contains("kidney")) return "Vuforia_Kidney";
            if (lower.Contains("lung")) return "Vuforia_Lung";
            if (lower.Contains("brain")) return "Vuforia_Brain";

            return "Vuforia_Skull";
        }

        /// <summary>
        /// Gets the corresponding 3D inspection viewer scene name from a Vuforia AR scene.
        /// </summary>
        public static string Get3DSceneName(string currentARScene)
        {
            if (arToSceneMap.TryGetValue(currentARScene, out string scene3D))
            {
                return scene3D;
            }

            // Fallback heuristics
            string lower = currentARScene.ToLower();
            if (lower.Contains("skull")) return "Human_skull";
            if (lower.Contains("heart")) return "Heart";
            if (lower.Contains("kidney")) return "Kidney";
            if (lower.Contains("lung")) return "Lungs";
            if (lower.Contains("brain")) return "Brain";

            return HOME_SCENE_NAME;
        }

        /// <summary>
        /// Transitions from a 3D Inspection Viewer directly into its matching Vuforia AR scene.
        /// </summary>
        public static void LaunchARForCurrentScene(string current3DScene)
        {
            ActiveOrgan = current3DScene;
            ReturnSceneName = current3DScene;
            string targetAR = GetARSceneName(current3DScene);
            Debug.Log($"[ARSceneNavigator] Transitioning from 3D '{current3DScene}' to Vuforia AR '{targetAR}'");
            SceneManager.LoadScene(targetAR);
        }

        public static void LaunchAR(string organName, string fromSceneName)
        {
            ActiveOrgan = organName;
            ReturnSceneName = fromSceneName;
            LaunchARForCurrentScene(organName);
        }

        /// <summary>
        /// Returns from a Vuforia AR scene back into its matching 3D Inspection Viewer.
        /// </summary>
        public static void ReturnTo3DViewer(string currentARScene)
        {
            string target3D = Get3DSceneName(currentARScene);
            Debug.Log($"[ARSceneNavigator] Returning from Vuforia AR '{currentARScene}' to 3D '{target3D}'");
            SceneManager.LoadScene(target3D);
        }

        public static void ReturnFromAR()
        {
            string activeScene = SceneManager.GetActiveScene().name;
            ReturnTo3DViewer(activeScene);
        }
    }
}
