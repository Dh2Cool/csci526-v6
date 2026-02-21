using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;

    private float direction;

    public void Launch(float dir)
    {
        direction = dir;
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        Vector2 move = Vector2.right * direction * speed * Time.deltaTime;

        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, move.normalized, move.magnitude);
        foreach (RaycastHit2D hit in hits)
        {
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }

        transform.Translate(move);
    }
}