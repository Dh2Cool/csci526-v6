using UnityEngine;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance;

    public int totalCollectibles;
    private int collectedCount = 0;

    [Header("Cutscene")]
    public GameObject cutsceneObject; // drag cutscene here

    void Awake()
    {
        Instance = this;
    }

    public void CollectItem()
    {
        collectedCount++;

        Debug.Log("Collected: " + collectedCount);

        if (collectedCount >= totalCollectibles)
        {
            TriggerCutscene();
        }
    }

    void TriggerCutscene()
    {
        Debug.Log("All collected! Starting cutscene.");

        if (cutsceneObject != null)
            cutsceneObject.SetActive(true);
    }
}
