using UnityEngine;

public class CloneManager : MonoBehaviour
{
    public static CloneManager Instance; // Singleton for easy access

    public GameObject playerPrefab; // Drag your Player Prefab here

    [Header("Current State")]
    public PlayerController originalPlayer;
    public PlayerController activeClone;

    private bool cloneIsDead = false; // "If one clone dies you can't clone again"

    void Awake()
    {
        Instance = this;
    }

    public void HandleCloneInput(PlayerController currentPlayer)
    {
        // Scenario 1: No clone exists yet. Create one.
        if (activeClone == null && !cloneIsDead)
        {
            SpawnClone(currentPlayer.transform.position);
        }
        // Scenario 2: Clone exists. Swap control.
        else if (activeClone != null)
        {
            SwapControl();
        }
    }

    void SpawnClone(Vector3 spawnOrigin)
    {
        // Spawn slightly to the right so they don't overlap
        Vector3 spawnPos = spawnOrigin + new Vector3(1.5f, 0, 0);

        GameObject newObj = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        activeClone = newObj.GetComponent<PlayerController>();

        // Setup the clone
        activeClone.isOriginal = false;

        // Switch control to the new clone immediately
        originalPlayer.SetActiveState(false);
        activeClone.SetActiveState(true);
    }

    void SwapControl()
    {
        if (originalPlayer.isActive)
        {
            // Switch to Clone
            originalPlayer.SetActiveState(false);
            activeClone.SetActiveState(true);
        }
        else
        {
            // Switch to Original
            activeClone.SetActiveState(false);
            originalPlayer.SetActiveState(true);
        }
    }

    public void OnPlayerDied(PlayerController deadPlayer)
    {
        if (deadPlayer.isOriginal)
        {
            Debug.Log("GAME OVER - Original Died");
            // Add Scene Reload logic here
        }
        else
        {
            Debug.Log("CLONE DIED - Ability Locked");
            activeClone = null;
            cloneIsDead = true; // Lock the ability

            // Force control back to original
            if (originalPlayer != null)
                originalPlayer.SetActiveState(true);
        }
    }
}