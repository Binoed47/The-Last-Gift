using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Button pauseButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private TMP_Text pauseTitleText;
    [SerializeField] private Button resumeButton;
    [SerializeField] private TMP_Text resumeButtonText;
    [SerializeField] private Button languageButton;
    [SerializeField] private TMP_Text languageButtonText;
    [SerializeField] private Button titleButton;
    [SerializeField] private TMP_Text titleButtonText;

    [SerializeField] private TMP_Text masterVolumeLabel;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Text bgmVolumeLabel;
    [SerializeField] private Slider bgmVolumeSlider;
    [SerializeField] private TMP_Text sfxVolumeLabel;
    [SerializeField] private Slider sfxVolumeSlider;

    [SerializeField] private GameObject objectiveBanner;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private Image flickerOverlay;
    [SerializeField] private GameObject timeSkipPanel;
    [SerializeField] private TMP_Text timeSkipText;
    [SerializeField] private GameObject jumpscareOverlay;
    [SerializeField] private Image jumpscareImage;

    private Coroutine objectiveRoutine;
    private Coroutine flickerRoutine;
    private string objectiveRu = "";
    private string objectiveEn = "";

    private void Awake()
    {
        pausePanel.SetActive(false);
        objectiveBanner.SetActive(false);
        timeSkipPanel.SetActive(false);
        jumpscareOverlay.SetActive(false);
        flickerOverlay.color = Color.clear;

        pauseButton.onClick.AddListener(TogglePause);
        resumeButton.onClick.AddListener(TogglePause);
        languageButton.onClick.AddListener(Loc.ToggleLanguage);
        titleButton.onClick.AddListener(ReturnToTitle);

        var ac = AudioController.Instance;
        if (ac != null)
        {
            masterVolumeSlider.onValueChanged.AddListener(ac.SetMasterVolume);
            bgmVolumeSlider.onValueChanged.AddListener(ac.SetBgmVolume);
            sfxVolumeSlider.onValueChanged.AddListener(ac.SetSfxVolume);
            SyncVolumeSliders(ac);
        }
        RefreshLocalizedUI();
    }

    private void OnEnable()
    {
        Loc.OnLanguageChanged += RefreshLocalizedUI;
    }

    private void OnDisable()
    {
        Loc.OnLanguageChanged -= RefreshLocalizedUI;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    private void SyncVolumeSliders(AudioController ac)
    {
        masterVolumeSlider.SetValueWithoutNotify(ac.MasterVolume);
        bgmVolumeSlider.SetValueWithoutNotify(ac.BgmVolume);
        sfxVolumeSlider.SetValueWithoutNotify(ac.SfxVolume);
    }

    private void RefreshLocalizedUI()
    {
        timeSkipText.text = StoryData.GetTimeSkipBannerText();
        pauseTitleText.text = Loc.T("ПАУЗА", "PAUSED");
        resumeButtonText.text = Loc.T("Продолжить", "Resume");
        languageButtonText.text = Loc.LanguageLabel();
        titleButtonText.text = Loc.T("В меню", "Return to Title");
        masterVolumeLabel.text = Loc.T("Общая громкость", "Master");
        bgmVolumeLabel.text = Loc.T("Музыка", "Music");
        sfxVolumeLabel.text = Loc.T("Эффекты", "SFX");

        if (objectiveBanner.activeSelf && !string.IsNullOrEmpty(objectiveRu))
        {
            RefreshObjective();
        }
    }

    internal bool IsPauseButtonAt(Vector2 point)
    {
        return RectTransformUtility.RectangleContainsScreenPoint((RectTransform)pauseButton.transform, point);
    }

    public void TogglePause()
    {
        bool paused = !pausePanel.activeSelf;
        if (paused && AudioController.Instance != null)
        {
            SyncVolumeSliders(AudioController.Instance);
        }
        pauseButton.gameObject.SetActive(!paused);
        pausePanel.SetActive(paused);
        AudioListener.pause = paused;
        Time.timeScale = paused ? 0f : 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.IsPaused = paused;
    }

    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToTitle();
    }

    private void RefreshObjective()
    {
        objectiveText.text = Loc.T(objectiveRu, objectiveEn);
        float width = Mathf.Clamp(objectiveText.preferredWidth + 72f, 260f, 770f);
        ((RectTransform)objectiveBanner.transform).sizeDelta = new Vector2(width, 64f);
    }

    public void ShowObjective(string ru, string en, float duration = 4f)
    {
        if (objectiveRoutine != null)
        {
            StopCoroutine(objectiveRoutine);
            objectiveRoutine = null;
        }

        objectiveRu = ru;
        objectiveEn = en;

        if (string.IsNullOrEmpty(ru) && string.IsNullOrEmpty(en))
        {
            objectiveBanner.SetActive(false);
            return;
        }

        RefreshObjective();
        objectiveBanner.SetActive(true);

        if (duration > 0f)
        {
            objectiveRoutine = StartCoroutine(HideObjectiveAfter(duration));
        }
    }

    private IEnumerator HideObjectiveAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        objectiveBanner.SetActive(false);
        objectiveRoutine = null;
    }

    public IEnumerator FadeToBlack(float duration)
    {
        yield return Fade(fadeOverlay.color.a, 1f, duration);
    }

    public IEnumerator FadeFromBlack(float duration)
    {
        yield return Fade(fadeOverlay.color.a, 0f, duration);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        Color c = fadeOverlay.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, t / duration);
            fadeOverlay.color = c;
            yield return null;
        }

        c.a = to;
        fadeOverlay.color = c;
    }

    internal IEnumerator FlashWhite(float duration)
    {
        Color previous = fadeOverlay.color;
        fadeOverlay.color = Color.white;
        yield return null;
        yield return Fade(1f, 0f, duration);
        fadeOverlay.color = previous;
    }

    public void TriggerFlicker(float duration = 0.45f)
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
        }

        flickerRoutine = StartCoroutine(FlickerRoutine(duration));
    }

    private IEnumerator FlickerRoutine(float duration)
    {
        var interval = new WaitForSeconds(0.05f);
        for (float elapsed = 0f; elapsed < duration; elapsed += 0.05f)
        {
            float a = Random.value > 0.45f ? Random.Range(0.45f, 0.9f) : 0f;
            flickerOverlay.color = new Color(0.08f, 0.0f, 0.02f, a);
            yield return interval;
        }

        flickerOverlay.color = Color.clear;
        flickerRoutine = null;
    }

    public IEnumerator PlayJumpscare(float duration = 0.85f)
    {
        jumpscareOverlay.SetActive(true);
        RectTransform rt = jumpscareImage.rectTransform;
        Vector3 baseScale = Vector3.one * 1.15f;

        if (AudioController.Instance != null)
            AudioController.Instance.PlayScream();

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            rt.anchoredPosition = new Vector2(Random.Range(-28f, 28f), Random.Range(-20f, 20f));
            rt.localScale = baseScale * Random.Range(1.0f, 1.24f);
            yield return null;
        }

        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;
        jumpscareOverlay.SetActive(false);
    }

    public IEnumerator ShowTimeSkip(float holdSeconds)
    {
        timeSkipText.text = StoryData.GetTimeSkipBannerText();
        timeSkipPanel.SetActive(true);
        yield return new WaitForSeconds(holdSeconds);
        timeSkipPanel.SetActive(false);
    }
}
