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
    [SerializeField] private Font koreanFont;

    private readonly List<CardView> exampleCards = new List<CardView>();
    private TMP_FontAsset fontAsset;
    private int currentPage;

    private readonly string[] titles =
    {
        "하나의 손패, 두 개의 나라",
        "난쟁이 나라: 손패를 줄이세요",
        "거인 나라: 카드 회수를 피하세요",
        "특수 카드의 능력"
    };

    private readonly string[] descriptions =
    {
        "난쟁이 나라와 거인 나라를 번갈아 플레이합니다.\n" +
        "난쟁이 나라에서는 손패를 줄이고, 거인 나라에서는 카드를 가져오지 않도록 버티세요.\n\n" +
        "한 나라의 판정이 모두 끝났을 때 손패가 없는 플레이어가 있으면 게임이 종료됩니다.\n" +
        "거인 나라에서는 벌칙 카드를 가져간 뒤 손패를 확인합니다.\n" +
        "동시에 손패를 비웠다면 공동 승리합니다.\n\n" +
        "남은 카드는 한 장당 -1점입니다. 이번 데모는 1라운드로 진행합니다.",

        "카드 한 장 또는 같은 숫자 여러 장을 낼 수 있습니다.\n" +
        "이전보다 장수가 많거나, 같은 장수라면 숫자가 높아야 합니다.\n\n" +
        "패스해도 다음 차례에 다시 낼 수 있습니다. 첫 제출 전에는 패스할 수 없습니다.\n" +
        "다른 사람들이 연속으로 패스해 마지막 제출자에게 차례가 돌아오면 종료됩니다.\n\n" +
        "사용한 카드는 버립니다. 손패가 빈 사람이 없다면\n" +
        "마지막 제출자가 거인 나라를 시작합니다.",

        "모두 카드 1장씩 냅니다. 처음 나온 일반 카드의 색이 기준 색입니다.\n" +
        "기준 색 일반 카드가 있다면 그 색 또는 모든 색인 특수 카드를 내세요.\n\n" +
        "기준과 다른 색의 일반 카드가 있다면 그중 가장 낮은 숫자가 벌칙!\n" +
        "다른 색이 없다면 전체에서 가장 낮은 숫자가 벌칙을 받습니다.\n" +
        "동점이면 나중에 낸 사람이 벌칙을 받습니다.\n\n" +
        "벌칙을 받은 사람은 나온 카드 전부를 손패로 가져가고, 다음 난쟁이 나라를 시작합니다.\n" +
        "특수 카드만 나왔다면 전체에서 가장 낮은 숫자로 판정합니다.",

        "소인국 (L)\n" +
        "난쟁이: 단독은 0, 일반 카드와 묶으면 그 숫자를 따릅니다. / 거인: 모든 색, 0\n\n" +
        "거인국 (B)\n" +
        "난쟁이: 13으로 사용합니다. / 거인: 모든 색, 13\n\n" +
        "걸리버 (G)\n" +
        "난쟁이: 단독은 13, 일반 카드와 묶으면 그 숫자를 따릅니다. / 거인: 모든 색, 13\n\n" +
        "특수 카드만 여러 장 묶어서 낼 수는 없습니다. 한 장씩 내는 것은 가능합니다."
    };

    private readonly string[] examples =
    {
        "난쟁이 나라 → 거인 나라 → 난쟁이 나라 → …",
        "7 두 장 위에는 9 두 장 또는 3 세 장을 낼 수 있습니다.",
        "빨강 8 → 빨강 3 → 파랑 6 → 파랑 2: 파랑 2가 전부 가져갑니다.",
        "7 + 소인국 = 7 두 장 / 7 + 걸리버 = 7 두 장"
    };

    private void Awake()
    {
        fontAsset = TMP_FontAsset.CreateFontAsset(koreanFont);
        fontAsset.isMultiAtlasTexturesEnabled = true;

        foreach (TMP_Text text in tutorialPanel.GetComponentsInChildren<TMP_Text>(true))
        {
            text.font = fontAsset;
        }
    }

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
        currentPage = 0;
        tutorialPanel.SetActive(true);
        tutorialPanel.transform.SetAsLastSibling();
        Render();
    }

    private void Close()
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
        if (currentPage < titles.Length - 1)
        {
            currentPage++;
            Render();
        }
    }

    private void Render()
    {
        titleText.text = titles[currentPage];
        descriptionText.text = descriptions[currentPage];
        exampleText.text = examples[currentPage];
        pageText.text = $"{currentPage + 1} / {titles.Length}";
        previousButton.interactable = currentPage > 0;
        nextButton.interactable = currentPage < titles.Length - 1;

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
                return new CardData[0];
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
        float spacing = exampleCards.Count > 1
            ? Mathf.Min(140f, Mathf.Max(0f, exampleArea.rect.width - 77f) / (exampleCards.Count - 1))
            : 0f;

        for (int i = 0; i < exampleCards.Count; i++)
        {
            RectTransform rect = (RectTransform)exampleCards[i].transform;
            rect.localScale = Vector3.one * 0.55f;
            rect.anchoredPosition = new Vector2(
                (i - (exampleCards.Count - 1) * 0.5f) * spacing,
                currentPage == 2 && i == 3 ? 20f : 0f);
        }
    }

    private void OnDestroy()
    {
        if (openButton != null) openButton.onClick.RemoveListener(Open);
        if (previousButton != null) previousButton.onClick.RemoveListener(Previous);
        if (nextButton != null) nextButton.onClick.RemoveListener(Next);
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);

        if (fontAsset != null)
        {
            foreach (Texture2D atlas in fontAsset.atlasTextures) Destroy(atlas);
            Destroy(fontAsset.material);
            Destroy(fontAsset);
        }
    }
}
