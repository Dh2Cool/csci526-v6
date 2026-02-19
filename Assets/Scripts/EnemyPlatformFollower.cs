using UnityEngine;

namespace EnemyAI
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class EnemyPlatformFollower : MonoBehaviour
    {
        [Header("Follow Settings")]
        public float moveSpeed = 2.5f;
        public float followDistance = 6f;

        [Header("Ground / Platform Check")]
        public LayerMask groundLayer;
        public Transform groundCheck; // place at enemy feet
        public Vector2 groundCheckSize = new Vector2(0.6f, 0.15f);
        public float groundCastDistance = 0.15f;

        [Header("Target")]
        public Transform player; // assign Player transform in Inspector

        private Rigidbody2D rb;
        private Collider2D enemyCol;

        private Collider2D myPlatform;
        private Collider2D playerPlatform;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            enemyCol = GetComponent<Collider2D>();

            // Prevent tunneling through platforms
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.freezeRotation = true;

            // Must be a solid collider for platform collision
            enemyCol.isTrigger = false;
        }

        private void Update()
        {
            if (player == null || groundCheck == null) return;

            myPlatform = GetPlatformBelow(groundCheck.position);
            playerPlatform = GetPlatformBelow(player.position);

            bool samePlatform = (myPlatform != null && playerPlatform != null && myPlatform == playerPlatform);
            float dist = Vector2.Distance(transform.position, player.position);

            if (samePlatform && dist <= followDistance)
            {
                FollowPlayer();
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }

        private void FollowPlayer()
        {
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
        }

        private Collider2D GetPlatformBelow(Vector2 pos)
        {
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
    }
}
