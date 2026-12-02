using TMPro;
using UnityEngine;

public class OpponentView : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private RectTransform cardsArea;
    [SerializeField] private RectTransform cardBackTemplate;

    private const int MaxVisibleCards = 10;
    private readonly RectTransform[] cardBacks =
        new RectTransform[MaxVisibleCards];

    private void Awake()
    {
        cardBackTemplate.gameObject.SetActive(false);

        for (int i = 0; i < cardBacks.Length; i++)
        {
            cardBacks[i] = Instantiate(
                cardBackTemplate, cardsArea, false);
        }
    }

    public void Render(int playerIndex, int cardCount, bool isCurrentTurn)
    {
        nameText.text = $"AI {playerIndex}";
        nameText.color = isCurrentTurn ? Color.yellow : Color.white;
        countText.text = $"{cardCount} cards";

        int visibleCount = Mathf.Clamp(cardCount, 0, MaxVisibleCards);
        float cardWidth = cardBackTemplate.rect.width;
        float spacing = visibleCount > 1
            ? Mathf.Min(
                24f,
                Mathf.Max(0f, cardsArea.rect.width - cardWidth)
                    / (visibleCount - 1))
            : 0f;

        for (int i = 0; i < cardBacks.Length; i++)
        {
            bool visible = i < visibleCount;
            cardBacks[i].gameObject.SetActive(visible);

            if (visible)
            {
                cardBacks[i].anchoredPosition = new Vector2(
                    (i - (visibleCount - 1) * 0.5f) * spacing,
                    0f);
            }
        }
    }
}
