using System;
using System.Collections.Generic;
using UnityEngine;

public partial class GameManager : MonoBehaviour
{
    [SerializeField, Range(3, 7)] private int playerCount = 3;
    [SerializeField, Min(1)] private int roundsToPlay = 1;

    private List<List<CardData>> playerHands;
    private List<CardData> excludedCards;
    private readonly List<CardData> tableCards = new List<CardData>();
    private readonly List<int> giantPlayerIndices = new List<int>();
    private List<PlayerResult> results = new List<PlayerResult>();
    private int[] totalScores;
    private int lastDwarfPlayerIndex = -1;
    private bool pauseRequested;

    public int PlayerCount => playerHands.Count;
    public int HumanPlayerIndex => 0;
    public bool CanHumanAct => !IsRoundOver && !IsDwarfResolutionPending && !IsGiantResolutionPending &&
        !IsCountryTransitioning && !IsPaused &&
        CurrentPlayerIndex == HumanPlayerIndex && playerHands[HumanPlayerIndex].Count > 0;
    public int CurrentPlayerIndex { get; private set; }
    public TurnType CurrentTurn { get; private set; } = TurnType.Dwarf;
    public int CurrentRound { get; private set; } = 1;
    public bool IsRoundOver { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsCountryTransitioning { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsOrientationBlocked { get; private set; }
    public bool IsGiantResolutionPending => CurrentTurn == TurnType.Giant &&
        tableCards.Count == playerHands.Count;
    public bool IsDwarfResolutionPending { get; private set; }
    public bool HasDwarfPlay => lastDwarfPlayerIndex >= 0;
    public int LastDwarfPlayerIndex => lastDwarfPlayerIndex;
    public CardColor LeadColor { get; private set; } = CardColor.None;
    public int LastPenaltyPlayerIndex { get; private set; } = -1;
    public IReadOnlyList<CardData> TableCards => tableCards.AsReadOnly();
    public IReadOnlyList<int> GiantPlayerIndices => giantPlayerIndices.AsReadOnly();
    public IReadOnlyList<CardData> ExcludedCards => excludedCards.AsReadOnly();
    public IReadOnlyList<PlayerResult> Results => results.AsReadOnly();

    public event Action StateChanged;
    public event Action PauseChanged;
    public event Action CardsSubmitted;
    public event Action<int> PlayerPassed;
    public event Action RoundEnded;

    private void Awake()
    {
        int startingPlayerCount = GameStartSettings.PlayerCount ?? playerCount;
        playerHands = DeckFactory.DealHands(startingPlayerCount, out excludedCards);
        totalScores = new int[playerHands.Count];

        if (GameStartSettings.PlayerCount.HasValue)
        {
            switch (GameStartSettings.StartMode)
            {
                case StartingPlayerMode.Human:
                    CurrentPlayerIndex = HumanPlayerIndex;
                    break;
                case StartingPlayerMode.AI:
                    CurrentPlayerIndex = UnityEngine.Random.Range(1, playerHands.Count);
                    break;
                default:
                    CurrentPlayerIndex = UnityEngine.Random.Range(0, playerHands.Count);
                    break;
            }
        }
    }

    public IReadOnlyList<CardData> GetHand(int playerIndex)
    {
        return playerHands[playerIndex].AsReadOnly();
    }

    public bool TrySubmitCards(IReadOnlyList<CardData> selected, out string error)
    {
        error = "";

        if (IsPaused)
        {
            error = "The game is paused.";
            return false;
        }

        if (IsCountryTransitioning)
        {
            error = "Wait for the country transition.";
            return false;
        }

        if (IsRoundOver)
        {
            error = "The round is over.";
            return false;
        }

        if (IsDwarfResolutionPending)
        {
            error = "Wait for the dwarf turn to resolve.";
            return false;
        }

        if (IsGiantResolutionPending)
        {
            error = "Wait for the giant trick to resolve.";
            return false;
        }

        if (selected == null || selected.Count == 0)
        {
            error = "Select at least one card.";
            return false;
        }

        List<CardData> hand = playerHands[CurrentPlayerIndex];
        HashSet<CardData> unique = new HashSet<CardData>();

        foreach (CardData card in selected)
        {
            if (card == null || !hand.Contains(card) || !unique.Add(card))
            {
                error = "Select distinct cards from the current player's hand.";
                return false;
            }
        }

        if (CurrentTurn == TurnType.Dwarf)
        {
            if (!DwarfRules.CanBeat(selected, tableCards))
            {
                error = "Use matching numbers and beat the previous play.";
                return false;
            }
        }
        else
        {
            if (selected.Count != 1)
            {
                error = "Select exactly one card.";
                return false;
            }

            if (giantPlayerIndices.Contains(CurrentPlayerIndex) ||
                !GiantRules.CanPlay(selected[0], hand, LeadColor))
            {
                error = "Follow the lead color; each player plays once.";
                return false;
            }
        }

        // Snapshot the request before changing lists that a caller may be reading.
        List<CardData> played = new List<CardData>(selected);
        LastPenaltyPlayerIndex = -1;

        foreach (CardData card in played)
        {
            hand.Remove(card);
        }

        if (CurrentTurn == TurnType.Dwarf)
        {
            tableCards.Clear();
            tableCards.AddRange(played);
            lastDwarfPlayerIndex = CurrentPlayerIndex;
            AdvancePlayer();
        }
        else
        {
            CardData card = played[0];

            if (LeadColor == CardColor.None && card.Type == CardType.Normal)
            {
                LeadColor = card.Color;
            }

            tableCards.Add(card);
            giantPlayerIndices.Add(CurrentPlayerIndex);

            if (tableCards.Count < playerHands.Count)
            {
                AdvancePlayer();
            }
        }

        CardsSubmitted?.Invoke();
        NotifyStateChanged();
        return true;
    }

    public bool TryPass(out string error)
    {
        error = "";

        if (IsPaused)
        {
            error = "The game is paused.";
            return false;
        }

        if (IsCountryTransitioning)
        {
            error = "Wait for the country transition.";
            return false;
        }

        if (IsRoundOver || IsDwarfResolutionPending || CurrentTurn != TurnType.Dwarf || !HasDwarfPlay)
        {
            error = "Pass is available only after a play in the dwarf turn.";
            return false;
        }

        int passedPlayer = CurrentPlayerIndex;
        LastPenaltyPlayerIndex = -1;
        AdvancePlayer();

        if (CurrentPlayerIndex == lastDwarfPlayerIndex)
        {
            IsDwarfResolutionPending = true;
        }

        PlayerPassed?.Invoke(passedPlayer);
        NotifyStateChanged();
        return true;
    }

    public bool TryResolveDwarfTurn()
    {
        if (IsRoundOver || IsPaused || IsCountryTransitioning || !IsDwarfResolutionPending)
            return false;

        IsDwarfResolutionPending = false;
        if (!TryFinishRound()) ChangeTurn(TurnType.Giant);
        NotifyStateChanged();
        return true;
    }

    public bool TryResolveGiantTrick()
    {
        if (IsRoundOver || IsPaused || IsCountryTransitioning || !IsGiantResolutionPending)
        {
            return false;
        }

        ResolveGiantTrick();
        NotifyStateChanged();
        return true;
    }

    public void SetPaused(bool paused)
    {
        pauseRequested = paused;
        RefreshPauseState();
    }

    public void SetOrientationBlocked(bool blocked)
    {
        IsOrientationBlocked = blocked;
        RefreshPauseState();
    }

    private void RefreshPauseState()
    {
        bool paused = pauseRequested || IsOrientationBlocked;
        if (IsPaused == paused) return;
        IsPaused = paused;
        PauseChanged?.Invoke();
    }

    public void SetCountryTransitioning(bool transitioning)
    {
        if (IsCountryTransitioning == transitioning)
        {
            return;
        }

        IsCountryTransitioning = transitioning;
        StateChanged?.Invoke();
    }

    private void AdvancePlayer()
    {
        CurrentPlayerIndex = (CurrentPlayerIndex + 1) % playerHands.Count;
    }

    private void ResolveGiantTrick()
    {
        int penaltyIndex = GiantRules.GetPenaltyIndex(tableCards, LeadColor);
        int penaltyPlayer = giantPlayerIndices[penaltyIndex];
        playerHands[penaltyPlayer].AddRange(tableCards);
        tableCards.Clear();
        giantPlayerIndices.Clear();
        LeadColor = CardColor.None;
        CurrentPlayerIndex = penaltyPlayer;
        LastPenaltyPlayerIndex = penaltyPlayer;

        if (!TryFinishRound())
        {
            ChangeTurn(TurnType.Dwarf);
        }
    }

    private bool TryFinishRound()
    {
        if (IsRoundOver)
        {
            return true;
        }

        if (!playerHands.Exists(hand => hand.Count == 0))
        {
            return false;
        }

        results = RoundScoring.Calculate(
            playerHands.ConvertAll(hand => hand.Count), totalScores);
        IsRoundOver = true;
        IsGameOver = CurrentRound >= roundsToPlay;
        return true;
    }

    private void ChangeTurn(TurnType turn)
    {
        IsDwarfResolutionPending = false;
        CurrentTurn = turn;
        tableCards.Clear();
        giantPlayerIndices.Clear();
        LeadColor = CardColor.None;
        lastDwarfPlayerIndex = -1;
    }

    private void NotifyStateChanged()
    {
        bool roundEnded = IsRoundOver;
        StateChanged?.Invoke();

        if (roundEnded)
        {
            RoundEnded?.Invoke();
        }
    }

    [ContextMenu("Test/Dwarf Turn")]
    private void TestDwarfTurn()
    {
        SetTestTurn(TurnType.Dwarf);
    }

    [ContextMenu("Test/Giant Turn")]
    private void TestGiantTurn()
    {
        SetTestTurn(TurnType.Giant);
    }

    private void SetTestTurn(TurnType turn)
    {
        if (Application.isPlaying && !IsRoundOver && !IsDwarfResolutionPending && !IsCountryTransitioning && !IsPaused && CurrentTurn != turn)
        {
            ChangeTurn(turn);
            LastPenaltyPlayerIndex = -1;
            NotifyStateChanged();
        }
    }
}
