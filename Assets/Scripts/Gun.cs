using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;

    public void Fire(float direction)
    {
        Debug.Log("Fire called");

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Projectile p = proj.GetComponent<Projectile>();

        if (p != null)
        {
            p.Launch(direction);
        }
        else
        {
            Debug.Log("Projectile script missing!");
        }
    }
}
