using UnityEngine;

public static class GamePreferences
{
    private const string CountryTransitionKey = "CountryTransitionAnimationEnabled";
    private const string BgmVolumeKey = "BgmVolume";
    private const string SfxVolumeKey = "SfxVolume";

    public static bool CountryTransitionAnimationEnabled
    {
        get => PlayerPrefs.GetInt(CountryTransitionKey, 1) != 0;
        set => PlayerPrefs.SetInt(CountryTransitionKey, value ? 1 : 0);
    }

    public static float BgmVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(BgmVolumeKey, 0.5f));
        set => PlayerPrefs.SetFloat(BgmVolumeKey, Mathf.Clamp01(value));
    }

    public static float SfxVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, 0.5f));
        set => PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}
