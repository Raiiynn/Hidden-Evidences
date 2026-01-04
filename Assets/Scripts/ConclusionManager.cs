using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using DG.Tweening;

public class ConclusionManager : MonoBehaviour
{
    [Header("Result Panel - Pilih Tersangka")]
    public GameObject resultPanel;
    public ConclusionData[] conclusions;
    public TextMeshProUGUI objectiveText;

    [Header("Confirmation Panel")]
    public GameObject confirmationPanel;
    public TextMeshProUGUI confirmationClueText;
    public TextMeshProUGUI suspectNameText;
    public Button confirmButton;
    public Button cancelButton;

    [Header("Conclusion Panel - Hasil Akhir")]
    public GameObject conclusionPanel;
    public TextMeshProUGUI conclusionTitleText;
    public TextMeshProUGUI conclusionText;
    public Button restartButton;
    public Button menuButton;
    public Image conclusionIcon; // Optional: icon for success/fail

    [Header("Detective Messages")]
    [TextArea(3, 5)]
    public string successTitle = "KASUS TERPECAHKAN!";
    [TextArea(3, 5)]
    public string successMessage = "Kerja bagus, Detektif! Insting dan analisismu tajam seperti pisau. Tersangka yang tepat telah tertangkap dan keadilan akan ditegakkan. Kota Hollie kini bisa bernapas lega berkat deduksimu yang cemerlang.";
    [TextArea(3, 5)]
    public string failTitle = "KASUS GAGAL...";
    [TextArea(3, 5)]
    public string failMessage = "Sayang sekali, Detektif... Tersangka yang kau tuduh ternyata tidak bersalah. Penjahat sesungguhnya masih berkeliaran bebas, dan bukti-bukti yang telah terkumpul kini sia-sia. Kota Hollie masih menunggu kebenaran terungkap.";
    [TextArea(3, 5)]
    public string timeUpTitle = "WAKTU HABIS!";
    [TextArea(3, 5)]
    public string timeUpMessage = "Waktu terus berjalan tanpa ampun, Detektif. Bukti-bukti yang tersebar tak sempat kau kumpulkan sepenuhnya. Kasus ini terpaksa ditutup tanpa penyelesaian. Penjahat tertawa di balik bayangan, lolos dari jeratan hukum.";

    [Header("Colors")]
    public Color successColor = new Color(0.2f, 0.8f, 0.3f);
    public Color failColor = new Color(0.9f, 0.2f, 0.2f);

    // Internal state
    private ConclusionData selectedConclusion;

    void Start()
    {
        SetupButtons();
        HideAllPanels();
    }

    void SetupButtons()
    {
        // Setup suspect buttons
        foreach (var conclusion in conclusions)
        {
            if (conclusion.actionButton != null)
            {
                ConclusionData capturedConclusion = conclusion;
                conclusion.actionButton.onClick.RemoveAllListeners();
                conclusion.actionButton.onClick.AddListener(() => OnSuspectClicked(capturedConclusion));
            }
        }

        // Setup confirmation buttons
        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(OnConfirmSuspect);
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.RemoveAllListeners();
            cancelButton.onClick.AddListener(OnCancelSelection);
        }

        // Setup conclusion buttons
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        if (menuButton != null)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(GoToMenu);
        }
    }

    void HideAllPanels()
    {
        if (resultPanel != null) resultPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        if (conclusionPanel != null) conclusionPanel.SetActive(false);
    }

    public void ShowResultPanel()
    {
        Debug.Log("[ConclusionManager] Showing Result Panel - Choose your suspect!");

        // Detective-themed reveal animation - fade from shadows
        var rectTransform = resultPanel.GetComponent<RectTransform>();
        var canvasGroup = resultPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = resultPanel.AddComponent<CanvasGroup>();
        }

        resultPanel.SetActive(true);
        rectTransform.localScale = new Vector3(0.95f, 0.95f, 1f);
        canvasGroup.alpha = 0f;

        // Subtle scale + fade - like revealing evidence
        DOTween.Sequence()
            .Append(rectTransform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutCubic))
            .Join(canvasGroup.DOFade(1f, 0.4f).SetEase(Ease.InOutSine));

        // Set objective text
        if (objectiveText != null)
        {
            objectiveText.text = "🔍 Pilih tersangka yang menurutmu adalah pelaku sebenarnya...";
        }
    }

    void OnSuspectClicked(ConclusionData conclusion)
    {
        Debug.Log($"[ConclusionManager] Suspect selected: {conclusion.clueText}");

        // Play suspect select SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySuspectSelect();
        }
        
        selectedConclusion = conclusion;
        ShowConfirmationPanel(conclusion);
    }

    void ShowConfirmationPanel(ConclusionData conclusion)
    {
        confirmationPanel.SetActive(true);

        // Set clue text
        if (confirmationClueText != null)
        {
            confirmationClueText.text = $"\"<i>{conclusion.clueText}</i>\"";
        }

        // Optional: set suspect name
        if (suspectNameText != null)
        {
            // Bisa ambil dari button text atau field terpisah
            var buttonText = conclusion.actionButton?.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                suspectNameText.text = $"Tersangka: {buttonText.text}";
            }
        }

        // Detective-themed animation - subtle slide up with fade
        var rectTransform = confirmationPanel.GetComponent<RectTransform>();
        var canvasGroup = confirmationPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = confirmationPanel.AddComponent<CanvasGroup>();
        }

        Vector2 originalPos = rectTransform.anchoredPosition;
        rectTransform.anchoredPosition = new Vector2(originalPos.x, originalPos.y - 30f);
        canvasGroup.alpha = 0f;

        DOTween.Sequence()
            .Append(rectTransform.DOAnchorPos(originalPos, 0.35f).SetEase(Ease.OutCubic))
            .Join(canvasGroup.DOFade(1f, 0.3f).SetEase(Ease.InOutSine));
    }

    void OnConfirmSuspect()
    {
        if (selectedConclusion == null) return;

        Debug.Log($"[ConclusionManager] Confirming suspect. Is correct: {selectedConclusion.isCorrect}");

        // Hide previous panels
        resultPanel.SetActive(false);
        confirmationPanel.SetActive(false);

        // Play dramatic reveal
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayDramaticReveal();
        }

        // Show conclusion
        if (selectedConclusion.isCorrect)
        {
            ShowSuccessConclusion();
        }
        else
        {
            ShowFailConclusion();
        }
    }

    void OnCancelSelection()
    {
        // Play button click
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayButtonClick();
        }

        // Hide confirmation, stay on result panel
        confirmationPanel.SetActive(false);
        selectedConclusion = null;
    }

    void ShowSuccessConclusion()
    {
        // Play success SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayCaseSuccess();
        }

        ShowConclusionPanel(successTitle, successMessage, successColor, true);
    }

    void ShowFailConclusion()
    {
        // Play fail SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayCaseFailed();
        }

        ShowConclusionPanel(failTitle, failMessage, failColor, false);
    }

    public void ShowTimeUpConclusion()
    {
        // Hide other panels first
        if (resultPanel != null) resultPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        
        ShowConclusionPanel(timeUpTitle, timeUpMessage, failColor, false);
    }

    void ShowConclusionPanel(string title, string message, Color themeColor, bool isSuccess)
    {
        conclusionPanel.SetActive(true);

        // Set texts
        if (conclusionTitleText != null)
        {
            conclusionTitleText.text = title;
            conclusionTitleText.color = themeColor;
        }

        if (conclusionText != null)
        {
            conclusionText.text = message;
        }

        // Optional: set icon color
        if (conclusionIcon != null)
        {
            conclusionIcon.color = themeColor;
        }

        // Detective-themed dramatic reveal - suspenseful fade from darkness
        var rectTransform = conclusionPanel.GetComponent<RectTransform>();
        var canvasGroup = conclusionPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = conclusionPanel.AddComponent<CanvasGroup>();
        }

        rectTransform.localScale = new Vector3(1.02f, 1.02f, 1f);
        canvasGroup.alpha = 0f;

        // Dramatic pause then reveal - like uncovering the truth
        Sequence seq = DOTween.Sequence();
        seq.AppendInterval(0.3f); // Suspenseful pause
        seq.Append(canvasGroup.DOFade(1f, 0.5f).SetEase(Ease.InOutSine));
        seq.Join(rectTransform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutCubic));

        // Text typewriter effect for title - detective style reveal
        if (conclusionTitleText != null)
        {
            string fullTitle = title;
            conclusionTitleText.text = "";
            conclusionTitleText.alpha = 1f;
            seq.AppendCallback(() => StartCoroutine(TypewriterEffect(conclusionTitleText, fullTitle, 0.04f)));
        }
    }

    System.Collections.IEnumerator TypewriterEffect(TextMeshProUGUI textComponent, string text, float delay)
    {
        textComponent.text = "";
        foreach (char c in text)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(delay);
        }
    }

    void RestartGame()
    {
        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void GoToMenu()
    {
        // Load menu scene (assumed to be first scene or named "Menu")
        SceneManager.LoadScene(0);
    }
}

[Serializable]
public class ConclusionData
{
    [TextArea(2, 4)]
    public string clueText;
    public Button actionButton;
    public bool isCorrect;
}
