using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private TMP_Text cornerNumberText;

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

    private void SetNumberText(string text)
    {
        numberText.text = text;
        cornerNumberText.text = text;
    }

    public void SetCard(CardData card)
    {
        Data = card;
        if (card.Type != CardType.Normal)
        {
            background.color = Color.white;

            switch (card.Type)
            {
                case CardType.Gulliver:
                    SetNumberText("G");
                    break;
                case CardType.Lilliput:
                    SetNumberText("L");
                    break;
                case CardType.Brobdingnag:
                    SetNumberText("B");
                    break;
            }

            return;
        }

        SetNumberText(card.Number.ToString());

        switch (card.Color)
        {
            case CardColor.Red:
                background.color = Color.red;
                break;
            case CardColor.Blue:
                background.color = Color.blue;
                break;
            case CardColor.Green:
                background.color = Color.green;
                break;
            case CardColor.Yellow:
                background.color = Color.yellow;
                break;
            case CardColor.Purple:
                background.color = new Color(0.65f, 0.35f, 0.85f);
                break;
        }
    }
}
