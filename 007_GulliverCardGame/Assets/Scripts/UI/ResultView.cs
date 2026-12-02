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

    private void Start()
    {
        gameManager.RoundEnded += ShowResults;
        restartButton.onClick.AddListener(Restart);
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(Restart);
        }

        if (gameManager != null)
        {
            gameManager.RoundEnded -= ShowResults;
        }
    }
}
