using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using DG.Tweening;

public class HiddeObjectManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject hiddenObjectPanel;
    public Button[] correctButtons;
    public Button[] wrongButtons;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI hiddenObjectsCountText;

    [Header("Feedback")]
    public GameObject foundFeedbackPrefab; // Optional: visual feedback saat menemukan objek

    [Header("Timer Settings")]
    public float gameTime = 180f; // 3 menit default
    public bool useTimer = true;

    [Header("Next Phase Reference")]
    public ConclusionManager conclusionManager;

    // Internal state
    private int foundCount = 0;
    private int totalToFind = 0;
    private float currentTime;
    private bool isGameActive = false;
    private HashSet<Button> foundObjects = new HashSet<Button>();

    // Events
    public event Action OnAllObjectsFound;
    public event Action OnTimerExpired;

    void Update()
    {
        if (isGameActive && useTimer)
        {
            UpdateTimer();
        }
    }

    public void StartHiddenObjectPhase()
    {
        Debug.Log("[HiddenObjectManager] Starting Hidden Object Phase!");
        
        // Reset state
        foundCount = 0;
        totalToFind = correctButtons.Length;
        currentTime = gameTime;
        isGameActive = true;
        foundObjects.Clear();

        // Show panel
        hiddenObjectPanel.SetActive(true);

        // Setup buttons
        SetupCorrectButtons();
        SetupWrongButtons();

        // Update UI
        UpdateCounterUI();
        UpdateTimerUI();

        // Play game BGM
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayGameBGM();
        }
    }

    void SetupCorrectButtons()
    {
        foreach (Button btn in correctButtons)
        {
            if (btn != null)
            {
                btn.interactable = true;
                btn.onClick.RemoveAllListeners();
                Button capturedBtn = btn; // Capture for lambda
                btn.onClick.AddListener(() => OnCorrectObjectClicked(capturedBtn));
            }
        }
    }

    void SetupWrongButtons()
    {
        foreach (Button btn in wrongButtons)
        {
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnWrongObjectClicked(btn));
            }
        }
    }

    void OnCorrectObjectClicked(Button btn)
    {
        if (!isGameActive || foundObjects.Contains(btn)) return;

        foundObjects.Add(btn);
        foundCount++;

        Debug.Log($"[HiddenObjectManager] Found object! {foundCount}/{totalToFind}");

        // Play object found SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayObjectFound();
        }

        // Visual feedback - disable/highlight the button
        btn.interactable = false;
        
        // Optional: Change color to indicate found
        var colors = btn.colors;
        colors.disabledColor = new Color(0.5f, 1f, 0.5f, 0.5f); // Greenish tint
        btn.colors = colors;

        // Detective-themed animation - subtle pulse then fade
        var btnTransform = btn.transform;
        if (btnTransform != null)
        {
            // Subtle glow effect, then fade - not bouncy
            DOTween.Sequence()
                .Append(btnTransform.DOScale(1.1f, 0.2f).SetEase(Ease.OutQuad))
                .Append(btnTransform.DOScale(1f, 0.15f).SetEase(Ease.InQuad))
                .AppendInterval(0.1f)
                .Append(btnTransform.DOScale(0f, 0.3f).SetEase(Ease.InCubic));
        }

        UpdateCounterUI();

        // Check if all found
        if (foundCount >= totalToFind)
        {
            OnAllObjectsCollected();
        }
    }

    void OnWrongObjectClicked(Button btn)
    {
        if (!isGameActive) return;

        Debug.Log("[HiddenObjectManager] Wrong object clicked!");

        // Play wrong object SFX
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayObjectWrong();
        }

        // Detective-themed feedback - subtle horizontal shake, not chaotic
        var btnTransform = btn.transform;
        if (btnTransform != null)
        {
            btnTransform.DOShakePosition(0.25f, new Vector3(8f, 0f, 0f), 12, 0f, false, true)
                .SetEase(Ease.OutQuad);
        }

        // Optional: Penalty - reduce timer
        if (useTimer)
        {
            currentTime -= 5f; // 5 second penalty
            UpdateTimerUI();

            // Flash timer red
            if (timerText != null)
            {
                var originalColor = timerText.color;
                DOTween.Sequence()
                    .Append(timerText.DOColor(Color.red, 0.1f))
                    .Append(timerText.DOColor(originalColor, 0.3f));
            }
        }
    }

    void UpdateTimer()
    {
        currentTime -= Time.deltaTime;
        UpdateTimerUI();

        if (currentTime <= 0)
        {
            currentTime = 0;
            isGameActive = false;
            OnTimerExpired?.Invoke();

            // Play timer warning SFX
            if (SFXManager.Instance != null)
            {
                SFXManager.Instance.PlayTimerWarning();
            }
            
            // Game over - waktu habis
            if (conclusionManager != null)
            {
                conclusionManager.ShowTimeUpConclusion();
            }
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";

            // Warning color when low time
            if (currentTime <= 30)
            {
                timerText.color = Color.red;
            }
            else if (currentTime <= 60)
            {
                timerText.color = new Color(1f, 0.6f, 0f); // Orange
            }
        }
    }

    void UpdateCounterUI()
    {
        if (hiddenObjectsCountText != null)
        {
            hiddenObjectsCountText.text = $"Bukti: {foundCount}/{totalToFind}";
        }
    }

    void OnAllObjectsCollected()
    {
        Debug.Log("[HiddenObjectManager] All objects found! Moving to Result Phase.");
        
        isGameActive = false;
        OnAllObjectsFound?.Invoke();

        // Delay sebelum pindah ke result
        DOVirtual.DelayedCall(1f, () =>
        {
            hiddenObjectPanel.SetActive(false);
            
            if (conclusionManager != null)
            {
                conclusionManager.ShowResultPanel();
            }
            else
            {
                Debug.LogWarning("[HiddenObjectManager] ConclusionManager reference not set!");
            }
        });
    }

    public float GetRemainingTime()
    {
        return currentTime;
    }

    public int GetFoundCount()
    {
        return foundCount;
    }
}
