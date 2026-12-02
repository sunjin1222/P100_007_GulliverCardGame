using UnityEngine;

public class DeckCheck : MonoBehaviour
{
    private void Start()
    {
        var cards = DeckFactory.CreateDeck();
        var originalCards = cards.ToArray();

        DeckFactory.Shuffle(cards);

        bool cardsPreserved = cards.Count == originalCards.Length;

        foreach (CardData card in originalCards)
        {
            cardsPreserved &= cards.Contains(card);
        }

        Debug.Assert(cardsPreserved, "셔플 중 카드가 누락되거나 중복되었습니다.");

        for (int i = 0; i < 10; i++)
        {
            CardData card = cards[i];
            Debug.Log($"{i + 1}번째: {card.Type}, {card.Color}, {card.Number}");
        }

        int normal = 0;
        int gulliver = 0;
        int lilliput = 0;
        int brobdingnag = 0;

        foreach (CardData card in cards)
        {
            switch (card.Type)
            {
                case CardType.Normal:
                    normal++;
                    break;
                case CardType.Gulliver:
                    gulliver++;
                    break;
                case CardType.Lilliput:
                    lilliput++;
                    break;
                case CardType.Brobdingnag:
                    brobdingnag++;
                    break;
            }
        }

        Debug.Log(
            $"총 {cards.Count}장 | 일반 {normal}장 | " +
            $"걸리버 {gulliver}장 | 소인국 {lilliput}장 | " +
            $"거인국 {brobdingnag}장"
        );

        Debug.Assert(
            cards.Count == 65 &&
            normal == 60 &&
            gulliver == 1 &&
            lilliput == 2 &&
            brobdingnag == 2,
            "카드 구성이 규칙과 다릅니다."
        );

        int[] expectedHandCounts = { 14, 13, 13, 10, 9 };
        int[] expectedExcludedCounts = { 11, 1, 0, 5, 2 };

        for (int playerCount = 3; playerCount <= 7; playerCount++)
        {
            var hands = DeckFactory.DealHands(playerCount, out var excludedCards);
            var uniqueCards = new System.Collections.Generic.HashSet<CardData>();
            bool validDeal = hands.Count == playerCount;

            foreach (var hand in hands)
            {
                validDeal &= hand.Count == expectedHandCounts[playerCount - 3];

                foreach (CardData card in hand)
                {
                    validDeal &= uniqueCards.Add(card);
                    validDeal &= playerCount > 4 || card.Color != CardColor.Purple;
                }
            }

            foreach (CardData card in excludedCards)
            {
                validDeal &= uniqueCards.Add(card);
                validDeal &= playerCount > 4 || card.Color != CardColor.Purple;
            }

            validDeal &= excludedCards.Count == expectedExcludedCounts[playerCount - 3];
            validDeal &= uniqueCards.Count == (playerCount <= 4 ? 53 : 65);

            Debug.Assert(validDeal, $"{playerCount}인 카드 분배가 규칙과 다릅니다.");
            Debug.Log(
                $"{playerCount}인: 각 {hands[0].Count}장 | " +
                $"남는 카드 {excludedCards.Count}장 | " +
                $"색 제외 {(playerCount <= 4 ? 12 : 0)}장"
            );
        }
    }
}