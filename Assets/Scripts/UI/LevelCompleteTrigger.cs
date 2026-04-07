using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelCompleteTrigger : MonoBehaviour
{
    [Header("UI Panel to Show")]
    public GameObject levelCompletePanel;

    [Header("Scene Settings")]
    public string mainMenuSceneName; // set this in Inspector
    public float delayBeforeLoad = 2f; // time before switching scene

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

        StartCoroutine(LoadMainMenuAfterDelay());
    }

    private IEnumerator LoadMainMenuAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delayBeforeLoad);

        Time.timeScale = 1f; // reset before switching scenes
        SceneManager.LoadScene(mainMenuSceneName);
    }
}