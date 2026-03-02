using UnityEngine;
using System.Collections.Generic;

public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance;

    public int bulletsFired = 0;
    public int bulletsHit = 0;

    public List<Vector2> enemyDeathPositions = new List<Vector2>();

    public int clonesSpawned = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterBulletFired()
    {
        bulletsFired++;
        Debug.Log($"Bullets Fired: {bulletsFired}");
    }

    public void RegisterBulletHit()
    {
        bulletsHit++;
        Debug.Log($"Bullets Hit: {bulletsHit}");
    }

    public float GetAccuracy()
    {
        if (bulletsFired == 0) return 0f;
        return (float)bulletsHit / bulletsFired;
    }

    public void RegisterPlayerDeath(Vector2 position, bool isOriginal)
    {
        Debug.Log(
            $"PLAYER DEATH | " +
            $"x: {position.x:F2}, y: {position.y:F2}, " +
            $"original: {isOriginal}"
        );
    }

    public void RegisterEnemyDeath(Vector2 position)
    {
        enemyDeathPositions.Add(position);

        Debug.Log(
            $"ENEMY DEATH #{enemyDeathPositions.Count} | " +
            $"x: {position.x:F2}, y: {position.y:F2}"
        );
    }

    public void RegisterCloneSpawned()
    {
        clonesSpawned++;
        Debug.Log($"CLONE SPAWNED | Total: {clonesSpawned}");
    }
}