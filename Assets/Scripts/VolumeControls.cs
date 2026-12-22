using UnityEngine.UI;

internal static class VolumeControls
{
    internal static void Bind(AudioController audio, Slider master, Slider music, Slider effects)
    {
        Sync(audio, master, music, effects);
        master.onValueChanged.AddListener(audio.SetMasterVolume);
        music.onValueChanged.AddListener(audio.SetBgmVolume);
        effects.onValueChanged.AddListener(audio.SetSfxVolume);
    }

    internal static void Sync(AudioController audio, Slider master, Slider music, Slider effects)
    {
        master.SetValueWithoutNotify(audio.MasterVolume);
        music.SetValueWithoutNotify(audio.BgmVolume);
        effects.SetValueWithoutNotify(audio.SfxVolume);
    }
}
