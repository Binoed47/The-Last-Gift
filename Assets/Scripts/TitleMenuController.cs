using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TitleMenuController : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private TMP_Text settingsTitle;
    [SerializeField] private TMP_Text masterLabel;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private TMP_Text bgmLabel;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private TMP_Text sfxLabel;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button languageButton;
    [SerializeField] private TMP_Text languageLabel;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text backLabel;

    private void Start()
    {
        settingsPanel.SetActive(false);

        playButton.onClick.AddListener(GameManager.Instance.StartNewGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(Application.Quit);
        languageButton.onClick.AddListener(Loc.ToggleLanguage);
        backButton.onClick.AddListener(CloseSettings);

        var ac = AudioController.Instance;
        VolumeControls.Bind(ac, masterSlider, bgmSlider, sfxSlider);
        ac.PlayBgm(ac.bgmTitle);
        ac.StopAmbient();

        RefreshLocalizedUI();
        playButton.Select();
    }

    private void OnEnable()
    {
        Loc.OnLanguageChanged += RefreshLocalizedUI;
    }

    private void OnDisable()
    {
        Loc.OnLanguageChanged -= RefreshLocalizedUI;
    }

    private void OpenSettings()
    {
        VolumeControls.Sync(AudioController.Instance, masterSlider, bgmSlider, sfxSlider);
        playButton.interactable = settingsButton.interactable = quitButton.interactable = false;
        settingsPanel.SetActive(true);
        masterSlider.Select();
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        playButton.interactable = settingsButton.interactable = quitButton.interactable = true;
        settingsButton.Select();
    }

    private void RefreshLocalizedUI()
    {
        settingsTitle.text = "SETTINGS";
        masterLabel.text = Loc.T("Общая громкость", "Master");
        bgmLabel.text = Loc.T("Музыка", "Music");
        sfxLabel.text = Loc.T("Эффекты", "SFX");
        languageLabel.text = Loc.LanguageLabel();
        backLabel.text = "BACK";
    }
}
