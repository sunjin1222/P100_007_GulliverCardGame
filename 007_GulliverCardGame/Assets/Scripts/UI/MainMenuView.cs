using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuView : MonoBehaviour
{
    [SerializeField] private PlayerCountSelector playerCountSelector;
    [SerializeField] private Button startButton;
    [SerializeField] private GameObject setupPanel;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button previousStarterButton;
    [SerializeField] private Button nextStarterButton;
    [SerializeField] private TMP_Text startingPlayerText;

    private StartingPlayerMode startingPlayerMode = StartingPlayerMode.Random;

    private void Start()
    {
        startButton.onClick.AddListener(OpenSetup);
        confirmButton.onClick.AddListener(StartGame);
        cancelButton.onClick.AddListener(CloseSetup);
        previousStarterButton.onClick.AddListener(SelectPreviousStarter);
        nextStarterButton.onClick.AddListener(SelectNextStarter);
        setupPanel.SetActive(false);
        RefreshStartingPlayer();
    }

    private void OpenSetup()
    {
        if (!confirmButton.interactable)
        {
            return;
        }

        setupPanel.SetActive(true);
        setupPanel.transform.SetAsLastSibling();
        RefreshStartingPlayer();
    }

    public void CloseSetup()
    {
        if (confirmButton.interactable)
        {
            setupPanel.SetActive(false);
        }
    }

    private void SelectPreviousStarter()
    {
        startingPlayerMode = startingPlayerMode == StartingPlayerMode.Random
            ? StartingPlayerMode.AI
            : startingPlayerMode == StartingPlayerMode.AI
                ? StartingPlayerMode.Human
                : StartingPlayerMode.Random;
        RefreshStartingPlayer();
    }

    private void SelectNextStarter()
    {
        startingPlayerMode = startingPlayerMode == StartingPlayerMode.Random
            ? StartingPlayerMode.Human
            : startingPlayerMode == StartingPlayerMode.Human
                ? StartingPlayerMode.AI
                : StartingPlayerMode.Random;
        RefreshStartingPlayer();
    }

    private void RefreshStartingPlayer()
    {
        startingPlayerText.text = startingPlayerMode == StartingPlayerMode.Random
            ? "랜덤"
            : startingPlayerMode == StartingPlayerMode.Human ? "나부터" : "AI부터";
    }

    private void StartGame()
    {
        if (!setupPanel.activeSelf || !confirmButton.interactable)
        {
            return;
        }

        startButton.interactable = false;
        confirmButton.interactable = false;
        GameStartSettings.PlayerCount = playerCountSelector.SelectedPlayerCount;
        GameStartSettings.StartMode = startingPlayerMode;
        SceneManager.LoadScene("GameScene");
    }

    private void OnDestroy()
    {
        if (startButton != null) startButton.onClick.RemoveListener(OpenSetup);
        if (confirmButton != null) confirmButton.onClick.RemoveListener(StartGame);
        if (cancelButton != null) cancelButton.onClick.RemoveListener(CloseSetup);
        if (previousStarterButton != null) previousStarterButton.onClick.RemoveListener(SelectPreviousStarter);
        if (nextStarterButton != null) nextStarterButton.onClick.RemoveListener(SelectNextStarter);
    }
}
