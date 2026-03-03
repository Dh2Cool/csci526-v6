using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;

    private float lastFireTime;

    public void Fire(float direction)
    {
        if (Time.time < lastFireTime + fireRate) return;
        lastFireTime = Time.time;

        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogError("Weapon missing projectilePrefab or firePoint");
            return;
        }

        Vector3 spawnPos = firePoint.position;

        spawnPos.y = transform.root.position.y;

        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
            p.Launch(direction);
        
        Debug.Log($"Spawn Y: {spawnPos.y} | Player Y: {transform.root.position.y}");

        if (AnalyticsManager.Instance != null)
            AnalyticsManager.Instance.RegisterBulletFired();
    }
}
