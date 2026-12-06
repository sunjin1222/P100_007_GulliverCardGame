using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PassBubbleView : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform tail;
    [SerializeField, Min(0f)] private float holdDuration = 0.7f;
    [SerializeField, Min(0f)] private float fadeDuration = 0.2f;
    private CancellationTokenSource cancellation;

    public void SetTailDirection(PassBubbleTailDirection direction)
    {
        Vector2 edge;
        switch (direction)
        {
            case PassBubbleTailDirection.Up: edge = new Vector2(0.5f, 1f); break;
            case PassBubbleTailDirection.Left: edge = new Vector2(0f, 0.5f); break;
            case PassBubbleTailDirection.Right: edge = new Vector2(1f, 0.5f); break;
            default: edge = new Vector2(0.5f, 0f); break;
        }
        tail.anchorMin = edge;
        tail.anchorMax = edge;
        tail.anchoredPosition = Vector2.zero;
    }

    public void Show(GameManager gameManager)
    {
        Hide();
        canvasGroup.alpha = 1f;
        cancellation = new CancellationTokenSource();
        FadeAsync(gameManager, cancellation.Token).Forget();
    }

    public void Hide()
    {
        if (cancellation != null)
        {
            cancellation.Cancel();
            cancellation.Dispose();
            cancellation = null;
        }
        canvasGroup.alpha = 0f;
    }

    private async UniTask FadeAsync(GameManager gameManager, CancellationToken token)
    {
        try
        {
            float elapsed = 0f;
            while (elapsed < holdDuration + fadeDuration)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                if (gameManager.IsPaused) continue;
                elapsed += Time.unscaledDeltaTime;
                if (elapsed >= holdDuration)
                    canvasGroup.alpha = fadeDuration > 0f
                        ? 1f - Mathf.Clamp01((elapsed - holdDuration) / fadeDuration) : 0f;
            }
            canvasGroup.alpha = 0f;
        }
        catch (System.OperationCanceledException) { }
    }

    private void OnDisable() => Hide();
}
