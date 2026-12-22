using UnityEngine;

[DefaultExecutionOrder(-100)]
public class AudioController : MonoBehaviour
{
    private const string PrefMaster = "vol_master";
    private const string PrefBgm = "vol_bgm";
    private const string PrefSfx = "vol_sfx";

    public static AudioController Instance { get; private set; }

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] public AudioClip bgmTitle;
    [SerializeField] public AudioClip bgmExterior;
    [SerializeField] public AudioClip bgmHouse;
    [SerializeField] public AudioClip bgmVent;
    [SerializeField] public AudioClip bgmChase;
    [SerializeField] public AudioClip bgmChaseAlt;
    [SerializeField] public AudioClip bgmBasement;
    [SerializeField] public AudioClip bgmEnding;

    [SerializeField] public AudioClip sfxGiftPickup;
    [SerializeField] public AudioClip sfxExplosion;
    [SerializeField] public AudioClip sfxDoor;
    [SerializeField] public AudioClip sfxVentOpen;
    [SerializeField] public AudioClip sfxHatchFall;
    [SerializeField] public AudioClip sfxCarDoor;
    [SerializeField] public AudioClip sfxCarDoor2;
    [SerializeField] public AudioClip sfxFootstep;
    [SerializeField] public AudioClip sfxVentStep;
    [SerializeField] public AudioClip[] sfxJumpscares;

    [SerializeField] private AudioClip metal;

    private AudioSource footstepSource;
    private AudioSource transitionSource;

    public float MasterVolume { get; private set; } = 1f;
    public float BgmVolume { get; private set; } = 0.45f;
    public float SfxVolume { get; private set; } = 0.85f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        footstepSource = gameObject.AddComponent<AudioSource>();
        footstepSource.loop = true;
        footstepSource.playOnAwake = false;

        transitionSource = gameObject.AddComponent<AudioSource>();
        transitionSource.playOnAwake = false;

        MasterVolume = PlayerPrefs.GetFloat(PrefMaster, 1f);
        BgmVolume = PlayerPrefs.GetFloat(PrefBgm, 0.45f);
        SfxVolume = PlayerPrefs.GetFloat(PrefSfx, 0.85f);
        ApplyVolumes();
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(PrefMaster, MasterVolume);
        ApplyVolumes();
    }

    public void SetBgmVolume(float value)
    {
        BgmVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(PrefBgm, BgmVolume);
        ApplyVolumes();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(PrefSfx, SfxVolume);
        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        AudioListener.volume = MasterVolume;
        bgmSource.volume = BgmVolume;
        ambientSource.volume = BgmVolume * 0.62f;
        sfxSource.volume = SfxVolume;
        footstepSource.volume = SfxVolume * 0.35f;
        transitionSource.volume = SfxVolume;
    }

    public void PlayBgm(AudioClip clip)
    {
        if (clip == null)
        {
            StopBgm();
            return;
        }

        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    internal const float ScareLeadTime = 0.1f;

    public void PlayScare() => PlaySfx(Random.value < 0.5f ? sfxJumpscares[1] : metal, 0.62f);

    public void StopEffects(bool keepTransition = false)
    {
        footstepSource.Stop();
        if (!keepTransition)
            transitionSource.Stop();
        sfxSource.Stop();
        StopAmbient();
    }

    public void PlayScream()
    {
        StopEffects();
        PlayJumpscare(3);
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void SetFootstep(AudioClip clip, bool moving, float volume = 0.35f)
    {
        if (clip == null || !moving)
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
            return;
        }

        footstepSource.volume = SfxVolume * volume;
        if (footstepSource.clip != clip)
        {
            footstepSource.clip = clip;
        }
        if (!footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
    }

    public void PlayDoorOpen()
    {
        transitionSource.PlayOneShot(sfxDoor, 0.9f);
    }

    public void PlayVentEntry()
    {
        transitionSource.PlayOneShot(sfxHatchFall, 0.85f);
    }

    public void PlayVentOpen(float volume = 0.9f)
    {
        transitionSource.PlayOneShot(sfxVentOpen, volume);
    }

    public void PlayJumpscare(int index, float volume = 1f)
    {
        int clamped = Mathf.Clamp(index, 0, sfxJumpscares.Length - 1);
        PlaySfx(sfxJumpscares[clamped], volume);
    }

    public void StopBgm()
    {
        bgmSource.Stop();
        bgmSource.clip = null;
    }

    public void StopAmbient()
    {
        ambientSource.Stop();
        ambientSource.clip = null;
    }
}
