using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(DistanceJoint2D))]
public class WreckingBall : MonoBehaviour
{
    [Header("Swing Start")]
    public float startImpulseX = 2f;
    public float startImpulseY = 0f;

    [Header("Damage")]
    public int damageAmount = 1;
    public float damageCooldown = 1f;

    private Rigidbody2D rb;
    private float lastDamageTime = -10f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.WakeUp();
        rb.AddForce(new Vector2(startImpulseX, startImpulseY), ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void TryDamage(GameObject hitObject)
    {
        if (!hitObject.CompareTag("Player")) return;
        if (Time.time - lastDamageTime < damageCooldown) return;

        PlayerController player = hitObject.GetComponent<PlayerController>();
        if (player == null) return;

        lastDamageTime = Time.time;
        player.TakeDamage(damageAmount);

        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.RegisterWreckingBallHit(player.transform.position);
        }
    }
}