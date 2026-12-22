using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BasementChoiceManager : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private Transform tabletop;
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private Button gift1Button;
    [SerializeField] private Button gift2Button;
    [SerializeField] private Button gift3Button;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text choiceTitleText;

    [SerializeField] private SpriteRenderer agnesRenderer;
    [SerializeField] private Sprite agnesCute;
    [SerializeField] private Sprite agnesUnhinged;

    [SerializeField] private Image revealItemImage;
    [SerializeField] private Sprite knifeSprite;
    [SerializeField] private Sprite plushBearSprite;
    [SerializeField] private Sprite nukeButtonSprite;

    [SerializeField] private GameObject endingCgBackdrop;
    [SerializeField] private Image endingCgImage;
    [SerializeField] private Sprite cemeteryCg;
    [SerializeField] private Image cemeteryAgnes;
    [SerializeField] private GameObject rain;
    [SerializeField] private Sprite familyPhoto;
    [SerializeField] private Sprite explosionCg;
    [SerializeField] private Sprite bloodiedAgnesCg;

    [SerializeField] private GameObject endingPanel;
    [SerializeField] private TMP_Text endingTitleText;
    [SerializeField] private TMP_Text endingEpilogueText;
    [SerializeField] private TMP_Text endingQuoteText;
    [SerializeField] private Button returnTitleButton;
    [SerializeField] private TMP_Text returnTitleLabel;

    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private UIController ui;

    private EndingType? hovered;
    private EndingData? ending;

    private void Start()
    {
        choicePanel.SetActive(false);
        endingPanel.SetActive(false);
        revealItemImage.gameObject.SetActive(false);
        endingCgBackdrop.SetActive(false);

        Vector2 surface = sceneCamera.WorldToViewportPoint(tabletop.position);
        foreach (var button in new[] { gift1Button, gift2Button, gift3Button })
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = surface;
        }
        revealItemImage.rectTransform.anchorMin = revealItemImage.rectTransform.anchorMax = surface;
        revealItemImage.preserveAspect = true;
        endingCgImage.preserveAspect = true;

        gift1Button.onClick.AddListener(() => OpenGift(EndingType.Bad));
        gift2Button.onClick.AddListener(() => OpenGift(EndingType.IllusionGood));
        gift3Button.onClick.AddListener(() => OpenGift(EndingType.Joke));
        if (GameManager.Instance != null)
            returnTitleButton.onClick.AddListener(GameManager.Instance.ReturnToTitle);

        agnesRenderer.sprite = agnesCute;
        RefreshLocalizedUI();
        StartCoroutine(WakeRoutine());
    }

    private void OnEnable()
    {
        Loc.OnLanguageChanged += RefreshLocalizedUI;
    }

    private void OnDisable()
    {
        Loc.OnLanguageChanged -= RefreshLocalizedUI;
    }

    private void RefreshLocalizedUI()
    {
        choiceTitleText.text = Loc.T("Выбери подарок на столе", "Pick a gift on the table");
        returnTitleLabel.text = Loc.T("В МЕНЮ", "RETURN TO TITLE");

        hintText.text = hovered.HasValue
            ? StoryData.GetGiftHint(hovered.Value)
            : Loc.T("Наведи курсор на подарок, чтобы узнать подсказку Агнес.", "Hover over a gift for Agnes’s hint.");

        if (ending is EndingData data)
        {
            endingTitleText.text = data.Title;
            endingEpilogueText.text = data.Epilogue;
            endingQuoteText.text = $"\"{data.Quote}\"\n- {data.QuoteAuthor}";
        }
    }

    private IEnumerator WakeRoutine()
    {
        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayBgm(ac.bgmBasement);
            ac.StopAmbient();
        }

        yield return ui.FadeFromBlack(0.9f);

        bool done = false;
        dialogue.PlayDialogue(StoryData.GetBasementWakeLines(), () => done = true);
        yield return new WaitUntil(() => done);

        if (GameManager.Instance != null && GameManager.Instance.HasAllCookies)
        {
            done = false;
            revealItemImage.sprite = familyPhoto;
            revealItemImage.gameObject.SetActive(true);
            dialogue.PlayDialogue(StoryData.GetCookieMemoryLines(), () => done = true);
            yield return new WaitUntil(() => done);
            revealItemImage.gameObject.SetActive(false);
        }

        RefreshLocalizedUI();
        choicePanel.SetActive(true);
    }

    private void Update()
    {
        if (!choicePanel.activeSelf || Time.timeScale == 0f) return;
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 point = mouse.position.ReadValue();
        bool Over(Button button) => RectTransformUtility.RectangleContainsScreenPoint((RectTransform)button.transform, point);
        EndingType? next = Over(gift1Button) ? EndingType.Bad :
            Over(gift2Button) ? EndingType.IllusionGood :
            Over(gift3Button) ? EndingType.Joke : null;
        if (next == hovered) return;
        hovered = next;
        RefreshLocalizedUI();
    }

    private void OpenGift(EndingType type)
    {
        if (!choicePanel.activeInHierarchy || Time.timeScale == 0f)
            return;

        choicePanel.SetActive(false);
        StartCoroutine(PlayEndingRoutine(type));
    }

    private IEnumerator PlayEndingRoutine(EndingType type)
    {
        EndingData data = StoryData.GetEndingData(type);
        if (type != EndingType.Joke)
        {
            ui.TriggerFlicker(0.2f);
            yield return new WaitForSeconds(0.22f);
        }

        revealItemImage.sprite = type switch
        {
            EndingType.Bad => knifeSprite,
            EndingType.IllusionGood => plushBearSprite,
            _ => nukeButtonSprite
        };
        revealItemImage.gameObject.SetActive(true);

        if (type == EndingType.Bad)
        {
            agnesRenderer.sprite = agnesUnhinged;
        }

        bool done = false;
        dialogue.PlayDialogue(data.RevealLines, () => done = true);
        yield return new WaitUntil(() => done);

        revealItemImage.gameObject.SetActive(false);

        if (AudioController.Instance != null)
            AudioController.Instance.PlayBgm(AudioController.Instance.bgmEnding);

        if (type != EndingType.Bad)
        {
            var frame = endingCgImage.rectTransform;
            var size = ((RectTransform)endingCgBackdrop.transform).rect.size;
            var shot = type == EndingType.Joke ? explosionCg : cemeteryCg;
            float scale = Mathf.Max(size.x / shot.rect.width, size.y / shot.rect.height);
            frame.anchorMin = frame.anchorMax = new Vector2(0.5f, 0.5f);
            frame.sizeDelta = shot.rect.size * scale;
        }

        switch (type)
        {
            case EndingType.Bad:
                yield return ui.FadeToBlack(0.3f);
                endingCgImage.sprite = bloodiedAgnesCg;
                endingCgImage.color = Color.white;
                endingCgBackdrop.SetActive(true);
                if (AudioController.Instance != null)
                    AudioController.Instance.PlayJumpscare(4, 1f);
                ui.TriggerFlicker(0.55f);
                yield return ui.FadeFromBlack(0.15f);
                yield return new WaitForSeconds(2.8f);
                break;

            case EndingType.IllusionGood:
                if (AudioController.Instance != null)
                    AudioController.Instance.PlaySfx(AudioController.Instance.sfxCarDoor2, 0.9f);
                yield return ui.FadeToBlack(0.6f);
                endingCgImage.sprite = cemeteryCg;
                endingCgImage.color = Color.white;
                endingCgBackdrop.SetActive(true);
                rain.SetActive(true);
                cemeteryAgnes.gameObject.SetActive(true);
                yield return ui.FadeFromBlack(0.9f);
                yield return new WaitForSeconds(1.25f);
                for (float t = 0f; t < 1f; t += Time.deltaTime)
                {
                    cemeteryAgnes.color = new Color(0.75f, 0.73f, 0.85f, 1f - t);
                    yield return null;
                }
                cemeteryAgnes.gameObject.SetActive(false);
                yield return new WaitForSeconds(0.75f);
                break;

            case EndingType.Joke:
                if (AudioController.Instance != null)
                    AudioController.Instance.PlaySfx(AudioController.Instance.sfxExplosion, 0.45f);
                endingCgImage.sprite = explosionCg;
                endingCgImage.color = Color.white;
                endingCgBackdrop.SetActive(true);
                yield return ui.FlashWhite(0.35f);
                yield return new WaitForSeconds(2.65f);
                break;
        }

        if (type != EndingType.Joke)
            yield return ui.FadeToBlack(0.8f);

        endingCgBackdrop.SetActive(false);
        ending = data;
        RefreshLocalizedUI();
        endingPanel.SetActive(true);

        if (type != EndingType.Joke)
            yield return ui.FadeFromBlack(0.6f);
    }
}
