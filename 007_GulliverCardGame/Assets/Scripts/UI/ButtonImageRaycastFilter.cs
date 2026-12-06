using UnityEngine;
using UnityEngine.UI;

public class ButtonImageRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] private Image visibleImage;

    private void Awake()
    {
        visibleImage.alphaHitTestMinimumThreshold = 0.1f;
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(
            visibleImage.rectTransform, screenPoint, eventCamera) &&
            visibleImage.IsRaycastLocationValid(screenPoint, eventCamera);
    }
}
