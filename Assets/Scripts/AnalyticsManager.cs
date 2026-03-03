using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance;

    [Header("Google Form")]
    [SerializeField] private string googleFormURL;

    private long sessionID;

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

        sessionID = DateTime.Now.Ticks;
    }

    public void RegisterBulletFired()
    {
        bulletsFired++;
        Debug.Log($"Bullets Fired: {bulletsFired}");

        SendMetrics();
    }

    public void RegisterBulletHit()
    {
        bulletsHit++;
        Debug.Log($"Bullets Hit: {bulletsHit}");

        SendMetrics();
    }

    public void RegisterCloneSpawned()
    {
        clonesSpawned++;
        Debug.Log($"Clones Spawned: {clonesSpawned}");

        SendMetrics();
    }

    public float GetAccuracy()
    {
        if (bulletsFired == 0) return 0f;
        float accuracy = (float)bulletsHit / bulletsFired;
        Debug.Log($"Calculating Accuracy: {bulletsHit}/{bulletsFired} = {accuracy}");
        return accuracy;
    }

    public void RegisterPlayerDeath(Vector2 position, bool isOriginal)
    {
        Debug.Log(
            $"PLAYER DEATH | x: {position.x:F2}, y: {position.y:F2}, original: {isOriginal}"
        );

        SendMetrics(playerPos: position);
    }

    public void RegisterEnemyDeath(Vector2 position)
    {
        enemyDeathPositions.Add(position);

        Debug.Log(
            $"ENEMY DEATH #{enemyDeathPositions.Count} | x: {position.x:F2}, y: {position.y:F2}"
        );

        SendMetrics(enemyPos: position);
    }

    private void SendMetrics(Vector2? playerPos = null, Vector2? enemyPos = null)
    {
        string timestamp = DateTime.UtcNow.ToString("o");
        float accuracy = GetAccuracy();

        StartCoroutine(Post(
            sessionID.ToString(),
            timestamp,
            bulletsFired.ToString(),
            bulletsHit.ToString(),
            accuracy.ToString("F3"),
            clonesSpawned.ToString(),
            playerPos?.x.ToString() ?? "",
            playerPos?.y.ToString() ?? "",
            enemyPos?.x.ToString() ?? "",
            enemyPos?.y.ToString() ?? ""
        ));
    }

    private IEnumerator Post(
        string sessionID,
        string timestamp,
        string bulletsFired,
        string bulletsHit,
        string accuracy,
        string clonesSpawned,
        string playerX,
        string playerY,
        string enemyX,
        string enemyY
    )
    {
        WWWForm form = new WWWForm();

        form.AddField("entry.1440651545", sessionID);
        form.AddField("entry.1637089531", timestamp);
        form.AddField("entry.1933626495", bulletsFired);
        form.AddField("entry.590357619", bulletsHit);
        form.AddField("entry.395778437", accuracy);
        form.AddField("entry.402191873", clonesSpawned);
        form.AddField("entry.50501394", playerX);
        form.AddField("entry.385683819", playerY);
        form.AddField("entry.624930079", enemyX);
        form.AddField("entry.1639269716", enemyY);

        using (UnityWebRequest www = UnityWebRequest.Post(googleFormURL, form))
        {
            www.SetRequestHeader("User-Agent", "Mozilla/5.0");

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Analytics upload failed: {www.error}");
                Debug.LogError($"Response Code: {www.responseCode}");
            }
            else
            {
                Debug.Log("Analytics uploaded successfully");
            }
        }
    }
}