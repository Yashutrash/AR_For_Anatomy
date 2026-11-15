using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("Optional Modals")]
    public ARAnatomy.UI.ComingSoonModal comingSoonModal;

    public void SwitchScenes(string sceneName)
    {
        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch
        {
            string fullPath = "Assets/Scenes/Body_Parts/" + sceneName + ".unity";
            SceneManager.LoadScene(fullPath);
        }
    }

    /// <summary>
    /// Displays the sleek Coming Soon modal popup for the Human Eye.
    /// </summary>
    public void ShowEyeComingSoon()
    {
        if (comingSoonModal == null)
        {
            comingSoonModal = FindObjectOfType<ARAnatomy.UI.ComingSoonModal>(true);
        }

        if (comingSoonModal != null)
        {
            comingSoonModal.Show(
                "Human Eye & Vision",
                "The interactive 3D anatomical eye model and optical pathway simulations are currently under development.\n\nComing soon in the next update!",
                "COMING SOON"
            );
        }
        else
        {
            Debug.Log("[AR Anatomy] Eye Coming Soon triggered.");
        }
    }
}
