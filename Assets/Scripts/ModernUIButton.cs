using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class ModernUIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Scale Animation")]
    [SerializeField] private float pressedScaleRatio = 0.94f;
    [SerializeField] private float hoverScaleRatio = 1.03f;
    [SerializeField] private float animationSpeed = 16f;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private Coroutine scaleCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    private void OnEnable()
    {
        if (originalScale == Vector3.zero)
            originalScale = transform.localScale;
        transform.localScale = originalScale;
        targetScale = originalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        AnimateTo(originalScale * pressedScaleRatio);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        AnimateTo(originalScale);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Gentle hover scale on desktop/pointer
        AnimateTo(originalScale * hoverScaleRatio);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        AnimateTo(originalScale);
    }

    private void AnimateTo(Vector3 newTarget)
    {
        targetScale = newTarget;
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }
        scaleCoroutine = StartCoroutine(SmoothScaleRoutine());
    }

    private IEnumerator SmoothScaleRoutine()
    {
        while (Vector3.Distance(transform.localScale, targetScale) > 0.002f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animationSpeed);
            yield return null;
        }
        transform.localScale = targetScale;
        scaleCoroutine = null;
    }
}
