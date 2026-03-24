using UnityEngine;

public class LevelCompleteTrigger : MonoBehaviour
{
    [Header("UI Panel to Show")]
    public GameObject levelCompletePanel;

    [Header("Only Trigger Once")]
    public bool triggerOnce = true;

    private bool hasTriggered;

    private void Start()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && hasTriggered) return;

        if (!other.CompareTag("Player")) return;

        if (CollectibleManager.Instance == null ||
            !CollectibleManager.Instance.hasKey)
        {
            Debug.Log("Cannot finish level without key!");
            return;
        }

        hasTriggered = true;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Time.timeScale = 0f;
    }
}