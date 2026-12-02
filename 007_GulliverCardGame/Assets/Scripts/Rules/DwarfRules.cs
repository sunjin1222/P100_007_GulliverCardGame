using System.Collections.Generic;

public static class DwarfRules
{
    public static int GetNumber(IReadOnlyList<CardData> cards)
    {
        if (cards == null || cards.Count == 0)
        {
            return -1;
        }

        foreach (CardData card in cards)
        {
            if (card == null)
            {
                return -1;
            }
        }

        if (cards.Count == 1)
        {
            return cards[0].Number;
        }

        int number = -1;

        foreach (CardData card in cards)
        {
            if (card.Type == CardType.Normal)
            {
                number = card.Number;
                break;
            }
        }

        if (number < 0)
        {
            return -1;
        }

        foreach (CardData card in cards)
        {
            if (card.Type == CardType.Brobdingnag ||
                (card.Type == CardType.Normal && card.Number != number))
            {
                return -1;
            }
        }

        return number;
    }

    public static bool CanBeat(
        IReadOnlyList<CardData> cards, IReadOnlyList<CardData> previous)
    {
        int number = GetNumber(cards);

        if (number < 0)
        {
            return false;
        }

        return previous.Count == 0 || cards.Count > previous.Count ||
            (cards.Count == previous.Count && number > GetNumber(previous));
    }
}
