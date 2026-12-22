using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public const string SceneTitle = "00_Title";
    public const string SceneIntro = "01_IntroCall";
    public const string SceneExterior = "02_Exterior";
    public const string SceneVentMaze = "03_VentMaze";
    public const string SceneInterior = "04_HouseInterior";
    public const string SceneBasement = "05_Basement";

    public static GameManager Instance { get; private set; }

    internal static bool GameplayPaused => Instance != null && Instance.IsPaused;
    internal static int ActiveHouse => Instance != null ? Instance.CurrentHouseIndex : 0;

    public int CurrentHouseIndex { get; set; }
    public bool IsChaseMode { get; set; }
    public bool PendingTimeSkip { get; set; }
    public bool PendingPostHouseBanter { get; set; }
    public int GiftsStolen { get; set; }
    public bool IsPaused { get; set; }

    private readonly HashSet<string> collectedCookies = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartNewGame()
    {
        CurrentHouseIndex = 0;
        IsChaseMode = false;
        PendingTimeSkip = false;
        PendingPostHouseBanter = false;
        GiftsStolen = 0;
        collectedCookies.Clear();
        LoadScene(SceneIntro);
    }

    public void CollectCookie(string cookieId)
    {
        collectedCookies.Add(cookieId);
    }

    public bool HasAllCookies => collectedCookies.Count == 6;

    public bool HasCookie(string cookieId)
    {
        return collectedCookies.Contains(cookieId);
    }

    public void LoadScene(string sceneName)
    {
        IsPaused = false;
        AudioListener.pause = false;
        bool keepTransition = sceneName == SceneVentMaze || sceneName == SceneInterior || sceneName == SceneExterior;
        AudioController.Instance.StopEffects(keepTransition);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void ReturnToTitle()
    {
        LoadScene(SceneTitle);
    }
}
