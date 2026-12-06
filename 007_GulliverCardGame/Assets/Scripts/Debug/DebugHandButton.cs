using UnityEngine;
using UnityEngine.UI;

public class DebugHandButton : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Button button;

    private void Start()
    {
        button.onClick.AddListener(EmptyHand);
        gameManager.StateChanged += Refresh;
        gameManager.PauseChanged += Refresh;
        Refresh();
    }

    private void Refresh() => button.interactable = gameManager.CanHumanAct;
    private void EmptyHand() => gameManager.DebugEmptyHumanHand();

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(EmptyHand);
        if (gameManager == null) return;
        gameManager.StateChanged -= Refresh;
        gameManager.PauseChanged -= Refresh;
    }
#else
    private void Awake() => gameObject.SetActive(false);
#endif
}
