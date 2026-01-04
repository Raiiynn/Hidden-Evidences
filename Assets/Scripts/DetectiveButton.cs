using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// Attach ke button untuk mendapatkan hover effect bertema detective
/// Subtle dan elegan - tidak childish
/// </summary>
public class DetectiveButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Hover Settings")]
    public float hoverScale = 1.03f;
    public float hoverDuration = 0.15f;
    public Color hoverTint = new Color(1.1f, 1.1f, 1.1f, 1f);

    [Header("Click Settings")]
    public float clickScale = 0.95f;
    public float clickDuration = 0.08f;

    [Header("Optional Glow")]
    public Image glowImage; // Optional: assign untuk efek glow
    public float glowIntensity = 0.3f;

    private Vector3 originalScale;
    private Color originalColor;
    private Image buttonImage;
    private bool isHovered = false;

    void Start()
    {
        originalScale = transform.localScale;
        buttonImage = GetComponent<Image>();
        
        if (buttonImage != null)
        {
            originalColor = buttonImage.color;
        }

        if (glowImage != null)
        {
            var glowColor = glowImage.color;
            glowColor.a = 0f;
            glowImage.color = glowColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!GetComponent<Button>().interactable) return;

        isHovered = true;

        // Subtle scale up
        transform.DOScale(originalScale * hoverScale, hoverDuration)
            .SetEase(Ease.OutCubic);

        // Subtle brightness increase
        if (buttonImage != null)
        {
            buttonImage.DOColor(hoverTint, hoverDuration);
        }

        // Optional glow
        if (glowImage != null)
        {
            var glowColor = glowImage.color;
            glowColor.a = glowIntensity;
            glowImage.DOColor(glowColor, hoverDuration);
        }

        // Play hover SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayButtonHover();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        // Return to original
        transform.DOScale(originalScale, hoverDuration)
            .SetEase(Ease.OutCubic);

        if (buttonImage != null)
        {
            buttonImage.DOColor(originalColor, hoverDuration);
        }

        if (glowImage != null)
        {
            var glowColor = glowImage.color;
            glowColor.a = 0f;
            glowImage.DOColor(glowColor, hoverDuration);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!GetComponent<Button>().interactable) return;

        // Subtle press
        transform.DOScale(originalScale * clickScale, clickDuration)
            .SetEase(Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!GetComponent<Button>().interactable) return;

        // Return to hover state if still hovered
        float targetScale = isHovered ? hoverScale : 1f;
        transform.DOScale(originalScale * targetScale, clickDuration * 1.5f)
            .SetEase(Ease.OutCubic);
    }

    void OnDisable()
    {
        // Reset state when disabled
        transform.localScale = originalScale;
        if (buttonImage != null)
        {
            buttonImage.color = originalColor;
        }
    }
}
