using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Start()
    {
        gameManager.RoundEnded += ShowResults;
        restartButton.onClick.AddListener(Restart);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        resultPanel.SetActive(false);

        if (gameManager.IsRoundOver)
        {
            ShowResults();
        }
    }

    private void ShowResults()
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine($"ROUND {gameManager.CurrentRound} RESULTS");
        text.AppendLine();

        foreach (PlayerResult result in gameManager.Results)
        {
            text.AppendLine(
                $"#{result.Rank}  Player {result.PlayerIndex + 1}" +
                $"  |  Cards: {result.RemainingCards}" +
                $"  |  Score: {result.RoundScore}" +
                $"  |  Total: {result.TotalScore}"
            );
        }

        resultText.text = text.ToString();
        resultPanel.SetActive(true);
        resultPanel.transform.SetAsLastSibling();
    }

    private void Restart()
    {
        if (!gameManager.IsRoundOver || !restartButton.interactable)
        {
            return;
        }

        restartButton.interactable = false;
        mainMenuButton.interactable = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ReturnToMainMenu()
    {
        if (!gameManager.IsRoundOver || !mainMenuButton.interactable)
        {
            return;
        }

        restartButton.interactable = false;
        mainMenuButton.interactable = false;
        GameStartSettings.PlayerCount = null;
        SceneManager.LoadScene("MainScene");
    }

    private void OnDestroy()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(Restart);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        }

        if (gameManager != null)
        {
            gameManager.RoundEnded -= ShowResults;
        }
    }
}
