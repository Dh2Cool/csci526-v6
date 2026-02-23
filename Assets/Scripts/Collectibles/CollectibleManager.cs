using UnityEngine;
using TMPro;
using System.Collections;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance;

    [Header("Collectibles")]
    public int totalCollectibles = 30;
    private int collectedCount = 0;

    [Header("UI")]
    public TextMeshProUGUI scoreText;

    [Header("Key Settings")]
    public GameObject keyPrefab;
    public Transform player;
    public float spawnHeight = 1.5f;

    private bool keySpawned = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
    }

    public void CollectItem()
    {
        collectedCount++;
        UpdateScoreUI();

        if (collectedCount >= totalCollectibles && !keySpawned)
        {
            keySpawned = true;
            SpawnKey();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = collectedCount + " / " + totalCollectibles;
    }

    void SpawnKey()
    {
        if (keyPrefab == null || player == null)
        {
            Debug.LogWarning("Key Prefab or Player not assigned!");
            return;
        }

        GameObject key = Instantiate(keyPrefab);

        // Spawn above player
        key.transform.position = player.position + Vector3.up * spawnHeight;

        KeyFollow followScript = key.GetComponent<KeyFollow>();

        if (followScript != null)
        {
            followScript.player = player;
            followScript.enabled = false;
        }

        StartCoroutine(KeySequence(key, followScript));
    }

    IEnumerator KeySequence(GameObject key, KeyFollow followScript)
    {
        PlayerController controller = player.GetComponent<PlayerController>();

        // Freeze player
        if (controller != null)
            controller.SetActiveState(false);

        // --- Enhanced Pop Animation ---
        float duration = 0.8f;
        float timer = 0f;

        Vector3 originalScale = key.transform.localScale;
        key.transform.localScale = Vector3.zero;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            float smooth = Mathf.SmoothStep(0f, 1f, t);
            key.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, smooth);

            yield return null;
        }

        // Overshoot bounce
        key.transform.localScale = originalScale * 1.15f;
        yield return new WaitForSeconds(0.1f);

        key.transform.localScale = originalScale;

        // Wait 3 seconds (world still running)
        yield return new WaitForSeconds(3f);

        // Enable follow
        if (followScript != null)
            followScript.enabled = true;

        // Unfreeze player
        if (controller != null)
            controller.SetActiveState(true);
    }
}