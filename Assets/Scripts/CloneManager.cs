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

    private CameraFollow cam;


    void Awake()
    {
        Instance = this;
        cam = Object.FindFirstObjectByType<CameraFollow>();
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

        if (cam != null)
            cam.target = clonePlayer.transform;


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

        if (cam != null)
        {
            if (clonePlayer.isActive)
                cam.target = clonePlayer.transform;
            else
                cam.target = originalPlayer.transform;
        }

    }

    public void NotifyCloneDied(PlayerController deadPlayer)
    {
        if (!cloneExists) return;

        PlayerController survivor = (deadPlayer == clonePlayer)
            ? originalPlayer
            : clonePlayer;

        originalPlayer = survivor;
        clonePlayer = null;
        cloneExists = false;

        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);

        CameraFollow cam = Object.FindFirstObjectByType<CameraFollow>();
        if (cam != null)
            cam.target = originalPlayer.transform;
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
        if (!cloneExists) return;

        isDestroying = true;
        cloneExists = false;

        PlayerController survivor;

        // Determine who is active
        if (clonePlayer != null && clonePlayer.isActive)
            survivor = clonePlayer;
        else
            survivor = originalPlayer;

        // Destroy the other one
        if (survivor == clonePlayer && originalPlayer != null)
        {
            Destroy(originalPlayer.gameObject);
        }
        else if (survivor == originalPlayer && clonePlayer != null)
        {
            Destroy(clonePlayer.gameObject);
        }

        // Reset references so survivor becomes new original
        originalPlayer = survivor;
        clonePlayer = null;

        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);

        // Update camera
        if (cam != null)
            cam.target = originalPlayer.transform;

        isDestroying = false;
    }

}
