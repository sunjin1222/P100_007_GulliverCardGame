using UnityEngine;
using Screen = UnityEngine.Device.Screen;

public class LandscapeGuardView : MonoBehaviour
{
    [SerializeField] private GameObject portraitOverlay;
    [SerializeField] private CanvasGroup contentGroup;
    [SerializeField] private GameManager gameManager;

    private void OnEnable() => Refresh();
    private void Update() => Refresh();

    private void Refresh()
    {
        if (Screen.width <= 0 || Screen.height <= 0) return;
        bool portrait = Screen.height > Screen.width;
        if (portraitOverlay.activeSelf != portrait) portraitOverlay.SetActive(portrait);
        contentGroup.interactable = !portrait;
        contentGroup.blocksRaycasts = !portrait;
        if (gameManager != null && gameManager.IsOrientationBlocked != portrait)
            gameManager.SetOrientationBlocked(portrait);
    }

    private void OnDisable()
    {
        portraitOverlay.SetActive(false);
        contentGroup.interactable = true;
        contentGroup.blocksRaycasts = true;
        if (gameManager != null) gameManager.SetOrientationBlocked(false);
    }
}
