using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform leftPoint;
    public Transform rightPoint;
    public float moveSpeed = 2f;
    public float chaseRange = 4f;

    [Header("Advanced Settings")]
    public float stopChaseRange = 6f;
    public float idleTimeAtPoint = 1f;
    public bool requireFacingPlayerToChase = false;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    private bool movingRight = true;
    private bool isIdle = false;
    private float idleTimer = 0f;
    private bool isKnockedBack = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        if (isKnockedBack)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < chaseRange && CanSeePlayer())
        {
            ChasePlayer();
        }
        else if (distanceToPlayer > stopChaseRange)
        {
            Patrol();
        }

        ClampPosition();
        UpdateAnimation();
        FlipSprite();
    }

    void Patrol()
    {
        if (isIdle)
        {
            idleTimer += Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            if (idleTimer >= idleTimeAtPoint)
            {
                isIdle = false;
                idleTimer = 0f;
                movingRight = !movingRight;
            }

            return;
        }

        if (movingRight)
        {
            rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);

            if (transform.position.x >= rightPoint.position.x)
                isIdle = true;
        }
        else
        {
            rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);

            if (transform.position.x <= leftPoint.position.x)
                isIdle = true;
        }
    }

    void ChasePlayer()
    {
        float direction = Mathf.Sign(player.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    bool CanSeePlayer()
    {
        if (!requireFacingPlayerToChase)
            return true;

        float directionToPlayer = player.position.x - transform.position.x;

        if (movingRight && directionToPlayer > 0)
            return true;

        if (!movingRight && directionToPlayer < 0)
            return true;

        return false;
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, leftPoint.position.x, rightPoint.position.x);
        transform.position = pos;
    }

    void FlipSprite()
    {
        if (rb.linearVelocity.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (rb.linearVelocity.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void UpdateAnimation()
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
    }

    public void ApplyKnockback(Vector2 force, float duration)
    {
        isKnockedBack = true;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(force, ForceMode2D.Impulse);
        Invoke(nameof(ResetKnockback), duration);
    }

    void ResetKnockback()
    {
        isKnockedBack = false;
    }

    void OnDrawGizmosSelected()
    {
        if (leftPoint != null && rightPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(leftPoint.position, rightPoint.position);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopChaseRange);
    }
}
