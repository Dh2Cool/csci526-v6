using UnityEngine;

public class BabyEnemy : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;

    [Header("Damage")]
    public int damageAmount = 1;
    public float damageCooldown = 1f;

    [Header("death")]
    public GameObject normalEnemyVisual;
    public GameObject deadEnemyVisual;
    public float deadFallSpeed = -8f;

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

        if (deadEnemyVisual != null)
            deadEnemyVisual.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;
        PatrolBetweenPoints();
    }

    private void PatrolBetweenPoints()
    {
        if (pointA == null || pointB == null) return;

        Vector2 direction = (targetPoint.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        float distanceX = Mathf.Abs(transform.position.x - targetPoint.position.x);

        if (distanceX < 0.2f)
        {
            targetPoint = (targetPoint == pointA) ? pointB : pointA;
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

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        if (normalEnemyVisual != null)
            normalEnemyVisual.SetActive(false);

        if (deadEnemyVisual != null)
        {
            deadEnemyVisual.transform.position = transform.position;
            deadEnemyVisual.transform.localScale = transform.localScale;
            deadEnemyVisual.SetActive(true);

            Rigidbody2D deadRb = deadEnemyVisual.GetComponent<Rigidbody2D>();
            if (deadRb != null)
            {
                deadRb.linearVelocity = new Vector2(0f, deadFallSpeed);
            }
        }

        Destroy(gameObject, 1f);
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