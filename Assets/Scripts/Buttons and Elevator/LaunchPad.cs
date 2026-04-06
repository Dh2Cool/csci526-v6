using UnityEngine;

public class LaunchPad : MonoBehaviour
{
    public Transform pivot;
    public float launchAngle = 45f;
    public float rotateSpeed = 180f;
    public float launchForce = 14f;

    private Quaternion startRotation;
    private Quaternion targetRotation;
    private bool activated = false;
    private bool returning = false;
    private Rigidbody2D playerRb;

    void Start()
    {
        if (pivot == null)
        {
            pivot = transform.parent;
        }

        startRotation = pivot.rotation;
        targetRotation = startRotation * Quaternion.Euler(0f, 0f, launchAngle);
    }

    void Update()
    {
        if (!activated) return;

        if (!returning)
        {
            pivot.rotation = Quaternion.RotateTowards(
                pivot.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );

            if (Quaternion.Angle(pivot.rotation, targetRotation) < 0.5f)
            {
                LaunchPlayer();
                returning = true;
            }
        }
        else
        {
            pivot.rotation = Quaternion.RotateTowards(
                pivot.rotation,
                startRotation,
                rotateSpeed * Time.deltaTime
            );

            if (Quaternion.Angle(pivot.rotation, startRotation) < 0.5f)
            {
                pivot.rotation = startRotation;
                activated = false;
                returning = false;
            }
        }
    }

    public void Activate()
    {
        activated = true;
        returning = false;
    }

    private void LaunchPlayer()
    {
        if (playerRb == null) return;

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0f);
        playerRb.AddForce(pivot.up * launchForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<PlayerController>() == null) return;

        playerRb = collision.collider.attachedRigidbody;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<PlayerController>() == null) return;

        if (playerRb == collision.collider.attachedRigidbody)
        {
            playerRb = null;
        }
    }
}