using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 5;
    public int contactDamage = 1;
    public float damageCooldown = 1f;

    [Header("Chase Settings")]
    public float detectionRange = 5f;
    public float chaseSpeed = 3f;

    [Header("Health Bar")]
    public Transform healthBarFill;   // <-- THIS is what shows in Inspector

    private int currentHealth;
    private float lastDamageTime;
    private Transform player;
    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    void Update()
    {
        ChasePlayer();
        UpdateHealthBar();
    }

    void ChasePlayer()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            transform.position += (Vector3)dir * chaseSpeed * Time.deltaTime;
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    System.Collections.IEnumerator FlashRed()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = originalColor;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController p = other.GetComponent<PlayerController>();

        if (p != null)
        {
            if (Time.time > lastDamageTime + damageCooldown)
            {
                p.TakeDamage(contactDamage);
                lastDamageTime = Time.time;
            }
        }
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            float percent = (float)currentHealth / maxHealth;

            healthBarFill.localScale = new Vector3(percent, 1f, 1f);
            healthBarFill.localPosition = new Vector3(-(1 - percent) * 0.5f, 0f, 0f);
        }
    }
}
