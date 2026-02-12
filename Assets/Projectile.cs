using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(float direction)
    {
        rb.velocity = new Vector2(direction * speed, 0f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyPatrol enemy = collision.GetComponent<EnemyPatrol>();
        if (enemy != null)
        {
            enemy.TakeDamage(1);
        }

        Destroy(gameObject);
    }
}
