using UnityEngine;

public class EnemyStompZone : MonoBehaviour
{
    public BabyEnemy enemy;
    public float bounceForce = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null) return;

        if (playerRb.linearVelocity.y < 0f)
        {
            enemy.TakeStomp();
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
        }
    }
}