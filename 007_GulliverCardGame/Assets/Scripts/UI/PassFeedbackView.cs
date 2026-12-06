using UnityEngine;

public class PassFeedbackView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private OpponentTableView opponentTableView;
    [SerializeField] private RectTransform humanAnchor;
    [SerializeField] private PassBubbleView bubblePrefab;
    private PassBubbleView[] bubbles;

    private void Start()
    {
        bubbles = new PassBubbleView[gameManager.PlayerCount];
        for (int i = 0; i < bubbles.Length; i++)
        {
            bool human = i == gameManager.HumanPlayerIndex;
            Transform anchor = human ? humanAnchor : opponentTableView.GetPassBubbleAnchor(i);
            bubbles[i] = Instantiate(bubblePrefab, anchor, false);
            ((RectTransform)bubbles[i].transform).anchoredPosition = Vector2.zero;
            bubbles[i].Hide();
        }
        gameManager.PlayerPassed += ShowPass;
        gameManager.StateChanged += Refresh;
    }

    private void ShowPass(int player)
    {
        if (gameManager.CurrentTurn != TurnType.Dwarf || gameManager.IsRoundOver) return;
        PassBubbleView bubble = bubbles[player];
        PassBubbleAnchor anchor = bubble.transform.parent.GetComponent<PassBubbleAnchor>();
        bubble.SetTailDirection(anchor != null ? anchor.TailDirection : PassBubbleTailDirection.Down);
        bubble.Show(gameManager);
    }

    private void Refresh()
    {
        if (gameManager.CurrentTurn == TurnType.Dwarf && !gameManager.IsRoundOver) return;
        foreach (PassBubbleView bubble in bubbles) bubble.Hide();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.PlayerPassed -= ShowPass;
            gameManager.StateChanged -= Refresh;
        }
        if (bubbles != null)
            foreach (PassBubbleView bubble in bubbles)
                if (bubble != null) bubble.Hide();
    }
}
