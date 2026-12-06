using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsView : MonoBehaviour
{
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gameButtons;
    [SerializeField] private bool showGameButtons;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Toggle countryTransitionToggle;
    [SerializeField] private Slider bgmVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text bgmVolumeText;
    [SerializeField] private TMP_Text sfxVolumeText;

    public bool IsOpen => settingsPanel.activeSelf;
    public Button RestartButton => restartButton;
    public Button MainMenuButton => mainMenuButton;
    public event System.Action Opened;
    public event System.Action Closed;

    private void Start()
    {
        gameButtons.SetActive(showGameButtons);
        RefreshControls();
        countryTransitionToggle.onValueChanged.AddListener(SetAnimationEnabled);
        bgmVolumeSlider.onValueChanged.AddListener(SetBgmVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
        if (openButton != null) openButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
        settingsPanel.SetActive(false);
    }

    public void Open()
    {
        if (IsOpen) return;
        RefreshControls();
        settingsPanel.SetActive(true);
        transform.SetAsLastSibling();
        Opened?.Invoke();
    }

    public void Close()
    {
        if (!IsOpen) return;
        GamePreferences.Save();
        settingsPanel.SetActive(false);
        Closed?.Invoke();
    }

    private void RefreshControls()
    {
        countryTransitionToggle.SetIsOnWithoutNotify(GamePreferences.CountryTransitionAnimationEnabled);
        bgmVolumeSlider.SetValueWithoutNotify(GamePreferences.BgmVolume);
        sfxVolumeSlider.SetValueWithoutNotify(GamePreferences.SfxVolume);
        RefreshVolumeText(bgmVolumeText, GamePreferences.BgmVolume);
        RefreshVolumeText(sfxVolumeText, GamePreferences.SfxVolume);
    }

    private void SetBgmVolume(float volume)
    {
        GamePreferences.BgmVolume = volume;
        RefreshVolumeText(bgmVolumeText, GamePreferences.BgmVolume);
        if (AudioManager.Instance != null) AudioManager.Instance.ApplyVolumes();
    }

    private void SetSfxVolume(float volume)
    {
        GamePreferences.SfxVolume = volume;
        RefreshVolumeText(sfxVolumeText, GamePreferences.SfxVolume);
        if (AudioManager.Instance != null) AudioManager.Instance.ApplyVolumes();
    }

    private static void RefreshVolumeText(TMP_Text label, float volume)
    {
        if (label != null) label.text = $"{Mathf.RoundToInt(volume * 100f)}%";
    }

    private void SetAnimationEnabled(bool enabled)
    {
        GamePreferences.CountryTransitionAnimationEnabled = enabled;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    private void OnDestroy()
    {
        if (openButton != null) openButton.onClick.RemoveListener(Open);
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        if (bgmVolumeSlider != null) bgmVolumeSlider.onValueChanged.RemoveListener(SetBgmVolume);
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.RemoveListener(SetSfxVolume);
        if (countryTransitionToggle != null)
        {
            countryTransitionToggle.onValueChanged.RemoveListener(SetAnimationEnabled);
        }
    }
}
