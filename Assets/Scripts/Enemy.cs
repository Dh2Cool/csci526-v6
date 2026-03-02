using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int currentHealth;

    public int maxHealth = 3;
    public Transform healthBarFill;
    public int contactDamage = 1;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHealthBar();
        Debug.Log($"Enemy took damage. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (AnalyticsManager.Instance != null)
        {
            Vector2 deathPosition = transform.position;
            AnalyticsManager.Instance.RegisterEnemyDeath(deathPosition);
        }

        Debug.Log("Enemy died");
        Destroy(gameObject);
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
            healthBarFill.localScale = new Vector3(currentHealth / (float)maxHealth, 1f, 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(contactDamage);
        }
    }
}