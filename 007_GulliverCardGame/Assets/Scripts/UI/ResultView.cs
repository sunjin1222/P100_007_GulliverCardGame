using System.Text;
using TMPro;
using UnityEngine;

public class ResultView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    private void Start()
    {
        gameManager.RoundEnded += ShowResults;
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

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.RoundEnded -= ShowResults;
        }
    }
}
