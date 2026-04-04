using UnityEngine;

public class SawHazard : MonoBehaviour
{
        public float spinSpeed = 360f;

    public int damage = 999;

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
            player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}