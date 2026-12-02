using System.Collections.Generic;

public static class GiantRules
{
    public static bool CanPlay(
        CardData card, IReadOnlyList<CardData> hand, CardColor leadColor)
    {
        if (card == null)
        {
            return false;
        }

        if (card.Type != CardType.Normal || leadColor == CardColor.None ||
            card.Color == leadColor)
        {
            return true;
        }

        foreach (CardData held in hand)
        {
            if (held.Type == CardType.Normal && held.Color == leadColor)
            {
                return false;
            }
        }

        return true;
    }

    public static int GetPenaltyIndex(
        IReadOnlyList<CardData> cards, CardColor leadColor)
    {
        if (cards == null || cards.Count == 0)
        {
            throw new System.ArgumentException("A trick must contain cards.", nameof(cards));
        }

        bool hasOtherColor = false;

        foreach (CardData card in cards)
        {
            if (card.Type == CardType.Normal && card.Color != leadColor)
            {
                hasOtherColor = true;
                break;
            }
        }

        int penaltyIndex = -1;

        for (int i = 0; i < cards.Count; i++)
        {
            CardData card = cards[i];

            if (hasOtherColor &&
                (card.Type != CardType.Normal || card.Color == leadColor))
            {
                continue;
            }

            if (penaltyIndex == -1 || card.Number <= cards[penaltyIndex].Number)
            {
                penaltyIndex = i;
            }
        }

        return penaltyIndex;
    }
}
