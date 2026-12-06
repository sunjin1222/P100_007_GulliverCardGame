using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text cornerNumberText;
    [SerializeField] private Image centerSymbol;
    [SerializeField] private Image cornerSymbol;
    [SerializeField] private Image specialMark;
    [SerializeField] private Sprite lilliputSymbol;
    [SerializeField] private Sprite brobdingnagSymbol;
    [SerializeField] private Sprite gulliverSymbol;
    [SerializeField] private Color normalBackgroundColor = new Color(0.96f, 0.90f, 0.75f);
    [SerializeField] private Color specialNumberColor = new Color(0.075f, 0.125f, 0.22f);
    [SerializeField] private CardSuitStyle[] suitStyles = new CardSuitStyle[0];

    [System.Serializable]
    private struct CardSuitStyle
    {
        public CardColor color;
        public Sprite symbol;
        public Color numberColor;
    }

    public CardData Data { get; private set; }
    public bool IsSelected { get; private set; }
    public event System.Action<CardView> Clicked;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (Clicked != null)
        {
            Clicked.Invoke(this);
        }
        else
        {
            SetSelected(!IsSelected);
        }
    }

    public void SetSelected(bool selected)
    {
        if (IsSelected == selected)
        {
            return;
        }

        IsSelected = selected;
        RectTransform rect = (RectTransform)transform;
        rect.anchoredPosition += new Vector2(0f, IsSelected ? 20f : -20f);
    }

    public void SetCard(CardData card)
    {
        Data = card;
        Sprite symbol = null;
        Color numberColor = specialNumberColor;
        background.color = normalBackgroundColor;

        if (card.Type == CardType.Normal)
        {
            cornerNumberText.text = card.Number.ToString();

            foreach (CardSuitStyle style in suitStyles)
            {
                if (style.color != card.Color) continue;
                symbol = style.symbol;
                numberColor = style.numberColor;
                break;
            }
        }
        else
        {
            switch (card.Type)
            {
                case CardType.Gulliver:
                    symbol = gulliverSymbol;
                    cornerNumberText.text = "G";
                    break;
                case CardType.Lilliput:
                    symbol = lilliputSymbol;
                    cornerNumberText.text = "L";
                    break;
                case CardType.Brobdingnag:
                    symbol = brobdingnagSymbol;
                    cornerNumberText.text = "B";
                    break;
            }
        }

        centerSymbol.sprite = symbol;
        cornerSymbol.sprite = symbol;
        centerSymbol.enabled = symbol != null;
        cornerSymbol.enabled = symbol != null;
        specialMark.enabled = card.Type != CardType.Normal && symbol != null;
        cornerNumberText.gameObject.SetActive(card.Type == CardType.Normal || symbol == null);
        cornerNumberText.color = numberColor;
    }
}
