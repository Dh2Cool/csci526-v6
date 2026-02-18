using UnityEngine;
using TMPro;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance;

    [Header("Collectibles")]
    public int totalCollectibles = 30;

    private int collectedCount = 0;

    [Header("UI")]
    public TextMeshProUGUI scoreText;

    [Header("Cutscene")]
    public GameObject cutsceneObject; // assign in inspector

    void Awake()
    {
        // simple singleton safety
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

        if (collectedCount >= totalCollectibles)
        {
            TriggerCutscene();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = collectedCount + " / " + totalCollectibles;
    }

    void TriggerCutscene()
    {
        Debug.Log("All collectibles collected!");

        if (cutsceneObject != null)
            cutsceneObject.SetActive(true);
    }
}
