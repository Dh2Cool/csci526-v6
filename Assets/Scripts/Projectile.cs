using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed  = 10f;
    public int damage   = 1;

    private float direction;
    private bool hasHit = false;


    public void Launch(float dir)
    {
        SetDirection(dir);
        ScheduleAutoDestroy();
    }

    private void SetDirection(float dir)
    {
        direction = dir;
    }

    private void ScheduleAutoDestroy()
    {
        Destroy(gameObject, 3f);
    }


    void Update()
    {
        if (hasHit) return;

        Vector2 move = CalculateMovement();
        bool hit     = CheckForEnemies(move);

        if (!hit)
            MoveForward(move);
    }



    private Vector2 CalculateMovement()
    {
        return Vector2.right * direction * speed * Time.deltaTime;
    }

    private void MoveForward(Vector2 move)
    {
        transform.Translate(move);
    }

    // ─────────────────────────────────────────
    //  HIT DETECTION
    // ─────────────────────────────────────────

    private bool CheckForEnemies(Vector2 move)
    {
        RaycastHit2D[] hits = CastRay(move);

        foreach (RaycastHit2D hit in hits)
        {
            if (TryHitEnemy(hit))
                return true;
        }

        return false;
    }

    private RaycastHit2D[] CastRay(Vector2 move)
    {
        return Physics2D.RaycastAll(
            transform.position,
            move.normalized,
            move.magnitude
        );
    }

    private bool TryHitEnemy(RaycastHit2D hit)
    {
        Enemy enemy = hit.collider.GetComponent<Enemy>();

        if (enemy == null)
            return false;

        ApplyDamage(enemy);
        DestroyProjectile();
        return true;
    }

    private void ApplyDamage(Enemy enemy)
    {
        enemy.TakeDamage(damage);

        if (AnalyticsManager.Instance != null)
            AnalyticsManager.Instance.RegisterBulletHit();
    }

    private void DestroyProjectile()
    {
        hasHit = true;
        Destroy(gameObject);
    }
}