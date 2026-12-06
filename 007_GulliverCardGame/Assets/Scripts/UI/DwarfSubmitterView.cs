using TMPro;
using UnityEngine;

public class DwarfSubmitterView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text submitterText;
    [SerializeField] private string humanLabel;
    [SerializeField] private string aiFormat;

    private void Start()
    {
        gameManager.StateChanged += Render;
        Render();
    }

    private void Render()
    {
        bool visible = gameManager.CurrentTurn == TurnType.Dwarf &&
            gameManager.HasDwarfPlay && gameManager.TableCards.Count > 0 && !gameManager.IsRoundOver;
        submitterText.gameObject.SetActive(visible);
        if (!visible) return;

        int player = gameManager.LastDwarfPlayerIndex;
        submitterText.text = player == gameManager.HumanPlayerIndex
            ? humanLabel : string.Format(aiFormat, player);
    }

    private void OnDestroy()
    {
        if (gameManager != null) gameManager.StateChanged -= Render;
    }
}
