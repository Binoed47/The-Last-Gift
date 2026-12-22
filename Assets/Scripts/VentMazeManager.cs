using System.Collections;
using UnityEngine;
using TMPro;

public class VentMazeManager : MonoBehaviour
{
    [SerializeField] private GameObject[] mazes;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Collider2D[] exitGrates;
    [SerializeField] private Collider2D trapdoorHatch;
    [SerializeField] private Collider2D noSignalZone;
    [SerializeField] private Transform agnesChaseSpawn;
    [SerializeField] private VentPlayerController player;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private UIController ui;
    [SerializeField] private ChaseController chaseController;
    [SerializeField] private Camera followCamera;

    [SerializeField] private GameObject captionPanel;
    [SerializeField] private TMP_Text captionText;

    private Coroutine radio;
    private Collider2D playerCollider;
    private Collider2D exit;
    private bool isChase;
    private bool transitioning;
    private bool noSignalPlayed;

    private void Awake()
    {
        playerCollider = player.GetComponent<Collider2D>();
    }

    private void Start()
    {
        int houseIndex = GameManager.ActiveHouse;
        isChase = GameManager.Instance != null && GameManager.Instance.IsChaseMode;
        int activeIdx = isChase ? 3 : Mathf.Clamp(houseIndex, 0, 2);

        if (!isChase) exit = exitGrates[activeIdx];

        for (int i = 0; i < mazes.Length; i++)
        {
            mazes[i].SetActive(i == activeIdx);
        }

        MoveToSpawn(activeIdx);

        player.CanMove = false;
        transitioning = true;
        StartCoroutine(EnterMazeRoutine());
    }

    private void MoveToSpawn(int index)
    {
        Vector3 spawn = spawnPoints[index].position;
        player.transform.position = spawn;
        spawn.z = followCamera.transform.position.z;
        followCamera.transform.position = spawn;
    }

    private IEnumerator EnterMazeRoutine()
    {
        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayBgm(isChase ? ac.bgmChase : ac.bgmVent);
            ac.StopAmbient();
            if (!isChase)
                ac.PlayVentOpen(0.85f);
        }

        yield return ui.FadeFromBlack(0.6f);

        transitioning = false;
        player.CanMove = true;
        if (isChase)
        {
            ui.ShowObjective("Сбеги от Агнес! Найди люк!", "Escape from Agnes! Find the hatch!");
            chaseController.StartChase(agnesChaseSpawn.position, OnCaughtByAgnes);
        }
        else if (mazes[0].activeSelf)
        {
            ui.ShowObjective("WASD / стрелки  ·  Найди зелёную решётку", "WASD / arrows  ·  Find the green grate", 5f);
        }
        else
        {
            ui.ShowObjective("Найди выход", "Find the exit");
        }
    }

    private void Update()
    {
        if (transitioning || dialogue.IsActive || GameManager.GameplayPaused)
        {
            return;
        }

        if (!isChase)
        {
            if (exit.OverlapPoint(player.transform.position))
            {
                StartCoroutine(ExitToInterior());
            }
            return;
        }

        if (!noSignalPlayed && playerCollider.IsTouching(noSignalZone))
        {
            noSignalPlayed = true;
            radio = StartCoroutine(ShowCaptions(StoryData.GetChaseNoSignalLines()));
        }

        if (trapdoorHatch.OverlapPoint(player.transform.position))
        {
            StartCoroutine(FallThroughHatch());
        }
    }

    private IEnumerator ShowCaptions(DialogueLine[] lines)
    {
        captionPanel.SetActive(true);
        foreach (var line in lines)
        {
            float duration = Mathf.Clamp(line.Text.Length / 19f, 1.9f, 4f);
            var language = Loc.Current;
            captionText.text = line.Text;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                yield return null;
                if (language == Loc.Current) continue;
                language = Loc.Current;
                captionText.text = line.Text;
            }
        }
        captionPanel.SetActive(false);
    }

    private void StopRadio()
    {
        if (radio != null) StopCoroutine(radio);
        radio = null;
        captionPanel.SetActive(false);
    }

    private void OnCaughtByAgnes()
    {
        StartCoroutine(CatchResetRoutine());
    }

    private IEnumerator CatchResetRoutine()
    {
        transitioning = true;
        player.CanMove = false;
        StopRadio();
        noSignalPlayed = false;
        yield return ui.PlayJumpscare(0.85f);
        yield return ui.FadeToBlack(0.3f);
        AudioController.Instance.StopEffects();

        MoveToSpawn(3);

        yield return ui.FadeFromBlack(0.35f);
        player.CanMove = true;
        transitioning = false;
        chaseController.StartChase(agnesChaseSpawn.position, OnCaughtByAgnes);
    }

    private IEnumerator ExitToInterior()
    {
        transitioning = true;
        player.CanMove = false;
        if (AudioController.Instance != null)
            AudioController.Instance.PlayVentOpen();
        yield return ui.FadeToBlack(0.5f);
        if (GameManager.Instance != null)
            GameManager.Instance.LoadScene(GameManager.SceneInterior);
    }

    private IEnumerator FallThroughHatch()
    {
        transitioning = true;
        player.CanMove = false;
        chaseController.StopChase();
        StopRadio();
        yield return ShowCaptions(StoryData.GetHatchLines());
        if (AudioController.Instance != null)
            AudioController.Instance.PlaySfx(AudioController.Instance.sfxHatchFall, 1f);
        ui.TriggerFlicker(0.4f);
        yield return player.Fall();
        yield return ui.FadeToBlack(0.75f);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IsChaseMode = false;
            GameManager.Instance.LoadScene(GameManager.SceneBasement);
        }
    }
}
