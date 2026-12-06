using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip cardSubmitClip;

    public static AudioManager Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ApplyVolumes();
    }

    private void Start()
    {
        if (Instance == this && bgmSource.clip != null && !bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    public void ApplyVolumes()
    {
        bgmSource.volume = GamePreferences.BgmVolume;
        sfxSource.volume = GamePreferences.SfxVolume;
    }

    public void PlayButtonClick()
    {
        PlaySfx(buttonClickClip);
    }

    public void PlayCardSubmit()
    {
        PlaySfx(cardSubmitClip);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    private void OnApplicationPause(bool paused)
    {
        if (Instance == this && paused) GamePreferences.Save();
    }

    private void OnApplicationQuit()
    {
        if (Instance == this) GamePreferences.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
