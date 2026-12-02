using System.Collections.Generic;

public static class RoundScoring
{
    public static List<PlayerResult> Calculate(
        IReadOnlyList<int> remainingCards, int[] totalScores)
    {
        if (remainingCards.Count != totalScores.Length)
        {
            throw new System.ArgumentException("Player and score counts must match.");
        }

        List<int> order = new List<int>();

        for (int i = 0; i < remainingCards.Count; i++)
        {
            totalScores[i] -= remainingCards[i];
            order.Add(i);
        }

        order.Sort((a, b) =>
        {
            int comparison = totalScores[b].CompareTo(totalScores[a]);
            return comparison != 0 ? comparison : a.CompareTo(b);
        });

        List<PlayerResult> results = new List<PlayerResult>();
        int rank = 1;

        for (int i = 0; i < order.Count; i++)
        {
            int player = order[i];

            if (i > 0 && totalScores[player] != totalScores[order[i - 1]])
            {
                rank = i + 1;
            }

            results.Add(new PlayerResult(
                player, rank, remainingCards[player], totalScores[player]));
        }

        return results;
    }
}
