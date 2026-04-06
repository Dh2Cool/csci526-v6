using UnityEngine;

public class EnemyL1 : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;

    [Header("Damage")]
    public int damageAmount = 1;
    public float damageCooldown = 1f;

    private Rigidbody2D rb;
    private Transform targetPoint;
    private bool isDead = false;
    private float lastDamageTime = -10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        targetPoint = pointB;
        Flip();
    }

    void Update()
    {
        if (isDead) return;
        PatrolBetweenPoints();
    }

    private void PatrolBetweenPoints()
    {
        if (pointA == null || pointB == null) return;

        float direction = Mathf.Sign(targetPoint.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        if (Mathf.Abs(transform.position.x - targetPoint.position.x) < 0.1f)
        {
            transform.position = new Vector3(
                targetPoint.position.x,
                transform.position.y,
                transform.position.z
            );

            if (targetPoint == pointA)
                targetPoint = pointB;
            else
                targetPoint = pointA;

            Flip();
        }
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;

        if (targetPoint.position.x > transform.position.x)
            scale.x = Mathf.Abs(scale.x);
        else
            scale.x = -Mathf.Abs(scale.x);

        transform.localScale = scale;
    }

    public void TakeStomp()
    {
        if (isDead) return;

        isDead = true;

        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.RegisterEnemyDeath(transform.position);
        }

        moveSpeed = 0f;

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D c in colliders)
        {
            c.enabled = false;
        }

        rb.gravityScale = 3f;
        rb.linearVelocity = new Vector2(0f, -8f);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        if (Time.time - lastDamageTime < damageCooldown) return;

        lastDamageTime = Time.time;
        player.TakeDamage(damageAmount);
    }
}