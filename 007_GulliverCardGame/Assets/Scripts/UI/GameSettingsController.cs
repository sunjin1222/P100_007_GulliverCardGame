using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSettingsController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SettingsView settingsView;

    private bool isNavigating;

    private void Awake()
    {
        settingsView.Opened += Pause;
        settingsView.Closed += Resume;
        settingsView.RestartButton.onClick.AddListener(Restart);
        settingsView.MainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private void Pause()
    {
        gameManager.SetPaused(true);
    }

    private void Resume()
    {
        if (!isNavigating) gameManager.SetPaused(false);
    }

    private bool BeginNavigation()
    {
        if (isNavigating || !settingsView.IsOpen) return false;

        isNavigating = true;
        settingsView.Close();
        return true;
    }

    private void Restart()
    {
        if (!BeginNavigation()) return;

        if (!GameStartSettings.PlayerCount.HasValue)
        {
            GameStartSettings.StartMode = StartingPlayerMode.Human;
        }

        GameStartSettings.PlayerCount = gameManager.PlayerCount;
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    private void ReturnToMainMenu()
    {
        if (!BeginNavigation()) return;

        GameStartSettings.PlayerCount = null;
        GameStartSettings.StartMode = StartingPlayerMode.Random;
        SceneManager.LoadScene("MainScene");
    }

    private void OnDestroy()
    {
        if (settingsView != null)
        {
            settingsView.Opened -= Pause;
            settingsView.Closed -= Resume;
            settingsView.RestartButton.onClick.RemoveListener(Restart);
            settingsView.MainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        }

        if (gameManager != null && !isNavigating) gameManager.SetPaused(false);
    }
}
