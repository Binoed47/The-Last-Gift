using System.Collections;
using UnityEngine;

public class InteriorSceneController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private SpriteRenderer wallRenderer;
    [SerializeField] private Sprite wallPeach;
    [SerializeField] private Sprite wallPurple;
    [SerializeField] private Sprite wallCorrupted;
    [SerializeField] private SpriteRenderer[] roomPropsToDarken;

    [SerializeField] private SpriteRenderer giftRenderer;
    [SerializeField] private Transform giftShadow;
    [SerializeField] private Sprite giftHouse1;
    [SerializeField] private Sprite giftHouse2;
    [SerializeField] private Sprite giftHouse3;

    [SerializeField] private GameObject familyPortrait;
    [SerializeField] private Transform conversationMark;
    [SerializeField] private GameObject agnesObject;
    [SerializeField] private SpriteRenderer agnesRenderer;
    [SerializeField] private Sprite agnesCuteSprite;
    [SerializeField] private Sprite agnesUnhingedSprite;
    [SerializeField] private GameObject shurikenObject;

    [SerializeField] private Interactable giftInteractable;
    [SerializeField] private Interactable exitInteractable;
    [SerializeField] private PlayerController player;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private UIController ui;

    private int houseIndex;
    private bool chaseCountdownActive;
    private const float EscapeSeconds = 4f;
    private float chaseTimer;
    private int lastSecond = -1;
    private bool exiting;
    private bool roomCorrupted;

    private void Start()
    {
        houseIndex = GameManager.ActiveHouse;

        familyPortrait.SetActive(houseIndex == 2);
        wallRenderer.sprite = houseIndex < 2 ? wallPeach : wallPurple;
        giftRenderer.sprite = houseIndex == 0 ? giftHouse1 : houseIndex == 1 ? giftHouse2 : giftHouse3;

        var gift = giftRenderer.transform;
        if (houseIndex == 1)
        {
            const float scale = 1.32f;
            gift.localScale *= scale;
            gift.GetComponent<BoxCollider2D>().size /= scale;
        }

        float floorY = houseIndex == 0 ? -2.91f : -3.09f;
        float giftX = houseIndex == 2 ? gift.position.x : 3.64f;
        gift.position = new Vector3(giftX, gift.position.y + floorY - giftRenderer.bounds.min.y, gift.position.z);
        giftShadow.position = new Vector3(gift.position.x, floorY + 0.07f, gift.position.z);
        agnesObject.SetActive(false);
        shurikenObject.SetActive(false);
        giftInteractable.CanInteract = false;
        exitInteractable.CanInteract = false;
        giftInteractable.SetPrompt("[E] Забрать подарок", "[E] Take gift");
        exitInteractable.SetPrompt("[E] Вернуться в вентиляцию", "[E] Return to vents");

        giftInteractable.OnInteract += OnGiftInteract;
        exitInteractable.OnInteract += OnExitInteract;
        dialogue.OnSpeakerShown += OnSpeakerShown;

        StartCoroutine(IntroRoutine());
    }

    private void OnDestroy()
    {
        if (giftInteractable != null) giftInteractable.OnInteract -= OnGiftInteract;
        if (exitInteractable != null) exitInteractable.OnInteract -= OnExitInteract;
        if (dialogue != null) dialogue.OnSpeakerShown -= OnSpeakerShown;
    }

    private void OnSpeakerShown(Speaker speaker)
    {
        if (speaker == Speaker.AgnesUnhinged && !roomCorrupted)
        {
            CorruptRoom();
        }
    }

    private void CorruptRoom()
    {
        roomCorrupted = true;
        wallRenderer.sprite = wallCorrupted;
        wallRenderer.color = new Color(0.55f, 0.36f, 0.42f);
        mainCamera.backgroundColor = new Color(0.05f, 0.01f, 0.03f);

        foreach (var prop in roomPropsToDarken)
            prop.color = new Color(0.45f, 0.32f, 0.36f);

        agnesRenderer.sprite = agnesUnhingedSprite;
        shurikenObject.SetActive(true);
        StartCoroutine(ApproachLuka());
        ui.TriggerFlicker(0.55f);

        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayJumpscare(0, 0.9f);
            ac.PlayBgm(ac.bgmChaseAlt);
        }
    }

    private IEnumerator ApproachLuka()
    {
        Transform agnes = agnesObject.transform;
        Vector3 start = agnes.position;
        for (float t = 0; t < 1f && agnesObject.activeSelf; t += Time.deltaTime / 1.5f)
        {
            agnes.position = start + Vector3.right * Mathf.SmoothStep(0f, 0.48f, t);
            yield return null;
        }
    }

    private IEnumerator IntroRoutine()
    {
        player.CanMove = false;

        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayBgm(ac.bgmHouse);
            ac.StopAmbient();
        }

        yield return ui.FadeFromBlack(0.6f);

        DialogueLine[] lines = houseIndex switch
        {
            0 => StoryData.GetHouse1InteriorLines(),
            1 => StoryData.GetHouse2InteriorLines(),
            _ => StoryData.GetHouse3InteriorLines()
        };

        bool done = false;
        dialogue.PlayDialogue(lines, () => done = true);
        yield return new WaitUntil(() => done);

        player.CanMove = true;
        giftInteractable.CanInteract = true;
        ui.ShowObjective("Забери подарок под елкой [E]", "Steal the gift under the tree [E]");
    }

    private void Update()
    {
        if (!chaseCountdownActive || exiting || GameManager.GameplayPaused)
        {
            return;
        }

        chaseTimer -= Time.deltaTime;
        int secs = Mathf.Max(0, Mathf.CeilToInt(chaseTimer));
        if (secs != lastSecond)
        {
            lastSecond = secs;
            ui.ShowObjective($"БЕГИ в вентиляцию! ({secs}с)", $"RUN! Get back to the vent! ({secs}s)");
        }

        if (chaseTimer <= 0f)
        {
            StartCoroutine(HeadStartTimeoutRoutine());
        }
    }

    private void StartEscape()
    {
        chaseTimer = EscapeSeconds;
        lastSecond = -1;
        chaseCountdownActive = true;
        player.CanMove = true;
    }

    private IEnumerator HeadStartTimeoutRoutine()
    {
        chaseCountdownActive = false;
        player.CanMove = false;
        yield return ui.PlayJumpscare(0.85f);
        yield return ui.FadeToBlack(0.25f);
        AudioController.Instance.StopEffects();
        player.FaceAgnes(conversationMark.position.x);
        yield return ui.FadeFromBlack(0.25f);
        StartEscape();
    }

    private void OnGiftInteract()
    {
        giftInteractable.CanInteract = false;

        if (houseIndex >= 2)
        {
            StartCoroutine(AgnesRevealRoutine());
            return;
        }

        giftRenderer.gameObject.SetActive(false);
        if (GameManager.Instance != null)
            GameManager.Instance.GiftsStolen++;
        if (AudioController.Instance != null)
            AudioController.Instance.PlaySfx(AudioController.Instance.sfxGiftPickup, 0.7f);
        exitInteractable.CanInteract = true;
        ui.ShowObjective("Выйди через вентиляцию [E]", "Leave through the vent [E]");
    }

    private IEnumerator AgnesRevealRoutine()
    {
        player.CanMove = false;
        ui.ShowObjective("", "");
        ui.TriggerFlicker(0.55f);

        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayScare();
            ac.PlayBgm(ac.bgmChase);
        }

        yield return new WaitForSeconds(0.35f);

        float walkY = player.transform.position.y;
        player.FaceAgnes(conversationMark.position);
        agnesRenderer.sprite = agnesCuteSprite;
        agnesObject.SetActive(true);

        bool done = false;
        dialogue.PlayDialogue(StoryData.GetAgnesAppearLines(), () => done = true);
        yield return new WaitUntil(() => done);

        if (!roomCorrupted)
        {
            CorruptRoom();
        }

        ui.TriggerFlicker(0.25f);
        agnesObject.SetActive(false);
        shurikenObject.SetActive(false);
        player.FaceAgnes(new Vector2(conversationMark.position.x, walkY));
        exitInteractable.SetPrompt("[E] Бежать в вентиляцию!", "[E] Escape into vent!");
        exitInteractable.CanInteract = true;
        StartEscape();
    }

    private void OnExitInteract()
    {
        if (exiting)
        {
            return;
        }

        exiting = true;
        chaseCountdownActive = false;
        exitInteractable.CanInteract = false;
        player.CanMove = false;
        StartCoroutine(LeaveInteriorRoutine());
    }

    private IEnumerator LeaveInteriorRoutine()
    {
        if (AudioController.Instance != null)
        {
            if (houseIndex == 2)
                AudioController.Instance.PlayVentEntry();
            else
                AudioController.Instance.PlayVentOpen();
        }

        yield return ui.FadeToBlack(0.55f);

        GameManager gm = GameManager.Instance;
        if (gm == null)
        {
            yield break;
        }

        if (houseIndex < 2)
        {
            gm.PendingPostHouseBanter = true;
            if (houseIndex == 1)
            {
                gm.PendingTimeSkip = true;
            }
            gm.LoadScene(GameManager.SceneExterior);
        }
        else
        {
            gm.IsChaseMode = true;
            gm.LoadScene(GameManager.SceneVentMaze);
        }
    }
}
