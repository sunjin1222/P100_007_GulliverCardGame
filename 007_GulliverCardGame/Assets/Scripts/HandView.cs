using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine;

public class HandView : MonoBehaviour
{
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button passButton;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private RectTransform tableArea;
    private List<CardData> playerHand;
    private readonly List<CardView> tableCards = new List<CardView>();
    private readonly List<CardView> cards = new List<CardView>();

    private void Start()
    {
        gameManager.TurnChanged += OnTurnChanged;
        gameManager.CurrentPlayerChanged += OnCurrentPlayerChanged;
        submitButton.onClick.AddListener(SubmitSelected);
        passButton.onClick.AddListener(gameManager.PassDwarfTurn);
        ShowHand(gameManager.CurrentPlayerIndex);
    }

    private void OnCurrentPlayerChanged(int playerIndex)
    {
        ShowHand(playerIndex);
    }

    private void ShowHand(int playerIndex)
    {
        foreach (CardView card in cards)
        {
            card.Clicked -= OnCardClicked;
            card.gameObject.SetActive(false);
            Destroy(card.gameObject);
        }

        cards.Clear();
        playerHand = gameManager.PlayerHands[playerIndex];

        foreach (CardData data in playerHand)
        {
            CardView card = Instantiate(cardPrefab, transform, false);
            card.SetCard(data);
            cards.Add(card);
            card.Clicked += OnCardClicked;
            card.transform.localScale = Vector3.one * 0.7f;
        }

        ArrangeCards(cards);
        UpdateTurnMessage();
        Debug.Log($"플레이어 {playerIndex + 1}: 손패 {playerHand.Count}장");
    }

    private void UpdateTurnMessage()
    {
        passButton.interactable =
            gameManager.CurrentTurn == TurnType.Dwarf && gameManager.HasDwarfPlay;

        string turnMessage = gameManager.CurrentTurn == TurnType.Dwarf
            ? "Dwarf: select matching numbers, then Play."
            : "Giant: play one card; follow the lead color.";
        statusText.text = $"Player {gameManager.CurrentPlayerIndex + 1} | {turnMessage}";
    }

    private void OnCardClicked(CardView card)
    {
        if (gameManager.IsRoundOver)
        {
            return;
        }

        bool selected = !card.IsSelected;

        if (selected && gameManager.CurrentTurn == TurnType.Giant)
        {
            ClearSelection();
        }

        card.SetSelected(selected);
    }

    private void OnTurnChanged(TurnType turn)
    {
        ClearSelection();
        ClearTable();
        UpdateTurnMessage();
    }

    public void SubmitSelected()
    {
        if (gameManager.IsRoundOver)
        {
            return;
        }

        if (gameManager.CurrentTurn == TurnType.Giant)
        {
            SubmitGiantSelected();
            return;
        }

        List<CardView> selected = cards.FindAll(card => card.IsSelected);

        if (selected.Count == 0)
        {
            statusText.text = "Select at least one card.";
            return;
        }

        foreach (CardView card in selected)
        {
            if (card.Data.Type != CardType.Normal)
            {
                statusText.text = "Special cards need a declaration (not available yet).";
                return;
            }

            if (card.Data.Number != selected[0].Data.Number)
            {
                statusText.text = "Select cards with the same number.";
                return;
            }
        }

        if (tableCards.Count > 0)
        {
            int previousCount = tableCards.Count;
            int previousNumber = tableCards[0].Data.Number;
            int selectedNumber = selected[0].Data.Number;

            bool moreCards = selected.Count > previousCount;
            bool sameCountAndHigher =
                selected.Count == previousCount &&
                selectedNumber > previousNumber;

            if (!moreCards && !sameCountAndHigher)
            {
                statusText.text =
                    "Play more cards, or the same count with a higher number.";
                return;
            }
        }

        ClearTable();

        foreach (CardView card in selected)
        {
            card.SetSelected(false);
            card.Clicked -= OnCardClicked;
            cards.Remove(card);
            playerHand.Remove(card.Data);
            card.transform.SetParent(tableArea, false);
            card.enabled = false;
            tableCards.Add(card);
        }

        ArrangeCards(tableCards);
        gameManager.CompleteDwarfPlay();
    }

    private void SubmitGiantSelected()
    {
        List<CardView> selected = cards.FindAll(
            card => card.IsSelected);

        if (selected.Count != 1)
        {
            statusText.text = "Select exactly one card.";
            return;
        }

        CardView card = selected[0];

        if (!gameManager.TryPlayGiantCard(card.Data, out string error))
        {
            statusText.text = error;
            return;
        }

        card.SetSelected(false);
        card.Clicked -= OnCardClicked;
        cards.Remove(card);
        card.transform.SetParent(tableArea, false);
        card.enabled = false;
        tableCards.Add(card);

        ArrangeCards(cards);
        ArrangeCards(tableCards);

        if (gameManager.GiantCards.Count < gameManager.PlayerHands.Count)
        {
            gameManager.AdvancePlayer();
        }
        else
        {
            int penaltyPlayer = gameManager.ResolveGiantTrick();
            statusText.text =
                $"Player {penaltyPlayer + 1} takes the trick. " +
                "Dwarf: select matching numbers, then Play.";
        }
    }

    private void ArrangeCards(List<CardView> views)
    {
        for (int i = 0; i < views.Count; i++)
        {
            RectTransform rect = (RectTransform)views[i].transform;
            rect.anchoredPosition = new Vector2(
                (i - (views.Count - 1) * 0.5f) * 106f, 0f);
        }
    }

    private void ClearSelection()
    {
        foreach (CardView card in cards)
        {
            card.SetSelected(false);
        }
    }

    private void ClearTable()
    {
        foreach (CardView card in tableCards)
        {
            Destroy(card.gameObject);
        }

        tableCards.Clear();
    }

    private void OnDestroy()
    {
        if (passButton != null && gameManager != null)
        {
            passButton.onClick.RemoveListener(gameManager.PassDwarfTurn);
        }

        if (submitButton != null)
        {
            submitButton.onClick.RemoveListener(SubmitSelected);
        }

        if (gameManager != null)
        {
            gameManager.TurnChanged -= OnTurnChanged;
            gameManager.CurrentPlayerChanged -= OnCurrentPlayerChanged;
        }

        foreach (CardView card in cards)
        {
            if (card != null)
            {
                card.Clicked -= OnCardClicked;
            }
        }
    }
}
