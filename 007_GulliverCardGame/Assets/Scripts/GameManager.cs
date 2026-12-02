using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField, Range(3, 7)] private int playerCount = 3;
    [SerializeField, Min(1)] private int roundsToPlay = 1;

    public int CurrentRound { get; private set; } = 1;
    public bool IsRoundOver { get; private set; }
    public bool IsGameOver { get; private set; }
    public List<PlayerResult> Results { get; private set; }
        = new List<PlayerResult>();

    private int[] totalScores;


    public List<List<CardData>> PlayerHands { get; private set; }
    public List<CardData> ExcludedCards { get; private set; }

    public List<CardData> GiantCards { get; } = new List<CardData>();
    public List<int> GiantPlayerIndices { get; } = new List<int>();
    public CardColor LeadColor { get; private set; } = CardColor.None;

    private void Awake()
    {
        PlayerHands = DeckFactory.DealHands(
            playerCount, out var excludedCards);
        ExcludedCards = excludedCards;
        totalScores = new int[PlayerHands.Count];
    }

    public int CurrentPlayerIndex { get; private set; } = 0;
    private int lastDwarfPlayerIndex = -1;
    public bool HasDwarfPlay => lastDwarfPlayerIndex >= 0;

    public event System.Action<int> CurrentPlayerChanged;

    public void AdvancePlayer()
    {
        if (IsRoundOver)
        {
            return;
        }

        CurrentPlayerIndex =
            (CurrentPlayerIndex + 1) % PlayerHands.Count;

        CurrentPlayerChanged?.Invoke(CurrentPlayerIndex);

        Debug.Log($"현재 플레이어: {CurrentPlayerIndex + 1}번");
    }

    public void CompleteDwarfPlay()
    {
        if (IsRoundOver)
        {
            return;
        }

        if (CurrentTurn != TurnType.Dwarf)
        {
            return;
        }

        lastDwarfPlayerIndex = CurrentPlayerIndex;
        AdvancePlayer();
    }

    public void PassDwarfTurn()
    {
        if (IsRoundOver)
        {
            return;
        }

        if (CurrentTurn != TurnType.Dwarf || !HasDwarfPlay)
        {
            return;
        }

        AdvancePlayer();

        if (CurrentPlayerIndex == lastDwarfPlayerIndex)
        {
            if (!TryFinishRound())
            {
                SetTurn(TurnType.Giant);
            }
        }
    }

    public TurnType CurrentTurn { get; private set; } = TurnType.Dwarf;
    public event System.Action<TurnType> TurnChanged;
    public event System.Action RoundEnded;

    public int GetDwarfNumber(List<CardData> selected)
    {
        if (selected.Count == 0)
        {
            return -1;
        }

        if (selected.Count == 1)
        {
            return selected[0].Number;
        }

        CardData normalCard = selected.Find(
            card => card.Type == CardType.Normal);

        if (normalCard == null)
        {
            return -1;
        }

        int number = normalCard.Number;

        foreach (CardData card in selected)
        {
            if (card.Type == CardType.Brobdingnag)
            {
                return -1;
            }

            if (card.Type == CardType.Normal &&
                card.Number != number)
            {
                return -1;
            }
        }

        return number;
    }

    public bool TryPlayGiantCard(CardData card, out string error)
    {
        error = "";

        if (IsRoundOver)
        {
            error = "The round is over.";
            return false;
        }

        if (CurrentTurn != TurnType.Giant)
        {
            error = "Not the giant turn.";
            return false;
        }

        if (GiantPlayerIndices.Contains(CurrentPlayerIndex))
        {
            error = "This player has already played.";
            return false;
        }

        List<CardData> hand = PlayerHands[CurrentPlayerIndex];

        if (card == null || !hand.Contains(card))
        {
            error = "Card is not in this player's hand.";
            return false;
        }

        bool hasLeadColor = hand.Exists(
            c => c.Type == CardType.Normal &&
                 c.Color == LeadColor
        );

        if (card.Type == CardType.Normal &&
            LeadColor != CardColor.None &&
            hasLeadColor &&
            card.Color != LeadColor)
        {
            error = "You must follow the lead color.";
            return false;
        }

        if (LeadColor == CardColor.None &&
            card.Type == CardType.Normal)
        {
            LeadColor = card.Color;
        }

        hand.Remove(card);
        GiantCards.Add(card);
        GiantPlayerIndices.Add(CurrentPlayerIndex);

        return true;
    }

    public int ResolveGiantTrick()
    {
        if (CurrentTurn != TurnType.Giant ||
            GiantCards.Count != PlayerHands.Count ||
            GiantPlayerIndices.Count != GiantCards.Count)
        {
            throw new System.InvalidOperationException(
                "All players must play before resolving the trick.");
        }

        bool hasOtherColor = GiantCards.Exists(
            card => card.Type == CardType.Normal &&
                    card.Color != LeadColor);

        int penaltyIndex = -1;

        for (int i = 0; i < GiantCards.Count; i++)
        {
            CardData card = GiantCards[i];

            if (hasOtherColor &&
                (card.Type != CardType.Normal ||
                 card.Color == LeadColor))
            {
                continue;
            }

            if (penaltyIndex == -1 ||
                card.Number <= GiantCards[penaltyIndex].Number)
            {
                penaltyIndex = i;
            }
        }

        int penaltyPlayer = GiantPlayerIndices[penaltyIndex];
        PlayerHands[penaltyPlayer].AddRange(GiantCards);

        GiantCards.Clear();
        GiantPlayerIndices.Clear();
        LeadColor = CardColor.None;

        CurrentPlayerIndex = penaltyPlayer;
        CurrentPlayerChanged?.Invoke(CurrentPlayerIndex);

        if (!TryFinishRound())
        {
            SetTurn(TurnType.Dwarf);
        }

        return penaltyPlayer;
    }

    public bool TryFinishRound()
    {
        if (IsRoundOver)
        {
            return true;
        }

        bool hasWinner = PlayerHands.Exists(
            hand => hand.Count == 0);

        if (!hasWinner)
        {
            return false;
        }

        IsRoundOver = true;
        List<int> playerOrder = new List<int>();

        for (int i = 0; i < PlayerHands.Count; i++)
        {
            totalScores[i] -= PlayerHands[i].Count;
            playerOrder.Add(i);
        }

        playerOrder.Sort((a, b) =>
        {
            int scoreComparison =
                totalScores[b].CompareTo(totalScores[a]);

            return scoreComparison != 0
                ? scoreComparison
                : a.CompareTo(b);
        });

        Results.Clear();
        int rank = 1;

        for (int i = 0; i < playerOrder.Count; i++)
        {
            int playerIndex = playerOrder[i];

            if (i > 0 &&
                totalScores[playerIndex] !=
                totalScores[playerOrder[i - 1]])
            {
                rank = i + 1;
            }

            Results.Add(new PlayerResult(
                playerIndex,
                rank,
                PlayerHands[playerIndex].Count,
                totalScores[playerIndex]
            ));
        }

        IsGameOver = CurrentRound >= roundsToPlay;
        RoundEnded?.Invoke();
        return true;
    }

    public void SetTurn(TurnType turn)
    {
        if (IsRoundOver)
        {
            return;
        }

        if (CurrentTurn == turn)
        {
            return;
        }

        CurrentTurn = turn;

        if (turn == TurnType.Giant)
        {
            GiantCards.Clear();
            GiantPlayerIndices.Clear();
            LeadColor = CardColor.None;
        }

        if (turn == TurnType.Dwarf)
        {
            lastDwarfPlayerIndex = -1;
        }

        TurnChanged?.Invoke(turn);
        Debug.Log($"현재 턴: {turn}");
    }

    [ContextMenu("Test/Dwarf Turn")]
    private void TestDwarfTurn()
    {
        if (Application.isPlaying)
        {
            SetTurn(TurnType.Dwarf);
        }
    }

    [ContextMenu("Test/Giant Turn")]
    private void TestGiantTurn()
    {
        if (Application.isPlaying)
        {
            SetTurn(TurnType.Giant);
        }
    }
}
