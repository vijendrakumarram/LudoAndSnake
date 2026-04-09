using System.Collections.Generic;
using UnityEngine;

public class PanelManager : MonoBehaviour
{
    public static PanelManager Instance;

    [SerializeField]
    private List<TogglePanelUI> panels = new List<TogglePanelUI>();

    private TogglePanelUI currentOpenPanel = null;

    void Awake()
    {
        Instance = this;
    }

    public void Register(TogglePanelUI panelUI)
    {
        if (!panels.Contains(panelUI))
            panels.Add(panelUI);
    }

    public TogglePanelUI GetPanelByIndex(int index)
    {
        if (index >= 0 && index < panels.Count)
            return panels[index];

        Debug.LogWarning("Invalid panel index: " + index);
        return null;
    }

    public void TogglePanel(TogglePanelUI panel)
    {
        // If same panel clicked → close it
        if (currentOpenPanel == panel)
        {
            panel.Close();
            currentOpenPanel = null;
            return;
        }

        // Close previous
        if (currentOpenPanel != null)
        {
            currentOpenPanel.Close();
        }

        // Open new
        panel.Open();
        currentOpenPanel = panel;
    }

    public void CloseAll()
    {
        foreach (var p in panels)
        {
            p.Close();
        }

        currentOpenPanel = null;
    }
}