using UnityEngine;

public class CloneManager : MonoBehaviour
{
    public static CloneManager Instance;

    [Header("Clone Settings")]
    public GameObject clonePrefab;
    public float cloneDuration = 15f;

    [Header("Clone Size")]
    public Vector3 cloneScale = new Vector3(1.4f, 1.4f, 1f);

    private PlayerController originalPlayer;
    private PlayerController clonePlayer;

    private float timer;
    private bool cloneExists = false;

    private float swapCooldown  = 0.2f;
    private float lastSwapTime  = -1f;

    private CameraFollow cam;

    // ─────────────────────────────────────────
    //  UNITY LIFECYCLE
    // ─────────────────────────────────────────

    void Awake()
    {
        RegisterInstance();
        FindCamera();
    }

    void Update()
    {
        if (!cloneExists) return;

        TickTimer();
    }

    // ─────────────────────────────────────────
    //  AWAKE HELPERS
    // ─────────────────────────────────────────

    private void RegisterInstance()
    {
        Instance = this;
    }

    private void FindCamera()
    {
        cam = Object.FindFirstObjectByType<CameraFollow>();
    }

    // ─────────────────────────────────────────
    //  CLONE INPUT ENTRY POINT
    // ─────────────────────────────────────────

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

    // ─────────────────────────────────────────
    //  SPAWN CLONE
    // ─────────────────────────────────────────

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
        clonePlayer            = cloneObj.GetComponent<PlayerController>();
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
        timer       = cloneDuration;
        cloneExists = true;
    }

    // ─────────────────────────────────────────
    //  SWAP CONTROL
    // ─────────────────────────────────────────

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
        if (clonePlayer    == null) return false;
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

    // ─────────────────────────────────────────
    //  TIMER
    // ─────────────────────────────────────────

    private void TickTimer()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
            ForceResolve();
    }

    // ─────────────────────────────────────────
    //  FORCE RESOLVE (timer expired)
    // ─────────────────────────────────────────

    void ForceResolve()
    {
        if (!cloneExists) return;

        PlayerController survivor  = PickSurvivor();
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
        originalPlayer            = survivor;
        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);
        PointCameraAt(originalPlayer);
    }

    private void ClearCloneState()
    {
        clonePlayer = null;
        cloneExists = false;
    }

    // ─────────────────────────────────────────
    //  NOTIFY CLONE DIED
    // ─────────────────────────────────────────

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

        originalPlayer            = survivor;
        originalPlayer.isOriginal = true;
        originalPlayer.SetActiveState(true);
        PointCameraAt(originalPlayer);
    }

    // ─────────────────────────────────────────
    //  CAMERA HELPER
    // ─────────────────────────────────────────

    private void PointCameraAt(PlayerController target)
    {
        if (cam == null)  return;
        if (target == null) return;

        cam.target = target.transform;
    }
}
