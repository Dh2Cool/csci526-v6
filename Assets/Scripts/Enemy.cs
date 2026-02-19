using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Enemy : MonoBehaviour
{
    [Header("Follow Settings")]
    public float moveSpeed = 2.5f;
    public float followDistance = 6f;

    [Header("Ground / Platform Check")]
    public LayerMask groundLayer;
    public Transform groundCheck;                 // place at enemy feet
    public Vector2 groundCheckSize = new Vector2(0.6f, 0.15f);
    public float groundCastDistance = 0.15f;

    [Header("Target")]
    public Transform player;                      // assign in inspector (Player transform)

    private Rigidbody2D rb;
    private Collider2D enemyCol;

    private Collider2D myPlatform;
    private Collider2D playerPlatform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCol = GetComponent<Collider2D>();

        // Physics safety (prevents tunneling through platforms)
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;

        // IMPORTANT: enemy collider must NOT be trigger
        enemyCol.isTrigger = false;
    }

    private void Update()
    {
        if (player == null || groundCheck == null) return;

        myPlatform = GetPlatformBelow(groundCheck.position);
        playerPlatform = GetPlatformBelow(player.position);

        // Follow only if:
        // 1) both have a platform below
        // 2) it's the same platform collider
        // 3) player is within follow distance
        bool samePlatform = (myPlatform != null && playerPlatform != null && myPlatform == playerPlatform);
        float dist = Vector2.Distance(transform.position, player.position);

        if (samePlatform && dist <= followDistance)
        {
            FollowPlayer();
        }
        else
        {
            // stop horizontal movement, keep vertical physics
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void FollowPlayer()
    {
        float dir = Mathf.Sign(player.position.x - transform.position.x);

        // Move only on X axis
        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
    }

    private Collider2D GetPlatformBelow(Vector2 pos)
    {
        // BoxCast down to find the specific collider directly under this object
        RaycastHit2D hit = Physics2D.BoxCast(
            pos,
            groundCheckSize,
            0f,
            Vector2.down,
            groundCastDistance,
            groundLayer
        );

        return hit.collider;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
#endif

    // ---- If you already have health/damage on enemy, keep your existing methods below ----
    public int health = 3;

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0) Destroy(gameObject);
    }
}
