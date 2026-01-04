using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;

    [Header("UI SFX")]
    public AudioClip buttonClick;
    public AudioClip buttonHover;

    [Header("Dialog SFX")]
    public AudioClip dialogType;      // Typing sound per character
    public AudioClip dialogNext;      // Next dialog sound

    [Header("Hidden Object SFX")]
    public AudioClip objectFound;     // Saat menemukan objek benar
    public AudioClip objectWrong;     // Saat klik objek salah
    public AudioClip timerTick;       // Timer countdown tick
    public AudioClip timerWarning;    // Timer hampir habis

    [Header("Conclusion SFX")]
    public AudioClip suspectSelect;   // Pilih tersangka
    public AudioClip caseSuccess;     // Kasus terpecahkan
    public AudioClip caseFailed;      // Kasus gagal
    public AudioClip dramaticReveal;  // Reveal ending

    [Header("BGM")]
    public AudioClip menuBGM;
    public AudioClip gameBGM;
    public AudioClip tensionBGM;      // Saat timer hampir habis

    [Header("Settings")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 1f)] public float bgmVolume = 0.5f;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Auto-create AudioSource if not assigned
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.playOnAwake = false;
            bgmSource.loop = true;
        }
    }

    void Start()
    {
        ApplyVolume();
    }

    void ApplyVolume()
    {
        if (sfxSource != null) sfxSource.volume = sfxVolume;
        if (bgmSource != null) bgmSource.volume = bgmVolume;
    }

    // ==================== SFX Methods ====================

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }

    public void PlayButtonHover()
    {
        PlaySFX(buttonHover);
    }

    public void PlayDialogType()
    {
        PlaySFX(dialogType);
    }

    public void PlayDialogNext()
    {
        PlaySFX(dialogNext);
    }

    public void PlayObjectFound()
    {
        PlaySFX(objectFound);
    }

    public void PlayObjectWrong()
    {
        PlaySFX(objectWrong);
    }

    public void PlayTimerTick()
    {
        PlaySFX(timerTick);
    }

    public void PlayTimerWarning()
    {
        PlaySFX(timerWarning);
    }

    public void PlaySuspectSelect()
    {
        PlaySFX(suspectSelect);
    }

    public void PlayCaseSuccess()
    {
        PlaySFX(caseSuccess);
    }

    public void PlayCaseFailed()
    {
        PlaySFX(caseFailed);
    }

    public void PlayDramaticReveal()
    {
        PlaySFX(dramaticReveal);
    }

    // ==================== BGM Methods ====================

    public void PlayBGM(AudioClip clip)
    {
        if (clip != null && bgmSource != null)
        {
            if (bgmSource.clip == clip && bgmSource.isPlaying) return;

            bgmSource.clip = clip;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
        }
    }

    public void PlayMenuBGM()
    {
        PlayBGM(menuBGM);
    }

    public void PlayGameBGM()
    {
        PlayBGM(gameBGM);
    }

    public void PlayTensionBGM()
    {
        PlayBGM(tensionBGM);
    }

    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    public void FadeBGM(float targetVolume, float duration)
    {
        StartCoroutine(FadeBGMCoroutine(targetVolume, duration));
    }

    System.Collections.IEnumerator FadeBGMCoroutine(float targetVolume, float duration)
    {
        float startVolume = bgmSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }

        bgmSource.volume = targetVolume;

        if (targetVolume <= 0f)
        {
            bgmSource.Stop();
        }
    }

    // ==================== Volume Control ====================

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        ApplyVolume();
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        ApplyVolume();
    }
}
