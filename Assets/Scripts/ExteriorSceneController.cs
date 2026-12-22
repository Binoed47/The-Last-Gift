using System.Collections;
using UnityEngine;

public class ExteriorSceneController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer houseRenderer;
    [SerializeField] private Sprite cozyHouseSprite;
    [SerializeField] private Sprite abandonedHouseSprite;
    [SerializeField] private GameObject cozyDecorRoot;
    [SerializeField] private Interactable doorInteractable;
    [SerializeField] private PlayerController player;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private UIController ui;

    [SerializeField] private DeliveryTruck truck;

    private void Start()
    {
        doorInteractable.OnInteract += OnEnterDoor;
        doorInteractable.CanInteract = false;
        doorInteractable.SetPrompt("[E] Зайти в вентиляцию дома", "[E] Enter house vents");

        SetHouse(GameManager.ActiveHouse);
        StartCoroutine(SequenceRoutine());
    }

    private void SetHouse(int index)
    {
        bool abandoned = index >= 2;
        houseRenderer.sprite = abandoned ? abandonedHouseSprite : cozyHouseSprite;
        cozyDecorRoot.SetActive(!abandoned);
    }

    private void OnDestroy()
    {
        if (doorInteractable != null)
        {
            doorInteractable.OnInteract -= OnEnterDoor;
        }
    }

    private IEnumerator SequenceRoutine()
    {
        player.CanMove = false;

        GameManager gm = GameManager.Instance;
        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayBgm(ac.bgmExterior);
            ac.StopAmbient();
        }
        if (gm != null && gm.PendingPostHouseBanter)
        {
            gm.PendingPostHouseBanter = false;
            yield return ui.FadeFromBlack(0.5f);

            DialogueLine[] exitLines = gm.CurrentHouseIndex == 0
                ? StoryData.GetHouse1ExitLines()
                : StoryData.GetHouse2ExitLines();

            bool done = false;
            dialogue.PlayDialogue(exitLines, () => done = true);
            yield return new WaitUntil(() => done);

            yield return ui.FadeToBlack(0.6f);
            gm.CurrentHouseIndex++;

            if (gm.PendingTimeSkip)
            {
                gm.PendingTimeSkip = false;
                gm.GiftsStolen = 154;
                yield return ui.ShowTimeSkip(3.2f);
            }

            SetHouse(gm.CurrentHouseIndex);
        }

        player.gameObject.SetActive(false);
        StartCoroutine(ui.FadeFromBlack(0.7f));
        yield return truck.Drive(10f, 1.65f, true);
        if (ac != null)
            ac.PlaySfx(ac.sfxCarDoor, 0.8f);
        player.gameObject.SetActive(true);

        int idx = GameManager.ActiveHouse;
        DialogueLine[] arrivalLines = idx switch
        {
            0 => StoryData.GetHouse1ArrivalLines(),
            1 => StoryData.GetHouse2ArrivalLines(),
            _ => StoryData.GetHouse3ArrivalLines()
        };

        bool arrivalDone = false;
        dialogue.PlayDialogue(arrivalLines, () => arrivalDone = true);
        yield return new WaitUntil(() => arrivalDone);

        player.CanMove = true;
        doorInteractable.CanInteract = true;

        if (idx == 0)
        {
            ui.ShowObjective("A/D — ходить  ·  E — войти в дом", "A/D to move  ·  E to enter the house");
        }
        else
        {
            ui.ShowObjective("Иди в дом", "Go into the house");
        }
    }

    private void OnEnterDoor()
    {
        doorInteractable.CanInteract = false;
        player.CanMove = false;
        StartCoroutine(EnterVentMazeRoutine());
    }

    private IEnumerator EnterVentMazeRoutine()
    {
        if (AudioController.Instance != null)
            AudioController.Instance.PlayDoorOpen();

        yield return ui.FadeToBlack(0.55f);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IsChaseMode = false;
            GameManager.Instance.LoadScene(GameManager.SceneVentMaze);
        }
    }
}
