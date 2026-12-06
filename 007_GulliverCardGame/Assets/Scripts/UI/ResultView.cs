using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private ResultRowView rowPrefab;
    [SerializeField] private RectTransform rowsArea;
    [SerializeField, Min(0f)] private float rowSpacing = 58f;

    private readonly List<ResultRowView> rows = new List<ResultRowView>();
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
        foreach (ResultRowView row in rows)
        {
            row.gameObject.SetActive(false);
            Destroy(row.gameObject);
        }
        rows.Clear();

        IReadOnlyList<PlayerResult> results = gameManager.Results;
        for (int i = 0; i < results.Count; i++)
        {
            PlayerResult result = results[i];
            bool tied = (i > 0 && results[i - 1].Rank == result.Rank) ||
                (i + 1 < results.Count && results[i + 1].Rank == result.Rank);
            ResultRowView row = Instantiate(rowPrefab, rowsArea, false);
            row.SetResult(result, gameManager.HumanPlayerIndex, tied);
            ((RectTransform)row.transform).anchoredPosition = new Vector2(0f, -i * rowSpacing);
            rows.Add(row);
        }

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
        GameStartSettings.StartMode = StartingPlayerMode.Random;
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
