using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 3;
    public Transform healthBarFill;
    private int currentHealth;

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
        Debug.Log("Enemy died");
        Destroy(gameObject);
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
            healthBarFill.localScale = new Vector3(currentHealth / (float)maxHealth, 1f, 1f);
    }
}