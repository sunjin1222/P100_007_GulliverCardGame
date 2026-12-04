using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class AIController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField, Min(0.1f)] private float turnDelaySeconds = 1f;
    [SerializeField, Min(0f)] private float giantResolutionDelaySeconds = 1f;

    private CancellationTokenSource aiCancellation;

    private void Start()
    {
        aiCancellation = CancellationTokenSource.CreateLinkedTokenSource(
            destroyCancellationToken);
        gameManager.RoundEnded += Stop;
        RunAsync(aiCancellation.Token).Forget();
    }

    private async UniTask RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!gameManager.IsRoundOver)
            {
                await UniTask.WaitUntil(
                    () => gameManager.IsRoundOver || !gameManager.CanHumanAct,
                    cancellationToken: cancellationToken);

                if (gameManager.IsRoundOver)
                {
                    return;
                }

                if (gameManager.IsGiantResolutionPending)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(giantResolutionDelaySeconds),
                        cancellationToken: cancellationToken);
                    cancellationToken.ThrowIfCancellationRequested();
                    gameManager.TryResolveGiantTrick();
                    continue;
                }

                int player = gameManager.CurrentPlayerIndex;
                TurnType turn = gameManager.CurrentTurn;
                bool fastDwarfTurn = turn == TurnType.Dwarf &&
                    gameManager.GetHand(gameManager.HumanPlayerIndex).Count == 0;
                float delay = fastDwarfTurn
                    ? turnDelaySeconds * 0.5f
                    : turnDelaySeconds;

                await UniTask.Delay(TimeSpan.FromSeconds(delay),
                    cancellationToken: cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                if (gameManager.IsRoundOver)
                {
                    return;
                }

                if (gameManager.CurrentPlayerIndex != player ||
                    gameManager.CurrentTurn != turn || gameManager.CanHumanAct ||
                    gameManager.IsGiantResolutionPending)
                {
                    continue;
                }

                IReadOnlyList<CardData> hand = gameManager.GetHand(player);
                string error;
                bool accepted;

                if (turn == TurnType.Dwarf)
                {
                    List<CardData> selected = CardAI.ChooseDwarfCards(
                        hand, gameManager.TableCards);
                    accepted = selected.Count == 0
                        ? gameManager.TryPass(out error)
                        : gameManager.TrySubmitCards(selected, out error);
                }
                else
                {
                    CardData card = CardAI.ChooseGiantCard(
                        hand, gameManager.TableCards, gameManager.LeadColor);

                    if (card == null)
                    {
                        Debug.LogError("AI has no card to play in the giant turn.");
                        return;
                    }

                    accepted = gameManager.TrySubmitCards(new[] { card }, out error);
                }

                if (!accepted)
                {
                    Debug.LogError($"AI action rejected: {error}");
                    return;
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Round completion and scene destruction are normal cancellation paths.
        }
    }

    private void Stop()
    {
        aiCancellation?.Cancel();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.RoundEnded -= Stop;
        }

        Stop();
        aiCancellation?.Dispose();
        aiCancellation = null;
    }
}
