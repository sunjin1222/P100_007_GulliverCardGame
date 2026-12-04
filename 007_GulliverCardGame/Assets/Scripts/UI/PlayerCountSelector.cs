using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCountSelector : MonoBehaviour
{
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private TMP_Text playerCountText;

    public int SelectedPlayerCount { get; private set; } = 4;

    private void Start()
    {
        leftButton.onClick.AddListener(SelectPrevious);
        rightButton.onClick.AddListener(SelectNext);
        RefreshText();
    }

    private void SelectPrevious()
    {
        SelectedPlayerCount = SelectedPlayerCount == 3
            ? 5
            : SelectedPlayerCount - 1;

        RefreshText();
    }

    private void SelectNext()
    {
        SelectedPlayerCount = SelectedPlayerCount == 5
            ? 3
            : SelectedPlayerCount + 1;

        RefreshText();
    }

    private void RefreshText()
    {
        playerCountText.text = $"{SelectedPlayerCount} Players";
    }

    private void OnDestroy()
    {
        if (leftButton != null)
        {
            leftButton.onClick.RemoveListener(SelectPrevious);
        }

        if (rightButton != null)
        {
            rightButton.onClick.RemoveListener(SelectNext);
        }
    }
}
