using UnityEngine;

public class WreckingBall : MonoBehaviour
{
    [Header("Setup")]
    public Transform anchor;
    [Tooltip("Drag the child AttachPoint object here")]
    public Transform attachPoint;

    [Header("Swing Dynamics")]
    public float boostForce = 15f;

    [Header("Damage")]
    public int damageAmount = 1;
    public float damageCooldown = 1f;

    private LineRenderer lr;
    private Rigidbody2D rb;
    private float lastDamageTime = -10f;

    void Start()
    {
        lr = GetComponent<LineRenderer>();
        rb = GetComponent<Rigidbody2D>();

        // Ensure the Line Renderer has 2 points
        lr.positionCount = 2;

        // Lower air resistance so it keeps swinging
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.05f;
    }

    void Update()
    {
        // Draw the visual chain from the anchor to the new Attach Point
        if (anchor != null && attachPoint != null)
        {
            lr.SetPosition(0, anchor.position);
            lr.SetPosition(1, attachPoint.position);
        }
    }

    void FixedUpdate()
    {
        // If the ball gets stopped, kickstart it toward the center
        if (rb.linearVelocity.magnitude < 0.5f)
        {
            float pushDirection = transform.position.x < anchor.position.x ? 1f : -1f;
            rb.AddForce(Vector2.right * boostForce * pushDirection, ForceMode2D.Impulse);
        }
        else
        {
            // Give a tiny continuous boost to fight gravity decay
            rb.AddForce(rb.linearVelocity.normalized * (boostForce * 0.2f));
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        AttemptDamage(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        AttemptDamage(collision.gameObject);
    }

    private void AttemptDamage(GameObject hitObject)
    {
        if (hitObject.CompareTag("Player"))
        {
            if (Time.time - lastDamageTime < damageCooldown) return;

            PlayerController player = hitObject.GetComponent<PlayerController>();
            if (player != null)
            {
                lastDamageTime = Time.time;
                player.TakeDamage(damageAmount);

                if (AnalyticsManager.Instance != null)
                {
                    AnalyticsManager.Instance.RegisterWreckingBallHit(player.transform.position);
                }
            }
        }
    }
}