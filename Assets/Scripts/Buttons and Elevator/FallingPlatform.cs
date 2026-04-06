using UnityEngine;
using System.Collections;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 2f;

    private Rigidbody2D rb;
    private bool isTriggered = false;
    private bool canTrigger = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        StartCoroutine(EnableTriggerAfterStart());
    }

    private IEnumerator EnableTriggerAfterStart()
    {
        yield return null; // wait 1 frame so starting overlaps do not trigger it
        canTrigger = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!canTrigger || isTriggered) return;

        PlayerController player = collision.collider.GetComponent<PlayerController>();
        if (player != null)
        {
            isTriggered = true;
            StartCoroutine(FallAfterDelay());
        }
    }

    private IEnumerator FallAfterDelay()
    {
        yield return new WaitForSeconds(fallDelay);

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 1f;
        }
    }
}