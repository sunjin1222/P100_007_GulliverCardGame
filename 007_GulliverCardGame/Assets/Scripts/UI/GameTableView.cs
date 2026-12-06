using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class GameTableView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Image surface;
    [SerializeField] private CountryTransitionView transitionView;
    [SerializeField] private Color dwarfColor = new Color(1f, 242f / 255f, 220f / 255f);
    [SerializeField] private Color giantColor = new Color(199f / 255f, 221f / 255f, 224f / 255f);

    private TurnType displayedTurn;

    private void Start()
    {
        displayedTurn = gameManager.CurrentTurn;
        surface.color = GetColor(displayedTurn);
        gameManager.StateChanged += Render;
    }

    private Color GetColor(TurnType turn)
    {
        return turn == TurnType.Dwarf ? dwarfColor : giantColor;
    }

    private void Render()
    {
        if (displayedTurn == gameManager.CurrentTurn) return;

        displayedTurn = gameManager.CurrentTurn;
        Color targetColor = GetColor(displayedTurn);

        if (!GamePreferences.CountryTransitionAnimationEnabled || gameManager.IsRoundOver)
        {
            surface.color = targetColor;
            return;
        }

        PlayTransitionAsync(targetColor).Forget();
    }

    private async UniTask PlayTransitionAsync(Color targetColor)
    {
        var cancellationToken = destroyCancellationToken;

        try
        {
            gameManager.SetCountryTransitioning(true);
            await transitionView.PlayAsync(surface, targetColor, () => gameManager.IsPaused, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Scene destruction cancels the visual transition normally.
        }
        finally
        {
            if (gameManager != null) gameManager.SetCountryTransitioning(false);
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.StateChanged -= Render;
        }
    }
}
