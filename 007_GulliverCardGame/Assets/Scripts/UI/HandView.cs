using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandView : MonoBehaviour
{
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button passButton;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private RectTransform tableArea;
    [SerializeField] private RectTransform humanPlayedCardArea;
    [SerializeField] private OpponentTableView opponentTableView;
    [SerializeField, Min(0f)] private float defaultSpacing = 80f;

    private readonly List<CardView> handViews = new List<CardView>();
    private readonly List<CardView> tableViews = new List<CardView>();

    private void Start()
    {
        gameManager.StateChanged += Render;
        submitButton.onClick.AddListener(SubmitSelected);
        passButton.onClick.AddListener(Pass);
        Render();
    }

    private void Render()
    {
        RenderCards(gameManager.GetHand(gameManager.HumanPlayerIndex),
            transform, handViews, true);
        RenderTableCards();

        submitButton.interactable = gameManager.CanHumanAct;
        passButton.interactable = gameManager.CanHumanAct &&
            gameManager.CurrentTurn == TurnType.Dwarf && gameManager.HasDwarfPlay;

        if (gameManager.IsRoundOver)
        {
            statusText.text = "Round complete.";
            return;
        }

        if (gameManager.IsGiantResolutionPending)
        {
            statusText.text = "All cards played. Resolving trick...";
            return;
        }

        string penaltyMessage = gameManager.LastPenaltyPlayerIndex >= 0
            ? $"Player {gameManager.LastPenaltyPlayerIndex + 1} takes the trick. "
            : "";
        string turnMessage = gameManager.CurrentTurn == TurnType.Dwarf
            ? "Dwarf: select matching numbers, then Play."
            : "Giant: play one card; follow the lead color.";
        statusText.text = penaltyMessage +
            $"Player {gameManager.CurrentPlayerIndex + 1} | {turnMessage}";
    }

    private void RenderTableCards()
    {
        if (gameManager.CurrentTurn == TurnType.Dwarf || gameManager.PlayerCount > 5)
        {
            RenderCards(gameManager.TableCards, tableArea, tableViews, false);
            return;
        }

        ClearCards(tableViews);

        for (int i = 0; i < gameManager.TableCards.Count; i++)
        {
            int playerIndex = gameManager.GiantPlayerIndices[i];
            RectTransform area = playerIndex == gameManager.HumanPlayerIndex
                ? humanPlayedCardArea
                : opponentTableView.GetPlayedCardArea(playerIndex);

            CardView view = Instantiate(cardPrefab, area, false);
            view.SetCard(gameManager.TableCards[i]);
            view.enabled = false;
            tableViews.Add(view);

            RectTransform rect = (RectTransform)view.transform;
            rect.localScale = Vector3.one * 0.7f;
            rect.anchoredPosition = Vector2.zero;
        }
    }

    private void ClearCards(List<CardView> views)
    {
        foreach (CardView view in views)
        {
            view.Clicked -= OnCardClicked;
            view.gameObject.SetActive(false);
            Destroy(view.gameObject);
        }

        views.Clear();
    }

    private void RenderCards(IReadOnlyList<CardData> data, Transform parent,
        List<CardView> views, bool selectable)
    {
        ClearCards(views);

        for (int i = 0; i < data.Count; i++)
        {
            CardView view = Instantiate(cardPrefab, parent, false);
            view.SetCard(data[i]);
            view.enabled = selectable;
            views.Add(view);

            if (selectable)
            {
                view.Clicked += OnCardClicked;
            }
        }

        LayoutCards(views, (RectTransform)parent);
    }

    private void OnRectTransformDimensionsChange()
    {
        LayoutCards(handViews, (RectTransform)transform);
    }

    private void LayoutCards(List<CardView> views, RectTransform area)
    {
        if (views.Count == 0)
        {
            return;
        }

        const float cardScale = 0.7f;

        float cardWidth =
            ((RectTransform)cardPrefab.transform).rect.width * cardScale;
        float spacing = views.Count > 1
            ? Mathf.Min(
                defaultSpacing,
                Mathf.Max(0f, area.rect.width - cardWidth) / (views.Count - 1))
            : 0f;

        for (int i = 0; i < views.Count; i++)
        {
            RectTransform rect = (RectTransform)views[i].transform;
            rect.localScale = Vector3.one * cardScale;
            rect.anchoredPosition = new Vector2(
                (i - (views.Count - 1) * 0.5f) * spacing,
                views[i].IsSelected ? 20f : 0f);
        }
    }

    private void OnCardClicked(CardView card)
    {
        if (!gameManager.CanHumanAct)
        {
            return;
        }

        bool selected = !card.IsSelected;

        if (selected && gameManager.CurrentTurn == TurnType.Giant)
        {
            foreach (CardView view in handViews)
            {
                view.SetSelected(false);
            }
        }

        card.SetSelected(selected);
    }

    public void SubmitSelected()
    {
        if (!gameManager.CanHumanAct)
        {
            return;
        }

        List<CardData> selected = handViews.FindAll(view => view.IsSelected)
            .ConvertAll(view => view.Data);

        if (!gameManager.TrySubmitCards(selected, out string error))
        {
            statusText.text = error;
        }
    }

    private void Pass()
    {
        if (!gameManager.CanHumanAct)
        {
            return;
        }

        if (!gameManager.TryPass(out string error))
        {
            statusText.text = error;
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.StateChanged -= Render;
        }

        if (submitButton != null)
        {
            submitButton.onClick.RemoveListener(SubmitSelected);
        }

        if (passButton != null)
        {
            passButton.onClick.RemoveListener(Pass);
        }

        foreach (CardView view in handViews)
        {
            if (view != null)
            {
                view.Clicked -= OnCardClicked;
            }
        }
    }
}
