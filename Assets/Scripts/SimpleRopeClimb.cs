using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleRopeClimb : MonoBehaviour
{
    public float climbSpeed = 4f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private bool isClimbing = false;
    private float verticalInput;
    private float ropeX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isClimbing) return;

        // Lock player X position to rope
        transform.position = new Vector2(ropeX, transform.position.y);

        // Apply vertical movement
        rb.linearVelocity = new Vector2(0f, verticalInput * climbSpeed);
    }

    // 🔹 INPUT — Climb axis
    public void OnClimb(InputAction.CallbackContext context)
    {
        verticalInput = context.ReadValue<float>();
    }

    // 🔹 INPUT — Jump to detach
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!isClimbing) return;

        if (context.performed)
        {
            Detach();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // 🔹 ROPE DETECTION
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Rope>() != null)
        {
            Attach(other.transform);
        }
    }

    void Attach(Transform rope)
    {
        isClimbing = true;
        ropeX = rope.position.x;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    void Detach()
    {
        isClimbing = false;
        rb.gravityScale = 1f;
    }

    public void ForceDetach()
    {
        if (isClimbing)
            Detach();
    }
}