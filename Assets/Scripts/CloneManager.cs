using UnityEngine;

public class CloneManager : MonoBehaviour
{
    public static CloneManager Instance;

    [Header("Clone Settings")]
    public GameObject clonePrefab;
    public float cloneDuration = 15f;

    private PlayerController originalPlayer;
    private PlayerController clonePlayer;

    private float timer;
    private bool cloneExists = false;
    private bool isDestroying = false;

    private float swapCooldown = 0.2f;
    private float lastSwapTime = -1f;

    void Awake()
    {
        Instance = this;
    }

    public void HandleCloneInput(PlayerController caller)
    {
        if (isDestroying) return;

        if (Time.time - lastSwapTime < swapCooldown)
            return;

        lastSwapTime = Time.time;

        if (!cloneExists)
        {
            if (caller.isOriginal)
                SpawnClone(caller);
        }
        else
        {
            SwapControl();
        }
    }

    void SpawnClone(PlayerController caller)
    {
        if (originalPlayer == null)
            originalPlayer = caller;

        GameObject cloneObj = Instantiate(
            clonePrefab,
            originalPlayer.transform.position + Vector3.right * 1.5f,
            Quaternion.identity
        );

        clonePlayer = cloneObj.GetComponent<PlayerController>();
        clonePlayer.isOriginal = false;

        originalPlayer.SetActiveState(false);
        clonePlayer.SetActiveState(true);

        timer = cloneDuration;
        cloneExists = true;
        isDestroying = false;
    }

    void SwapControl()
    {
        if (originalPlayer == null || clonePlayer == null) return;

        bool cloneIsActive = clonePlayer.isActive;

        clonePlayer.SetActiveState(!cloneIsActive);
        originalPlayer.SetActiveState(cloneIsActive);
    }

    void Update()
    {
        if (!cloneExists) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ForceDestroyClone();
        }
    }

    void ForceDestroyClone()
    {
        if (clonePlayer == null) return;

        isDestroying = true;
        cloneExists = false;

        // ALWAYS restore original control first
        if (originalPlayer != null)
        {
            originalPlayer.SetActiveState(true);

            Rigidbody2D rb = originalPlayer.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }

        clonePlayer.SetActiveState(false);

        Destroy(clonePlayer.gameObject);
        clonePlayer = null;

        isDestroying = false;
    }
}
