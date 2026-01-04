using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

/// <summary>
/// Detective-themed UI animations - subtle, elegant, mysterious
/// Attach to UI elements for hover effects and transitions
/// </summary>
public class UIAnimator : MonoBehaviour
{
    public static UIAnimator Instance { get; private set; }

    [Header("Panel Transition Settings")]
    public float panelFadeDuration = 0.4f;
    public float panelSlideDuration = 0.5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ==================== PANEL ANIMATIONS ====================
    // Detective theme: Fade from shadows, subtle slide, no bouncy effects

    /// <summary>
    /// Panel muncul dengan fade dari gelap - seperti menyingkap misteri
    /// </summary>
    public void FadeInPanel(GameObject panel, float delay = 0f)
    {
        if (panel == null) return;

        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        panel.SetActive(true);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        DOTween.Sequence()
            .AppendInterval(delay)
            .Append(canvasGroup.DOFade(1f, panelFadeDuration).SetEase(Ease.InOutSine))
            .OnComplete(() => canvasGroup.interactable = true);
    }

    /// <summary>
    /// Panel menghilang dengan fade ke kegelapan
    /// </summary>
    public void FadeOutPanel(GameObject panel, System.Action onComplete = null)
    {
        if (panel == null) return;

        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        canvasGroup.interactable = false;

        canvasGroup.DOFade(0f, panelFadeDuration)
            .SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                panel.SetActive(false);
                canvasGroup.alpha = 1f;
                onComplete?.Invoke();
            });
    }

    /// <summary>
    /// Panel slide masuk dari bawah - seperti dokumen kasus yang muncul
    /// </summary>
    public void SlideInFromBottom(GameObject panel, float delay = 0f)
    {
        if (panel == null) return;

        RectTransform rect = panel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        panel.SetActive(true);
        Vector2 originalPos = rect.anchoredPosition;
        rect.anchoredPosition = new Vector2(originalPos.x, originalPos.y - 100f);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        DOTween.Sequence()
            .AppendInterval(delay)
            .Append(rect.DOAnchorPos(originalPos, panelSlideDuration).SetEase(Ease.OutCubic))
            .Join(canvasGroup.DOFade(1f, panelSlideDuration * 0.7f))
            .OnComplete(() => canvasGroup.interactable = true);
    }

    /// <summary>
    /// Panel muncul dengan efek "reveal" - scale dari tengah dengan subtle fade
    /// </summary>
    public void RevealPanel(GameObject panel, float delay = 0f)
    {
        if (panel == null) return;

        RectTransform rect = panel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        panel.SetActive(true);
        rect.localScale = new Vector3(0.95f, 0.95f, 1f);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        DOTween.Sequence()
            .AppendInterval(delay)
            .Append(rect.DOScale(Vector3.one, panelFadeDuration).SetEase(Ease.OutCubic))
            .Join(canvasGroup.DOFade(1f, panelFadeDuration))
            .OnComplete(() => canvasGroup.interactable = true);
    }

    /// <summary>
    /// Panel conclusion - dramatic reveal untuk hasil investigasi
    /// </summary>
    public void DramaticReveal(GameObject panel, float delay = 0f)
    {
        if (panel == null) return;

        RectTransform rect = panel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        panel.SetActive(true);
        rect.localScale = new Vector3(1.05f, 1.05f, 1f);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        // Dramatic pause then reveal
        DOTween.Sequence()
            .AppendInterval(delay + 0.3f) // Suspenseful pause
            .Append(canvasGroup.DOFade(1f, 0.6f).SetEase(Ease.InOutSine))
            .Join(rect.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutQuart))
            .OnComplete(() => canvasGroup.interactable = true);
    }

    // ==================== TEXT ANIMATIONS ====================

    /// <summary>
    /// Text reveal untuk pesan detective - muncul perlahan dari kegelapan
    /// </summary>
    public void RevealText(TextMeshProUGUI text, float duration = 0.5f)
    {
        if (text == null) return;

        text.alpha = 0f;
        text.DOFade(1f, duration).SetEase(Ease.InOutSine);
    }

    /// <summary>
    /// Typewriter effect yang lebih subtle
    /// </summary>
    public void TypewriterText(TextMeshProUGUI textComponent, string fullText, float charDelay = 0.03f, System.Action onComplete = null)
    {
        StartCoroutine(TypewriterCoroutine(textComponent, fullText, charDelay, onComplete));
    }

    System.Collections.IEnumerator TypewriterCoroutine(TextMeshProUGUI textComponent, string fullText, float charDelay, System.Action onComplete)
    {
        textComponent.text = "";
        foreach (char c in fullText)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(charDelay);
        }
        onComplete?.Invoke();
    }

    // ==================== BUTTON ANIMATIONS ====================

    /// <summary>
    /// Subtle hover effect - sedikit terang, tidak bouncy
    /// </summary>
    public void ButtonHoverEnter(Transform buttonTransform)
    {
        if (buttonTransform == null) return;

        // Subtle scale + brightness increase
        buttonTransform.DOScale(1.03f, 0.15f).SetEase(Ease.OutCubic);
        
        var image = buttonTransform.GetComponent<Image>();
        if (image != null)
        {
            image.DOColor(new Color(1.1f, 1.1f, 1.1f, 1f), 0.15f);
        }
    }

    /// <summary>
    /// Hover exit - kembali ke normal
    /// </summary>
    public void ButtonHoverExit(Transform buttonTransform)
    {
        if (buttonTransform == null) return;

        buttonTransform.DOScale(1f, 0.15f).SetEase(Ease.OutCubic);
        
        var image = buttonTransform.GetComponent<Image>();
        if (image != null)
        {
            image.DOColor(Color.white, 0.15f);
        }
    }

    /// <summary>
    /// Button click - subtle press effect
    /// </summary>
    public void ButtonClick(Transform buttonTransform)
    {
        if (buttonTransform == null) return;

        DOTween.Sequence()
            .Append(buttonTransform.DOScale(0.95f, 0.08f).SetEase(Ease.OutQuad))
            .Append(buttonTransform.DOScale(1f, 0.1f).SetEase(Ease.OutCubic));
    }

    // ==================== EVIDENCE/CLUE ANIMATIONS ====================

    /// <summary>
    /// Objek ditemukan - subtle glow effect, bukan bouncy
    /// </summary>
    public void ObjectFound(Transform objectTransform)
    {
        if (objectTransform == null) return;

        // Subtle pulse then fade
        DOTween.Sequence()
            .Append(objectTransform.DOScale(1.1f, 0.2f).SetEase(Ease.OutQuad))
            .Append(objectTransform.DOScale(1f, 0.15f).SetEase(Ease.InQuad))
            .AppendInterval(0.1f)
            .Append(objectTransform.DOScale(0f, 0.3f).SetEase(Ease.InCubic));
    }

    /// <summary>
    /// Objek salah - subtle shake, tidak berlebihan
    /// </summary>
    public void ObjectWrong(Transform objectTransform)
    {
        if (objectTransform == null) return;

        // Subtle horizontal shake
        objectTransform.DOShakePosition(0.25f, new Vector3(8f, 0f, 0f), 15, 0f, false, true)
            .SetEase(Ease.OutQuad);
    }

    // ==================== UTILITY ====================

    /// <summary>
    /// Flicker effect - seperti lampu berkedip di ruang investigasi
    /// </summary>
    public void FlickerElement(CanvasGroup canvasGroup, int flickerCount = 3)
    {
        if (canvasGroup == null) return;

        Sequence seq = DOTween.Sequence();
        for (int i = 0; i < flickerCount; i++)
        {
            seq.Append(canvasGroup.DOFade(0.3f, 0.05f));
            seq.Append(canvasGroup.DOFade(1f, 0.05f));
        }
    }

    /// <summary>
    /// Vignette pulse - untuk momen kritis
    /// </summary>
    public void PulseElement(Transform element, float intensity = 1.05f)
    {
        if (element == null) return;

        DOTween.Sequence()
            .Append(element.DOScale(intensity, 0.3f).SetEase(Ease.OutQuad))
            .Append(element.DOScale(1f, 0.3f).SetEase(Ease.InOutSine));
    }
}
