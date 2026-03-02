using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverUI;
    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f; // make sure time is normal when scene loads
    }

    void Update()
    {
        if (!isGameOver) return;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartScene();
        }
    }

    public void GameOver()
    {
        if (AnalyticsManager.Instance != null)
        {
            Debug.Log($"Bullets Fired: {AnalyticsManager.Instance.bulletsFired}");
            Debug.Log($"Bullets Hit: {AnalyticsManager.Instance.bulletsHit}");
            Debug.Log($"Accuracy: {AnalyticsManager.Instance.GetAccuracy() * 100f}%");
        }
        
        if (isGameOver) return;  // prevent double calls

        isGameOver = true;

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        Time.timeScale = 0f; // FREEZE GAME
    }

    private void RestartScene()
    {
        Time.timeScale = 1f; // unfreeze before reload
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}