using UnityEngine;
using DG.Tweening;
public class UIManager : MonoBehaviour
{
    public PanelController startPanel;
    private PanelController _currentPanel;

    void Start()
    {
        _currentPanel = startPanel;
        _currentPanel.Show();
    }

    public void SwitchPanel(PanelController nextPanel)
    {
        if (_currentPanel == nextPanel) return;

        _currentPanel.Hide();
        _currentPanel = nextPanel;
        _currentPanel.Show();
    }
}