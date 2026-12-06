using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialView : MonoBehaviour
{
    [SerializeField] private Button openButton;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text exampleText;
    [SerializeField] private TMP_Text pageText;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private RectTransform exampleArea;
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private TutorialContent content;
    [SerializeField, Min(0.1f)] private float exampleCardScale = 0.75f;
    [SerializeField, Min(0f)] private float exampleCardGap = 24f;

    private readonly List<CardView> exampleCards = new List<CardView>();
    private int currentPage;

    private void Start()
    {
        openButton.onClick.AddListener(Open);
        previousButton.onClick.AddListener(Previous);
        nextButton.onClick.AddListener(Next);
        closeButton.onClick.AddListener(Close);
        tutorialPanel.SetActive(false);
    }

    private void Open()
    {
        if (content == null || content.PageCount == 0)
        {
            Debug.LogError("튜토리얼 설명 에셋과 페이지를 설정해주세요.", this);
            return;
        }

        currentPage = 0;
        tutorialPanel.SetActive(true);
        tutorialPanel.transform.SetAsLastSibling();
        Render();
    }

    public void Close()
    {
        tutorialPanel.SetActive(false);
    }

    private void Previous()
    {
        if (currentPage > 0)
        {
            currentPage--;
            Render();
        }
    }

    private void Next()
    {
        if (currentPage < content.PageCount - 1)
        {
            currentPage++;
            Render();
        }
    }

    private void Render()
    {
        TutorialPage page = content.GetPage(currentPage);
        titleText.text = page.title;
        descriptionText.text = page.description;
        exampleText.text = page.example;
        pageText.text = $"{currentPage + 1} / {content.PageCount}";
        previousButton.interactable = currentPage > 0;
        nextButton.interactable = currentPage < content.PageCount - 1;

        foreach (CardView card in exampleCards)
        {
            card.gameObject.SetActive(false);
            Destroy(card.gameObject);
        }

        exampleCards.Clear();

        foreach (CardData data in GetExampleCards())
        {
            CardView card = Instantiate(cardPrefab, exampleArea, false);
            card.SetCard(data);
            card.enabled = false;
            exampleCards.Add(card);
        }

        LayoutExamples();
    }

    private CardData[] GetExampleCards()
    {
        switch (currentPage)
        {
            case 1:
                return new[]
                {
                    new CardData(CardColor.Red, 7), new CardData(CardColor.Blue, 7),
                    new CardData(CardColor.Green, 9), new CardData(CardColor.Yellow, 9),
                    new CardData(CardColor.Red, 3), new CardData(CardColor.Blue, 3),
                    new CardData(CardColor.Green, 3)
                };
            case 2:
                return new[]
                {
                    new CardData(CardColor.Red, 8), new CardData(CardColor.Red, 3),
                    new CardData(CardColor.Blue, 6), new CardData(CardColor.Blue, 2)
                };
            case 3:
                return new[]
                {
                    new CardData(CardType.Lilliput), new CardData(CardType.Brobdingnag),
                    new CardData(CardType.Gulliver)
                };
            default:
                return new[]
                {
                    new CardData(CardColor.Red, 7), new CardData(CardColor.Blue, 9),
                    new CardData(CardType.Gulliver)
                };
        }
    }

    private void OnRectTransformDimensionsChange()
    {
        if (exampleArea != null)
        {
            LayoutExamples();
        }
    }

    private void LayoutExamples()
    {
        if (exampleCards.Count == 0) return;

        int rows = currentPage == 1 ? 3 : currentPage == 2 ? 2 : 1;
        int columns = currentPage == 2 ? 2 : 3;
        Rect cardRect = ((RectTransform)cardPrefab.transform).rect;
        float gap = Mathf.Min(exampleCardGap,
            Mathf.Min(exampleArea.rect.width, exampleArea.rect.height) * 0.05f);
        float scale = Mathf.Max(0f, Mathf.Min(exampleCardScale,
            Mathf.Min(
                (exampleArea.rect.width - gap * (columns - 1)) / (cardRect.width * columns),
                (exampleArea.rect.height - gap * (rows - 1)) / (cardRect.height * rows))));
        float spacingX = cardRect.width * scale + gap;
        float spacingY = cardRect.height * scale + gap;

        for (int i = 0; i < exampleCards.Count; i++)
        {
            int row = currentPage == 1 ? (i < 2 ? 0 : i < 4 ? 1 : 2)
                : currentPage == 2 ? i / 2 : 0;
            int column = currentPage == 1 ? (i < 4 ? i % 2 : i - 4)
                : currentPage == 2 ? i % 2 : i;
            int rowCount = currentPage == 1 ? (row == 2 ? 3 : 2)
                : currentPage == 2 ? 2 : exampleCards.Count;

            RectTransform rect = (RectTransform)exampleCards[i].transform;
            rect.localScale = Vector3.one * scale;
            rect.anchoredPosition = new Vector2(
                (column - (rowCount - 1) * 0.5f) * spacingX,
                ((rows - 1) * 0.5f - row) * spacingY);
        }
    }

    private void OnDestroy()
    {
        if (openButton != null) openButton.onClick.RemoveListener(Open);
        if (previousButton != null) previousButton.onClick.RemoveListener(Previous);
        if (nextButton != null) nextButton.onClick.RemoveListener(Next);
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
    }
}
