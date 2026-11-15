using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ARAnatomy.UI
{
    /// <summary>
    /// Sleek, modern dark-glass modal popup for features or models that are "Coming Soon".
    /// Features smooth scale & fade animation, backdrop blur dismiss, and clean typography.
    /// </summary>
    public class ComingSoonModal : MonoBehaviour
    {
        [Header("UI Elements")]
        public GameObject modalRoot;
        public RectTransform modalDialog;
        public CanvasGroup canvasGroup;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI badgeText;
        public TextMeshProUGUI messageText;
        public Button closeButton;
        public Button backdropButton;

        private Coroutine animRoutine;

        private void Awake()
        {
            if (modalRoot == null) modalRoot = gameObject;
            if (canvasGroup == null) canvasGroup = modalRoot.GetComponent<CanvasGroup>();
            if (modalDialog == null && modalRoot.transform.childCount > 0)
            {
                modalDialog = modalRoot.transform.GetChild(0).GetComponent<RectTransform>();
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(Close);
            }

            if (backdropButton != null)
            {
                backdropButton.onClick.RemoveAllListeners();
                backdropButton.onClick.AddListener(Close);
            }
        }

        /// <summary>
        /// Displays the Coming Soon popup with a smooth punchy open animation.
        /// </summary>
        public void Show(string title = "Human Eye", string message = "The interactive 3D anatomical model and optical simulations are currently under development.\n\nStay tuned for the upcoming update!", string badge = "COMING SOON")
        {
            if (titleText != null) titleText.text = title;
            if (messageText != null) messageText.text = message;
            if (badgeText != null) badgeText.text = badge;

            if (modalRoot != null) modalRoot.SetActive(true);

            if (animRoutine != null) StopCoroutine(animRoutine);
            animRoutine = StartCoroutine(AnimateOpen());
        }

        /// <summary>
        /// Closes the popup with a smooth exit animation.
        /// </summary>
        public void Close()
        {
            if (animRoutine != null) StopCoroutine(animRoutine);
            animRoutine = StartCoroutine(AnimateClose());
        }

        private IEnumerator AnimateOpen()
        {
            float elapsed = 0f;
            float duration = 0.22f;

            Vector3 startScale = new Vector3(0.82f, 0.82f, 1f);
            Vector3 targetScale = Vector3.one;

            if (modalDialog != null) modalDialog.localScale = startScale;
            if (canvasGroup != null) canvasGroup.alpha = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                // Overshoot bounce curve for a snappy premium feel
                float scaleT = Mathf.Sin(t * Mathf.PI * 0.5f);
                if (modalDialog != null) modalDialog.localScale = Vector3.LerpUnclamped(startScale, targetScale, scaleT);
                if (canvasGroup != null) canvasGroup.alpha = Mathf.Lerp(0f, 1f, t * 1.5f);

                yield return null;
            }

            if (modalDialog != null) modalDialog.localScale = targetScale;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
        }

        private IEnumerator AnimateClose()
        {
            float elapsed = 0f;
            float duration = 0.16f;

            Vector3 startScale = modalDialog != null ? modalDialog.localScale : Vector3.one;
            Vector3 targetScale = new Vector3(0.85f, 0.85f, 1f);

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                if (modalDialog != null) modalDialog.localScale = Vector3.Lerp(startScale, targetScale, t);
                if (canvasGroup != null) canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

                yield return null;
            }

            if (modalRoot != null) modalRoot.SetActive(false);
        }
    }
}
