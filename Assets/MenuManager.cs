using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    private BasePanel currentPanel;
    public Dictionary<string, BasePanel> panels;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        panels = new Dictionary<string, BasePanel>();

    }

    private void Start()
    {
        OpenPanel("MainMenu");
    }

    public void OpenPanel(string panelName)
    {
        if (currentPanel != null)
        {
            currentPanel.Hide();
        }

        currentPanel = panels[panelName];
        panels[panelName].Show();
    }

    public void AddPanel(BasePanel panel)
    {
        panels.Add(panel.gameObject.name, panel);
    }
}
