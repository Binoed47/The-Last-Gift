using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private GameObject rootPanel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text continueText;
    [SerializeField] private Image leftPortrait;
    [SerializeField] private Image rightPortrait;

    [SerializeField] private Sprite lukaPortrait;
    [SerializeField] private Sprite bossPortrait;
    [SerializeField] private Sprite agnesCutePortrait;
    [SerializeField] private Sprite agnesUnhingedPortrait;

    [SerializeField] private UIController uiController;

    public bool IsActive { get; private set; }
    public event Action OnColorShift;
    public event Action<Speaker> OnSpeakerShown;

    private DialogueLine[] lines;
    private int index;
    private int startedFrame;
    private bool isTyping;
    private bool skipTyping;
    private Action onComplete;
    private Coroutine typeRoutine;

    private static readonly Color LukaColor = new Color(0.95f, 0.95f, 0.95f);
    private static readonly Color ThoughtColor = new Color(0.66f, 0.71f, 0.76f);
    private static readonly Color BossColor = new Color(0.85f, 0.71f, 0.42f);
    private static readonly Color AgnesCuteColor = new Color(0.96f, 0.64f, 0.72f);
    private static readonly Color AgnesUnhingedColor = new Color(1f, 0.37f, 0.39f);

    private void Awake()
    {
        rootPanel.SetActive(false);
        leftPortrait.preserveAspect = true;
        rightPortrait.preserveAspect = true;
    }

    private void OnEnable()
    {
        Loc.OnLanguageChanged += RefreshLocalizedLine;
    }

    private void OnDisable()
    {
        Loc.OnLanguageChanged -= RefreshLocalizedLine;
    }

    private void RefreshLocalizedLine()
    {
        continueText.text = Loc.T("[Пробел / Клик]", "[Space / Click]");
        if (!IsActive)
        {
            return;
        }

        DialogueLine line = lines[index];
        ApplySpeakerStyle(line.Speaker);
        if (isTyping)
        {
            StopCoroutine(typeRoutine);
            isTyping = false;
            continueText.gameObject.SetActive(true);
        }
        bodyText.maxVisibleCharacters = int.MaxValue;
        bodyText.text = line.Text;
    }

    private void Update()
    {
        if (!IsActive || startedFrame == Time.frameCount || GameManager.GameplayPaused)
        {
            return;
        }

        var kb = Keyboard.current;
        var mouse = Mouse.current;
        bool pressed = kb != null && (kb.spaceKey.wasPressedThisFrame ||
            kb.enterKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame);
        bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame &&
                       !uiController.IsPauseButtonAt(mouse.position.ReadValue());
        if (!pressed && !clicked) return;

        if (isTyping)
        {
            skipTyping = true;
            return;
        }

        index++;
        if (index < lines.Length)
            ShowCurrentLine();
        else
            FinishDialogue();
    }

    public void PlayDialogue(DialogueLine[] dialogueLines, Action completeCallback = null)
    {
        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            completeCallback?.Invoke();
            return;
        }

        startedFrame = Time.frameCount;
        lines = dialogueLines;
        index = 0;
        onComplete = completeCallback;
        IsActive = true;
        continueText.text = Loc.T("[Пробел / Клик]", "[Space / Click]");
        rootPanel.SetActive(true);
        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = lines[index];

        if (line.Flicker)
        {
            uiController.TriggerFlicker(0.45f);
        }

        if (line.ShiftToColor)
        {
            OnColorShift?.Invoke();
        }

        ApplySpeakerStyle(line.Speaker);
        OnSpeakerShown?.Invoke(line.Speaker);

        if (typeRoutine != null)
        {
            StopCoroutine(typeRoutine);
        }

        typeRoutine = StartCoroutine(TypeLine(line));
    }

    private IEnumerator TypeLine(DialogueLine line)
    {
        isTyping = true;
        skipTyping = false;
        continueText.gameObject.SetActive(false);
        bodyText.text = line.Text;
        bodyText.maxVisibleCharacters = 0;
        float visible = 0f;
        while (!skipTyping && visible < bodyText.text.Length)
        {
            visible += Time.deltaTime * 50f;
            bodyText.maxVisibleCharacters = (int)visible;
            yield return null;
        }

        bodyText.maxVisibleCharacters = int.MaxValue;
        isTyping = false;
        continueText.gameObject.SetActive(true);
    }

    private void ApplySpeakerStyle(Speaker speaker)
    {
        leftPortrait.enabled = false;
        rightPortrait.enabled = false;
        bodyText.fontStyle = FontStyles.Normal;
        leftPortrait.color = Color.white;
        rightPortrait.color = Color.white;

        switch (speaker)
        {
            case Speaker.Luka:
                speakerText.text = Loc.T("ЛУКА", "LUKA");
                speakerText.color = LukaColor;
                bodyText.color = LukaColor;
                leftPortrait.sprite = lukaPortrait;
                leftPortrait.enabled = true;
                break;

            case Speaker.LukaThought:
                speakerText.text = Loc.T("Лука (мысли)", "Luka (thinking)");
                speakerText.color = ThoughtColor;
                bodyText.color = ThoughtColor;
                bodyText.fontStyle = FontStyles.Italic;
                leftPortrait.sprite = lukaPortrait;
                leftPortrait.color = new Color(0.75f, 0.78f, 0.85f, 0.88f);
                leftPortrait.enabled = true;
                break;

            case Speaker.Boss:
                speakerText.text = Loc.T("НАЧАЛЬНИК (РАЦИЯ)", "BOSS (RADIO)");
                speakerText.color = BossColor;
                bodyText.color = LukaColor;
                rightPortrait.sprite = bossPortrait;
                rightPortrait.enabled = true;
                break;

            case Speaker.AgnesCute:
            case Speaker.AgnesUnhinged:
                bool angry = speaker == Speaker.AgnesUnhinged;
                speakerText.text = Loc.T("АГНЕС", "AGNES");
                speakerText.color = bodyText.color = angry ? AgnesUnhingedColor : AgnesCuteColor;
                rightPortrait.sprite = angry ? agnesUnhingedPortrait : agnesCutePortrait;
                rightPortrait.enabled = true;
                break;

            case Speaker.Narrator:
                speakerText.text = "";
                bodyText.color = ThoughtColor;
                bodyText.fontStyle = FontStyles.Italic;
                break;
        }

    }

    private void FinishDialogue()
    {
        IsActive = false;
        rootPanel.SetActive(false);
        Action cb = onComplete;
        onComplete = null;
        cb?.Invoke();
    }
}
