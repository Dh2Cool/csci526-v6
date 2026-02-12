using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Jump Feel")]
    public float fallMultiplier = 2f;
    public float lowJumpMultiplier = 1.5f;

    [Header("Attack")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireCooldown = 0.3f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;

    private float moveInput;
    private bool isGrounded;
    private float facingDirection = 1f;
    private float lastFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Horizontal movement
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Better fall physics
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !Keyboard.current.spaceKey.isPressed)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        // Animator updates (safe if animator exists)
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(moveInput));
            animator.SetBool("IsGrounded", isGrounded);
        }
    }

    // Movement input
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();

        if (moveInput > 0)
        {
            facingDirection = 1f;
            sr.flipX = false;
        }
        else if (moveInput < 0)
        {
            facingDirection = -1f;
            sr.flipX = true;
        }
    }

    // Jump input
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    // Fire input
    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed && Time.time > lastFireTime + fireCooldown)
        {
            lastFireTime = Time.time;

            if (projectilePrefab != null && firePoint != null)
            {
                GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
             
             
                projectile.GetComponent<Projectile>().Launch(facingDirection);

            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
