using UnityEngine;

public class CloneManager : MonoBehaviour
{
    public static CloneManager Instance;

    [Header("Clone Settings")]
    public GameObject clonePrefab;
    public float cloneDuration = 15f;

    private PlayerController originalPlayer;
    private PlayerController clonePlayer;
    private float swapCooldown = 0.2f;
    private float lastSwapTime = -1f;
    private float timer;
    private bool cloneExists = false;

    void Awake()
    {
        Instance = this;
    }

    public void HandleCloneInput(PlayerController caller)
    {
        if (Time.time - lastSwapTime < swapCooldown)
            return;

        lastSwapTime = Time.time;
        // If no clone exists → spawn one
        if (!cloneExists)
        {
            SpawnClone(caller);
        }
        // If clone exists → swap control
        else
        {
            SwapControl();
        }
    }

    void SpawnClone(PlayerController original)
    {
        originalPlayer = original;

        GameObject cloneObj = Instantiate(
            clonePrefab,
            original.transform.position + Vector3.right * 1.5f,
            Quaternion.identity
        );

        clonePlayer = cloneObj.GetComponent<PlayerController>();

        clonePlayer.isOriginal = false;

        originalPlayer.SetActiveState(false);
        clonePlayer.SetActiveState(true);

        timer = cloneDuration;
        cloneExists = true;
    }

    void SwapControl()
    {
        if (originalPlayer == null || clonePlayer == null) return;

        bool originalIsActive = originalPlayer.isActive;

        originalPlayer.SetActiveState(!originalIsActive);
        clonePlayer.SetActiveState(originalIsActive);
    }

    void Update()
    {
        if (!cloneExists) return;

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            DestroyClone();
        }
    }

    void DestroyClone()
    {
        if (clonePlayer != null)
        {
            Destroy(clonePlayer.gameObject);
        }

        if (originalPlayer != null)
        {
            originalPlayer.SetActiveState(true);
        }

        cloneExists = false;
    }
}
