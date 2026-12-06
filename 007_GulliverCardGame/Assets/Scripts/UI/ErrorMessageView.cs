using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class ErrorMessageView : MonoBehaviour
{
    [System.Serializable]
    private struct ErrorMessage
    {
        public string error;
        public string message;
    }

    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Color errorColor = new Color(0.8f, 0.1f, 0.1f);
    [SerializeField, Min(0f)] private float holdDuration = 1f;
    [SerializeField, Min(0f)] private float fadeDuration = 0.3f;
    [SerializeField] private ErrorMessage[] messages = new ErrorMessage[0];
    private CancellationTokenSource messageCancellation;

    private void Awake() => messageText.alpha = 0f;

    public void Show(string error)
    {
        if (string.IsNullOrEmpty(error)) return;
        Clear();
        string message = error;
        foreach (ErrorMessage entry in messages)
        {
            if (entry.error != error) continue;
            message = entry.message;
            break;
        }
        messageText.text = message;
        messageText.color = errorColor;
        messageText.alpha = 1f;
        messageCancellation = new CancellationTokenSource();
        HideAsync(messageCancellation.Token).Forget();
    }

    public void Clear()
    {
        if (messageCancellation != null)
        {
            messageCancellation.Cancel();
            messageCancellation.Dispose();
            messageCancellation = null;
        }
        messageText.alpha = 0f;
    }

    private async UniTask HideAsync(CancellationToken token)
    {
        try
        {
            await UniTask.Delay(System.TimeSpan.FromSeconds(holdDuration),
                ignoreTimeScale: true, cancellationToken: token);
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                elapsed += Time.unscaledDeltaTime;
                messageText.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            }
            messageText.alpha = 0f;
        }
        catch (System.OperationCanceledException) { }
    }

    private void OnDisable() => Clear();
}
