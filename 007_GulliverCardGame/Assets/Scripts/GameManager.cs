using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField, Range(3, 7)] private int playerCount = 3;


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
    }

    public int CurrentPlayerIndex { get; private set; } = 0;
    private int lastDwarfPlayerIndex = -1;
    public bool HasDwarfPlay => lastDwarfPlayerIndex >= 0;

    public event System.Action<int> CurrentPlayerChanged;

    public void AdvancePlayer()
    {
        CurrentPlayerIndex =
            (CurrentPlayerIndex + 1) % PlayerHands.Count;

        CurrentPlayerChanged?.Invoke(CurrentPlayerIndex);

        Debug.Log($"현재 플레이어: {CurrentPlayerIndex + 1}번");
    }

    public void CompleteDwarfPlay()
    {
        if (CurrentTurn != TurnType.Dwarf)
        {
            return;
        }

        lastDwarfPlayerIndex = CurrentPlayerIndex;
        AdvancePlayer();
    }

    public void PassDwarfTurn()
    {
        if (CurrentTurn != TurnType.Dwarf || !HasDwarfPlay)
        {
            return;
        }

        AdvancePlayer();

        if (CurrentPlayerIndex == lastDwarfPlayerIndex)
        {
            SetTurn(TurnType.Giant);
        }
    }

    public TurnType CurrentTurn { get; private set; } = TurnType.Dwarf;
    public event System.Action<TurnType> TurnChanged;

    public bool TryPlayGiantCard(CardData card, out string error)
    {
        error = "";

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

        if (card.Type != CardType.Normal)
        {
            error = "Special cards are not available yet.";
            return false;
        }

        bool hasLeadColor = hand.Exists(
            c => c.Type == CardType.Normal &&
                 c.Color == LeadColor
        );

        if (LeadColor != CardColor.None &&
            hasLeadColor &&
            card.Color != LeadColor)
        {
            error = "You must follow the lead color.";
            return false;
        }

        if (GiantCards.Count == 0)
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
            card => card.Color != LeadColor);

        int penaltyIndex = -1;

        for (int i = 0; i < GiantCards.Count; i++)
        {
            CardData card = GiantCards[i];

            if (hasOtherColor && card.Color == LeadColor)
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
        SetTurn(TurnType.Dwarf);

        return penaltyPlayer;
    }

    public void SetTurn(TurnType turn)
    {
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
