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

    void Update()
    {
        if (!cloneExists) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ForceResolve();
        }
    }

    void ForceResolve()
    {
        if (!cloneExists) return;

        PlayerController survivor =
            clonePlayer.isActive ? clonePlayer : originalPlayer;

        PlayerController toDestroy =
            clonePlayer.isActive ? originalPlayer : clonePlayer;

        if (toDestroy != null)
            Destroy(toDestroy.gameObject);

        originalPlayer = survivor;
        clonePlayer = null;
        cloneExists = false;

        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);

        if (cam != null)
            cam.target = originalPlayer.transform;
    }

    public void NotifyCloneDied(PlayerController deadPlayer)
    {
        if (!cloneExists) return;

        PlayerController survivor =
            (deadPlayer == clonePlayer) ? originalPlayer : clonePlayer;

        originalPlayer = survivor;
        clonePlayer = null;
        cloneExists = false;

        if (originalPlayer != null)
        {
            originalPlayer.isOriginal = true;
            originalPlayer.SetActiveState(true);

            if (cam != null)
                cam.target = originalPlayer.transform;
        }
    }
}