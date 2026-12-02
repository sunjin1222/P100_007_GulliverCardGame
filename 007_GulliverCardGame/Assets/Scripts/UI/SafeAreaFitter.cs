using UnityEngine;
using Screen = UnityEngine.Device.Screen;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect lastSafeArea;
    private int lastScreenWidth;
    private int lastScreenHeight;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void Update()
    {
        ApplySafeArea();
    }

    private void ApplySafeArea()
    {
        int width = Screen.width;
        int height = Screen.height;
        Rect safeArea = Screen.safeArea;

        if (width <= 0 || height <= 0 ||
            safeArea.width <= 0f || safeArea.height <= 0f)
        {
            return;
        }

        if (safeArea == lastSafeArea &&
            width == lastScreenWidth &&
            height == lastScreenHeight)
        {
            return;
        }

        rectTransform.anchorMin = new Vector2(
            safeArea.xMin / width,
            safeArea.yMin / height);

        rectTransform.anchorMax = new Vector2(
            safeArea.xMax / width,
            safeArea.yMax / height);

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        lastSafeArea = safeArea;
        lastScreenWidth = width;
        lastScreenHeight = height;
    }
}
