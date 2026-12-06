using TMPro;
using UnityEngine;

public class TurnStatusView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private string dwarfLabel;
    [SerializeField] private string giantLabel;
    [SerializeField] private string humanLabel;
    [SerializeField] private string aiFormat;
    [SerializeField] private string turnFormat;
    [SerializeField] private string resolvingLabel;
    [SerializeField] private string transitionLabel;
    [SerializeField] private string roundCompleteLabel;
    [SerializeField] private string dwarfDescription;
    [SerializeField] private string giantDescription;

    private void Start()
    {
        gameManager.StateChanged += Render;
        Render();
    }

    private void Render()
    {
        string country = gameManager.CurrentTurn == TurnType.Dwarf ? dwarfLabel : giantLabel;
        string player = gameManager.CurrentPlayerIndex == gameManager.HumanPlayerIndex
            ? humanLabel : string.Format(aiFormat, gameManager.CurrentPlayerIndex);
        string status = gameManager.IsDwarfResolutionPending || gameManager.IsGiantResolutionPending
            ? resolvingLabel : player;
        if (gameManager.IsCountryTransitioning) status = transitionLabel;
        turnText.text = gameManager.IsRoundOver ? roundCompleteLabel
            : string.Format(turnFormat, country, status);

        descriptionText.gameObject.SetActive(!gameManager.IsRoundOver);
        descriptionText.text = gameManager.CurrentTurn == TurnType.Dwarf
            ? dwarfDescription : giantDescription;
    }

    private void OnDestroy()
    {
        if (gameManager != null) gameManager.StateChanged -= Render;
    }
}
