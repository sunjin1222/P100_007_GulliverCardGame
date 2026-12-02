public class PlayerResult
{
    public int PlayerIndex { get; }
    public int Rank { get; }
    public int RemainingCards { get; }
    public int RoundScore => -RemainingCards;
    public int TotalScore { get; }

    public PlayerResult(
        int playerIndex,
        int rank,
        int remainingCards,
        int totalScore)
    {
        PlayerIndex = playerIndex;
        Rank = rank;
        RemainingCards = remainingCards;
        TotalScore = totalScore;
    }
}
