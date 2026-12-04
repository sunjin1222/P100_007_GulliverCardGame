using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuView : MonoBehaviour
{
    [SerializeField] private PlayerCountSelector playerCountSelector;
    [SerializeField] private Button startButton;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
    }

    private void StartGame()
    {
        if (!startButton.interactable)
        {
            return;
        }

        startButton.interactable = false;
        GameStartSettings.PlayerCount = playerCountSelector.SelectedPlayerCount;
        SceneManager.LoadScene("GameScene");
    }

    private void OnDestroy()
    {
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(StartGame);
        }
    }
}
