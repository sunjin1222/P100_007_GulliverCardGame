using System;
using System.Collections.Generic;

public static class CardAI
{
    // An empty result means pass. Only the supplied hand and public table are used.
    public static List<CardData> ChooseDwarfCards(
        IReadOnlyList<CardData> hand, IReadOnlyList<CardData> previous)
    {
        if (hand == null)
        {
            throw new ArgumentNullException(nameof(hand));
        }

        if (previous == null)
        {
            throw new ArgumentNullException(nameof(previous));
        }

        foreach (CardData card in hand)
        {
            if (card == null)
            {
                throw new ArgumentException("Hand contains a null card.", nameof(hand));
            }
        }

        if (DwarfRules.CanBeat(hand, previous))
        {
            return new List<CardData>(hand);
        }

        List<CardData> best = null;
        Dictionary<int, List<CardData>> groups = new Dictionary<int, List<CardData>>();
        List<CardData> wildcards = new List<CardData>();

        foreach (CardData card in hand)
        {
            Consider(new List<CardData> { card }, previous, ref best);

            if (card.Type == CardType.Normal)
            {
                if (!groups.TryGetValue(card.Number, out List<CardData> group))
                {
                    group = new List<CardData>();
                    groups.Add(card.Number, group);
                }

                group.Add(card);
            }
            else if (card.Type == CardType.Lilliput || card.Type == CardType.Gulliver)
            {
                wildcards.Add(card);
            }
        }

        foreach (List<CardData> group in groups.Values)
        {
            List<CardData> options = new List<CardData>(group);
            options.AddRange(wildcards);
            ExploreGroup(options, 0, new List<CardData>(), previous, ref best);
        }

        return best ?? new List<CardData>();
    }

    // Risk is based only on visible cards, not future opponent plays.
    public static CardData ChooseGiantCard(
        IReadOnlyList<CardData> hand,
        IReadOnlyList<CardData> trick,
        CardColor leadColor)
    {
        if (hand == null)
        {
            throw new ArgumentNullException(nameof(hand));
        }

        if (trick == null)
        {
            throw new ArgumentNullException(nameof(trick));
        }

        foreach (CardData card in hand)
        {
            if (card == null)
            {
                throw new ArgumentException("Hand contains a null card.", nameof(hand));
            }
        }

        foreach (CardData card in trick)
        {
            if (card == null)
            {
                throw new ArgumentException("Trick contains a null card.", nameof(trick));
            }
        }

        CardData best = null;
        int bestRisk = int.MaxValue;
        int bestCost = int.MaxValue;

        foreach (CardData card in hand)
        {
            if (!GiantRules.CanPlay(card, hand, leadColor))
            {
                continue;
            }

            List<CardData> simulated = new List<CardData>(trick);
            simulated.Add(card);
            CardColor simulatedLead = leadColor;

            if (simulatedLead == CardColor.None && card.Type == CardType.Normal)
            {
                simulatedLead = card.Color;
            }

            int penaltyIndex = GiantRules.GetPenaltyIndex(simulated, simulatedLead);
            int risk = penaltyIndex == simulated.Count - 1 ? 1 : 0;
            int cost = GetPreservationCost(card, hand);

            if (best == null || risk < bestRisk ||
                (risk == bestRisk && cost < bestCost))
            {
                best = card;
                bestRisk = risk;
                bestCost = cost;
            }
        }

        return best;
    }

    private static int GetPreservationCost(
        CardData card, IReadOnlyList<CardData> hand)
    {
        if (card.Type == CardType.Lilliput || card.Type == CardType.Gulliver)
        {
            return hand.Count + 1;
        }

        if (card.Type == CardType.Brobdingnag)
        {
            return 1;
        }

        int count = 0;

        foreach (CardData held in hand)
        {
            if (held.Type == CardType.Normal && held.Number == card.Number)
            {
                count++;
            }
        }

        return count;
    }

    private static void ExploreGroup(List<CardData> options, int index,
        List<CardData> selected, IReadOnlyList<CardData> previous,
        ref List<CardData> best)
    {
        if (index == options.Count)
        {
            Consider(selected, previous, ref best);
            return;
        }

        ExploreGroup(options, index + 1, selected, previous, ref best);
        selected.Add(options[index]);
        ExploreGroup(options, index + 1, selected, previous, ref best);
        selected.RemoveAt(selected.Count - 1);
    }

    private static void Consider(List<CardData> candidate,
        IReadOnlyList<CardData> previous, ref List<CardData> best)
    {
        if (DwarfRules.CanBeat(candidate, previous) &&
            (best == null || IsBetter(candidate, best, previous.Count)))
        {
            best = new List<CardData>(candidate);
        }
    }

    private static bool IsBetter(List<CardData> candidate,
        List<CardData> best, int previousCount)
    {
        bool sameCount = previousCount > 0 && candidate.Count == previousCount;
        bool bestSameCount = previousCount > 0 && best.Count == previousCount;

        if (sameCount != bestSameCount)
        {
            return sameCount;
        }

        if (candidate.Count != best.Count)
        {
            return candidate.Count < best.Count;
        }

        int number = DwarfRules.GetNumber(candidate);
        int bestNumber = DwarfRules.GetNumber(best);

        if (number != bestNumber)
        {
            return number < bestNumber;
        }

        return CountSpecialCards(candidate) < CountSpecialCards(best);
    }

    private static int CountSpecialCards(List<CardData> cards)
    {
        int count = 0;

        foreach (CardData card in cards)
        {
            if (card.Type != CardType.Normal)
            {
                count++;
            }
        }

        return count;
    }
}
