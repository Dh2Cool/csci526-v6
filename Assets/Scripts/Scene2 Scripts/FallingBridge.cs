using UnityEngine;
using System.Collections;

public class FallingBridge : MonoBehaviour
{
    public Transform rotatingPart;
    public float spinSpeed = 180f;
    public float fallDelay = 1f;

    private bool triggered = false;
    private bool spinning = true;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        if (spinning && rotatingPart != null)
        {
            rotatingPart.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;

        PlayerController player = collision.gameObject.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            triggered = true;
            spinning = false;
            StartCoroutine(FallAndDestroy());
        }
    }

    IEnumerator FallAndDestroy()
    {
        yield return new WaitForSeconds(fallDelay);

        rb.bodyType = RigidbodyType2D.Dynamic;

        yield return new WaitForSeconds(2f);

        Destroy(gameObject);
    }
}