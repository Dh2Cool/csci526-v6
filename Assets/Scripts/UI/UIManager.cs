using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject controlsPanel;

    void Start()
    {
        controlsPanel.SetActive(false);
    }

    public void OpenControls()
    {
        controlsPanel.SetActive(true);
        Time.timeScale = 0f;  // pause game
    }

    public void CloseControls()
    {
        controlsPanel.SetActive(false);
        Time.timeScale = 1f;  // resume game
    }
}