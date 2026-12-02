using System.Collections.Generic;

public static class DeckFactory
{
    public static List<CardData> CreateDeck()
    {
        List<CardData> cards = new List<CardData>();

        CardColor[] colors =
        {
            CardColor.Red,
            CardColor.Blue,
            CardColor.Green,
            CardColor.Yellow,
            CardColor.Purple
        };

        foreach (CardColor color in colors)
        {
            for (int number = 1; number <= 12; number++)
            {
                cards.Add(new CardData(color, number));
            }
        }

        cards.Add(new CardData(CardType.Gulliver));

        for (int i = 0; i < 2; i++)
        {
            cards.Add(new CardData(CardType.Lilliput));
            cards.Add(new CardData(CardType.Brobdingnag));
        }

        return cards;
    }

    public static List<List<CardData>> DealHands(
        int playerCount, out List<CardData> excludedCards)
    {
        int cardsPerPlayer;

        switch (playerCount)
        {
            case 3: cardsPerPlayer = 14; break;
            case 4: cardsPerPlayer = 13; break;
            case 5: cardsPerPlayer = 13; break;
            case 6: cardsPerPlayer = 10; break;
            case 7: cardsPerPlayer = 9; break;
            default:
                throw new System.ArgumentOutOfRangeException(
                    nameof(playerCount), "플레이 인원은 3~7명이어야 합니다.");
        }

        List<CardData> cards = CreateDeck();

        if (playerCount <= 4)
        {
            cards.RemoveAll(card => card.Color == CardColor.Purple);
        }

        Shuffle(cards);

        var hands = new List<List<CardData>>();

        for (int player = 0; player < playerCount; player++)
        {
            hands.Add(new List<CardData>());
        }

        int nextCard = 0;

        for (int round = 0; round < cardsPerPlayer; round++)
        {
            for (int player = 0; player < playerCount; player++)
            {
                hands[player].Add(cards[nextCard]);
                nextCard++;
            }
        }

        excludedCards = cards.GetRange(nextCard, cards.Count - nextCard);
        return hands;
    }
    public static void Shuffle(List<CardData> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);

            CardData temp = cards[i];
            cards[i] = cards[randomIndex];
            cards[randomIndex] = temp;
        }
    }
}