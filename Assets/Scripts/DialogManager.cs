using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class DialogManager : MonoBehaviour
{
    [Header("Menu Panel")]
    public GameObject menuPanel;
    public Button playButton;
    public Button quitButton;

    [Header("Dialog Panel")]
    public GameObject dialogPanel;
    public TextMeshProUGUI dialogText;
    public TextMeshProUGUI nameText;
    public Button nextButton;

    [Header("Typing Effect")]
    public float typingSpeed = 0.03f;

    [Header("Next Phase Reference")]
    public HiddeObjectManager hiddenObjectManager;

    // Dialog data
    private List<DialogEntry> dialogEntries = new List<DialogEntry>();
    private int currentDialogIndex = 0;
    private bool isTyping = false;
    private string currentFullText = "";
    private Coroutine typingCoroutine;

    // Event saat dialog selesai
    public event Action OnDialogComplete;

    void Start()
    {
        LoadDialogData();
        SetupButtons();
        ShowMenu();
    }

    void SetupButtons()
    {
        // Setup next button
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextClicked);
        }

        // Setup play button
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OnPlayClicked);
        }

        // Setup quit button
        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(OnQuitClicked);
        }
    }

    void ShowMenu()
    {
        // Tampilkan menu, sembunyikan dialog
        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
        }
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }

        // Play menu BGM
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayMenuBGM();
        }
    }

    void OnPlayClicked()
    {
        Debug.Log("[DialogManager] Play button clicked - Starting game!");

        // Play button click SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayButtonClick();
        }
        
        // Sembunyikan menu, mulai dialog
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        
        StartDialog();
    }

    void OnQuitClicked()
    {
        Debug.Log("[DialogManager] Quit button clicked - Exiting game!");

        // Play button click SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayButtonClick();
        }
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void LoadDialogData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("dialog");
        if (jsonFile != null)
        {
            DialogData data = JsonUtility.FromJson<DialogData>(jsonFile.text);
            dialogEntries = data.story_intro;
            Debug.Log($"[DialogManager] Loaded {dialogEntries.Count} dialog entries");
        }
        else
        {
            Debug.LogError("[DialogManager] Failed to load dialog.json from Resources!");
        }
    }

    public void StartDialog()
    {
        if (dialogEntries.Count == 0)
        {
            Debug.LogWarning("[DialogManager] No dialog entries to display!");
            EndDialog();
            return;
        }

        currentDialogIndex = 0;
        dialogPanel.SetActive(true);
        ShowCurrentDialog();
    }

    void ShowCurrentDialog()
    {
        if (currentDialogIndex < dialogEntries.Count)
        {
            DialogEntry entry = dialogEntries[currentDialogIndex];
            nameText.text = entry.speaker;
            currentFullText = entry.text;

            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            typingCoroutine = StartCoroutine(TypeText(currentFullText));
        }
    }

    System.Collections.IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogText.text = "";

        foreach (char c in text)
        {
            dialogText.text += c;
            
            // Play typing sound (optional - setiap beberapa karakter)
            if (SFXManager.Instance != null && dialogText.text.Length % 3 == 0)
            {
                SFXManager.Instance.PlayDialogType();
            }
            
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    void OnNextClicked()
    {
        // Play next dialog SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayDialogNext();
        }

        // Jika masih typing, skip langsung tampilkan semua
        if (isTyping)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            dialogText.text = currentFullText;
            isTyping = false;
            return;
        }

        // Lanjut ke dialog berikutnya
        currentDialogIndex++;
        if (currentDialogIndex < dialogEntries.Count)
        {
            ShowCurrentDialog();
        }
        else
        {
            EndDialog();
        }
    }

    void EndDialog()
    {
        dialogPanel.SetActive(false);
        OnDialogComplete?.Invoke();

        // Langsung ke Hidden Object phase
        if (hiddenObjectManager != null)
        {
            hiddenObjectManager.StartHiddenObjectPhase();
        }
        else
        {
            Debug.LogWarning("[DialogManager] HiddenObjectManager reference not set!");
        }
    }
}

// Data classes for JSON parsing
[Serializable]
public class DialogData
{
    public List<DialogEntry> story_intro;
}

[Serializable]
public class DialogEntry
{
    public int id;
    public string speaker;
    public string text;
}
