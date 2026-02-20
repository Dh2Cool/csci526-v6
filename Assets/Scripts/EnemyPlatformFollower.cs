using UnityEngine;

namespace EnemyAI
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class EnemyPlatformFollower : MonoBehaviour
    {
        [Header("Chase Settings")]
        public float moveSpeed = 2.5f;
        public float followDistance = 8f;
        public float stopDistance = 0.3f;

        [Header("Jump Chase")]
        public float jumpForce = 9f;
        public float playerAboveThreshold = 1.0f;
        public float jumpCooldown = 0.6f;

        [Header("Ground Check")]
        public Transform groundCheck; // place at enemy feet
        public Vector2 groundCheckSize = new Vector2(0.6f, 0.15f);
        public LayerMask groundLayer;

        [Header("Ledge Detection")]
        public Transform ledgeCheck; // place slightly in front + down from feet
        public float ledgeCheckDistance = 0.25f;
        public bool preventFallingOffLedges = true;

        [Header("Patrol (Optional)")]
        public bool usePatrolWhenIdle = true;
        public Transform leftPoint;
        public Transform rightPoint;
        public float patrolPauseDistance = 0.1f;

        [Header("Target")]
        public Transform player;

        private Rigidbody2D rb;
        private Collider2D enemyCol;
        private SpriteRenderer sr;

        private bool isGrounded;
        private float lastJumpTime = -999f;
        private int patrolDir = 1; // 1 = right, -1 = left

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            enemyCol = GetComponent<Collider2D>();
            sr = GetComponent<SpriteRenderer>();

            // Physics safety
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.freezeRotation = true;

            // Solid collider
            enemyCol.isTrigger = false;
        }

        private void Update()
        {
            CheckGrounded();

            if (player == null)
            {
                HandlePatrol();
                return;
            }

            float dx = player.position.x - transform.position.x;
            float dy = player.position.y - transform.position.y;
            float absDx = Mathf.Abs(dx);

            bool playerInRange = absDx <= followDistance;

            if (playerInRange)
            {
                HandleChase(dx, dy, absDx);
            }
            else
            {
                HandlePatrol();
            }
        }

        private void HandleChase(float dx, float dy, float absDx)
        {
            // Stop if very close
            if (absDx <= stopDistance)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            float dir = Mathf.Sign(dx);

            // Ledge protection: don't walk if no ground ahead
            if (preventFallingOffLedges && isGrounded && !HasGroundAhead(dir))
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
            }

            // Visual flip
            if (sr != null)
                sr.flipX = dir < 0f;

            // Jump if player is above, enemy is grounded, and jump cooldown passed
            bool canJump = Time.time >= lastJumpTime + jumpCooldown;
            if (isGrounded && canJump && dy > playerAboveThreshold)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                lastJumpTime = Time.time;
            }
        }

        private void HandlePatrol()
        {
            if (!usePatrolWhenIdle || leftPoint == null || rightPoint == null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            // Decide patrol target
            Transform targetPoint = (patrolDir > 0) ? rightPoint : leftPoint;
            float dx = targetPoint.position.x - transform.position.x;

            // Reached point -> switch direction
            if (Mathf.Abs(dx) <= patrolPauseDistance)
            {
                patrolDir *= -1;
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            float dir = Mathf.Sign(dx);

            // Ledge protection during patrol
            if (preventFallingOffLedges && isGrounded && !HasGroundAhead(dir))
            {
                patrolDir *= -1; // turn around
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);

            if (sr != null)
                sr.flipX = dir < 0f;
        }

        private void CheckGrounded()
        {
            if (groundCheck == null)
            {
                isGrounded = false;
                return;
            }

            isGrounded = Physics2D.OverlapBox(
                groundCheck.position,
                groundCheckSize,
                0f,
                groundLayer
            ) != null;
        }

        private bool HasGroundAhead(float dir)
        {
            if (ledgeCheck == null)
                return true; // if no ledgeCheck assigned, don't block movement

            Vector2 origin = ledgeCheck.position;
            origin.x += dir * 0.15f; // small forward offset

            RaycastHit2D hit = Physics2D.Raycast(
                origin,
                Vector2.down,
                ledgeCheckDistance,
                groundLayer
            );

            return hit.collider != null;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            // GroundCheck box
            if (groundCheck != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
            }

            // LedgeCheck ray
            if (ledgeCheck != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(
                    ledgeCheck.position,
                    ledgeCheck.position + Vector3.down * ledgeCheckDistance
                );
            }

            // Follow range (horizontal visual)
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                transform.position + Vector3.left * followDistance,
                transform.position + Vector3.right * followDistance
            );
        }
#endif
    }
}