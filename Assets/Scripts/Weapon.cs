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

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        proj.GetComponent<Projectile>().Launch(direction);
    }
}
