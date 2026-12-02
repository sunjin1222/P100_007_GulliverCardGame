using UnityEngine;

public class CardViewCheck : MonoBehaviour
{
    [SerializeField] private CardView cardView;

    private void Start()
    {
        CardData card = new CardData(CardColor.Purple, 7);
        cardView.SetCard(card);
    }
}
