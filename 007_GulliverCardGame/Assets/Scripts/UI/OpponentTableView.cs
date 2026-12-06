using System.Collections.Generic;
using UnityEngine;

public class OpponentTableView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private OpponentView opponentPrefab;
    [SerializeField] private RectTransform layout3Players;
    [SerializeField] private RectTransform layout4Players;
    [SerializeField] private RectTransform layout5Players;

    private readonly List<OpponentView> opponents =
        new List<OpponentView>();

    private void Start()
    {
        layout3Players.gameObject.SetActive(false);
        layout4Players.gameObject.SetActive(false);
        layout5Players.gameObject.SetActive(false);

        RectTransform layout = GetLayout();

        if (layout == null)
        {
            Debug.LogError("Table UI supports 3 to 5 players.");
            return;
        }

        if (layout.childCount != gameManager.PlayerCount - 1)
        {
            Debug.LogError("The table layout must have one seat per opponent.");
            return;
        }

        layout.gameObject.SetActive(true);

        for (int i = 0; i < gameManager.PlayerCount - 1; i++)
        {
            OpponentView opponent = Instantiate(
                opponentPrefab, layout.GetChild(i), false);

            opponents.Add(opponent);
        }

        gameManager.StateChanged += Render;
        gameManager.PauseChanged += Render;
        Render();
    }

    public RectTransform GetPlayedCardArea(int playerIndex)
    {
        RectTransform layout = GetLayout();

        if (layout == null || playerIndex < 1 || playerIndex >= gameManager.PlayerCount)
        {
            return null;
        }

        return layout.GetChild(playerIndex - 1).Find("PlayedCardArea") as RectTransform;
    }

    public RectTransform GetPassBubbleAnchor(int playerIndex)
    {
        RectTransform playedArea = GetPlayedCardArea(playerIndex);
        return playedArea != null
            ? playedArea.parent.Find("PassBubbleAnchor") as RectTransform : null;
    }

    private RectTransform GetLayout()
    {
        switch (gameManager.PlayerCount)
        {
            case 3: return layout3Players;
            case 4: return layout4Players;
            case 5: return layout5Players;
            default: return null;
        }
    }

    private void Render()
    {
        for (int i = 0; i < opponents.Count; i++)
        {
            int playerIndex = i + 1;

            bool isCurrentTurn =
                !gameManager.IsRoundOver && !gameManager.IsDwarfResolutionPending && !gameManager.IsGiantResolutionPending &&
                !gameManager.IsCountryTransitioning && !gameManager.IsPaused &&
                gameManager.CurrentPlayerIndex == playerIndex;

            opponents[i].Render(
                playerIndex,
                gameManager.GetHand(playerIndex).Count,
                isCurrentTurn);
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.StateChanged -= Render;
            gameManager.PauseChanged -= Render;
        }
    }
}
