using UnityEngine;

public class CloneManager : MonoBehaviour
{
    public static CloneManager Instance;

    [Header("Clone Settings")]
    public GameObject clonePrefab;
    public float cloneDuration = 15f;

    [Header("Clone Size")]
    public Vector3 cloneScale = new Vector3(1.4f, 1.4f, 1f);

    [Header("Clone Timer UI")]
    public CloneTimerUI timerUI;

    public PlayerController originalPlayer;
    public PlayerController clonePlayer;

    private float timer;
    public bool cloneExists = false;

    private float swapCooldown = 0.2f;
    private float lastSwapTime = -1f;

    private CameraFollow cam;

    void Awake()
    {
        RegisterInstance();
        FindCamera();
    }

    void Start()
    {
        if (timerUI != null)
        {
            timerUI.HideTimer();
        }
    }

    void Update()
    {
        if (!cloneExists) return;

        TickTimer();
    }

    private void RegisterInstance()
    {
        Instance = this;
    }

    private void FindCamera()
    {
        cam = Object.FindFirstObjectByType<CameraFollow>();
    }

    public void HandleCloneInput(PlayerController caller)
    {
        if (IsOnCooldown()) return;

        RecordSwapTime();

        if (!cloneExists)
            TrySpawnClone(caller);
        else
            SwapControl();
    }

    private bool IsOnCooldown()
    {
        return Time.time - lastSwapTime < swapCooldown;
    }

    private void RecordSwapTime()
    {
        lastSwapTime = Time.time;
    }

    private void TrySpawnClone(PlayerController caller)
    {
        if (!caller.isOriginal) return;

        SpawnClone(caller);
    }

    void SpawnClone(PlayerController caller)
    {
        originalPlayer = caller;

        GameObject cloneObj = InstantiateClone();
        SetupCloneController(cloneObj);
        ApplyCloneSize(cloneObj);

        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.RegisterCloneSpawned();
        }

        TransferControlToClone();
        StartTimer();
    }

    private GameObject InstantiateClone()
    {
        Vector3 spawnPos = originalPlayer.transform.position + Vector3.right * 1.5f;
        return Instantiate(clonePrefab, spawnPos, Quaternion.identity);
    }

    private void SetupCloneController(GameObject cloneObj)
    {
        clonePlayer = cloneObj.GetComponent<PlayerController>();
        clonePlayer.isOriginal = false;
    }

    private void ApplyCloneSize(GameObject cloneObj)
    {
        cloneObj.transform.localScale = cloneScale;
    }

    private void TransferControlToClone()
    {
        originalPlayer.SetActiveState(false);
        clonePlayer.SetActiveState(true);
        PointCameraAt(clonePlayer);
    }

    private void StartTimer()
    {
        timer = cloneDuration;
        cloneExists = true;

        if (timerUI != null)
        {
            timerUI.ShowTimer(cloneDuration);
            timerUI.UpdateTimer(timer);
        }
    }

    void SwapControl()
    {
        if (!PlayersValid()) return;

        bool cloneWasActive = clonePlayer.isActive;

        FlipActiveStates(cloneWasActive);
        UpdateCameraAfterSwap();
    }

    private bool PlayersValid()
    {
        if (originalPlayer == null) return false;
        if (clonePlayer == null) return false;
        return true;
    }

    private void FlipActiveStates(bool cloneWasActive)
    {
        clonePlayer.SetActiveState(!cloneWasActive);
        originalPlayer.SetActiveState(cloneWasActive);
    }

    private void UpdateCameraAfterSwap()
    {
        if (clonePlayer.isActive)
            PointCameraAt(clonePlayer);
        else
            PointCameraAt(originalPlayer);
    }

    private void TickTimer()
    {
        timer -= Time.deltaTime;

        if (timerUI != null)
        {
            timerUI.UpdateTimer(timer);
        }

        if (timer <= 0f)
            ForceResolve();
    }

    void ForceResolve()
    {
        if (!cloneExists) return;

        PlayerController survivor = PickSurvivor();
        PlayerController toDestroy = PickLoser();

        DestroyLoser(toDestroy);
        RestoreOriginal(survivor);
        ClearCloneState();
    }

    private PlayerController PickSurvivor()
    {
        if (clonePlayer.isActive)
            return clonePlayer;
        else
            return originalPlayer;
    }

    private PlayerController PickLoser()
    {
        if (clonePlayer.isActive)
            return originalPlayer;
        else
            return clonePlayer;
    }

    private void DestroyLoser(PlayerController loser)
    {
        if (loser != null)
            Destroy(loser.gameObject);
    }

    private void RestoreOriginal(PlayerController survivor)
    {
        originalPlayer = survivor;
        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);
        PointCameraAt(originalPlayer);
    }

    private void ClearCloneState()
    {
        clonePlayer = null;
        cloneExists = false;
        timer = 0f;

        if (timerUI != null)
        {
            timerUI.HideTimer();
        }
    }

    public void NotifyCloneDied(PlayerController deadPlayer)
    {
        if (!cloneExists) return;

        PlayerController survivor = ResolveSurvivorAfterDeath(deadPlayer);

        ClearCloneState();
        ReactivateSurvivor(survivor);
    }

    private PlayerController ResolveSurvivorAfterDeath(PlayerController deadPlayer)
    {
        if (deadPlayer == clonePlayer)
            return originalPlayer;
        else
            return clonePlayer;
    }

    private void ReactivateSurvivor(PlayerController survivor)
    {
        if (survivor == null) return;

        originalPlayer = survivor;
        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);
        PointCameraAt(originalPlayer);
    }

    private void PointCameraAt(PlayerController target)
    {
        if (cam == null) return;
        if (target == null) return;

        cam.target = target.transform;
    }

    public PlayerController GetActivePlayer()
{
    if (!cloneExists)
        return originalPlayer;

    if (clonePlayer != null && clonePlayer.isActive)
        return clonePlayer;

    return originalPlayer;
}
}