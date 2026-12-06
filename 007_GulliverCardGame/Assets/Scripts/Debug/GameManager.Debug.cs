#if UNITY_EDITOR
using System.Collections.Generic;

public partial class GameManager
{
    public bool DebugEmptyHumanHand()
    {
        if (!CanHumanAct) return false;
        List<CardData> hand = playerHands[HumanPlayerIndex];

        if (CurrentTurn == TurnType.Giant)
        {
            // Keep one legal submission so every seat still participates in the trick.
            CardData card = hand.Find(held => GiantRules.CanPlay(held, hand, LeadColor));
            hand.Clear();
            hand.Add(card);
            return TrySubmitCards(new[] { card }, out _);
        }

        tableCards.Clear();
        tableCards.AddRange(hand);
        hand.Clear();
        lastDwarfPlayerIndex = HumanPlayerIndex;
        LastPenaltyPlayerIndex = -1;
        AdvancePlayer();
        CardsSubmitted?.Invoke();
        NotifyStateChanged();
        return true;
    }
}
#endif
