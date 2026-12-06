using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultRowView : MonoBehaviour
{
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text remainingCardsText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Image background;
    [SerializeField] private string rankFormat;
    [SerializeField] private string tiedRankFormat;
    [SerializeField] private string humanLabel;
    [SerializeField] private string aiFormat;
    [SerializeField] private string cardsFormat;
    [SerializeField] private string scoreFormat;
    [SerializeField] private Color humanRowColor = new Color(0.075f, 0.125f, 0.22f, 0.1f);

    public void SetResult(PlayerResult result, int humanPlayerIndex, bool tied)
    {
        bool human = result.PlayerIndex == humanPlayerIndex;
        rankText.text = string.Format(tied ? tiedRankFormat : rankFormat, result.Rank);
        playerNameText.text = human ? humanLabel : string.Format(aiFormat, result.PlayerIndex);
        remainingCardsText.text = string.Format(cardsFormat, result.RemainingCards);
        scoreText.text = string.Format(scoreFormat, result.RoundScore);
        Color color = humanRowColor;
        if (!human) color.a = 0f;
        background.color = color;
    }
}
