using UnityEngine;

public class CardSubmitSound : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        gameManager.CardsSubmitted += Play;
    }

    private void Play()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCardSubmit();
    }

    private void OnDisable()
    {
        if (gameManager != null) gameManager.CardsSubmitted -= Play;
    }
}
