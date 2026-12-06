using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Screen = UnityEngine.Device.Screen;

public class EscapePanelController : MonoBehaviour
{
    [System.Serializable]
    private class PanelEntry
    {
        public GameObject panel;
        public UnityEvent closeAction = new UnityEvent();
    }

    [SerializeField] private PanelEntry[] panels = new PanelEntry[0];

    private void Update()
    {
        if (Screen.height > Screen.width) return;
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        CloseTopPanel();
    }

    public void CloseTopPanel()
    {
        PanelEntry topPanel = null;
        int highestOrder = -1;

        foreach (PanelEntry entry in panels)
        {
            if (entry == null || entry.panel == null || !entry.panel.activeInHierarchy) continue;

            Transform root = entry.panel.transform;
            while (root.parent != null && root.parent != transform) root = root.parent;
            if (root.parent != transform) continue;

            int order = root.GetSiblingIndex();
            if (order <= highestOrder) continue;

            highestOrder = order;
            topPanel = entry;
        }

        topPanel?.closeAction.Invoke();
    }
}
