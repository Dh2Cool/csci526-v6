using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("State")]
    public bool isActive = true;
    public bool isOriginal = true;

    [Header("Health")]
    public int maxHealth = 3;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float moveInput;
    private bool isGrounded;
    private PlayerInput playerInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();
    }
    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        // Visual indicator for active player
        sr.color = isActive ? Color.white : Color.gray;

        // Simple grounded check
        isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
    }

    //void FixedUpdate()
    //{
    //    if (!isActive)
    //    {
    //        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    //        return;
    //    }

    //    rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    //}
    void FixedUpdate()
    {
        if (!isActive) return;

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }


    // -------- INPUT --------

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        moveInput = context.ReadValue<float>();

        if (moveInput > 0) sr.flipX = false;
        if (moveInput < 0) sr.flipX = true;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        if (context.performed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void OnClone(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        if (context.performed)
        {
            CloneManager.Instance.HandleCloneInput(this);
        }
    }

    // -------- HEALTH --------

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took damage. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{gameObject.name} died.");

        if (CloneManager.Instance != null)
            CloneManager.Instance.NotifyCloneDied(this);

        Destroy(gameObject);
    }

    // -------- ACTIVE STATE --------

    //public void SetActiveState(bool state)
    //{
    //    isActive = state;
    //    moveInput = 0;

    //   // if (playerInput != null)
    //      //  playerInput.enabled = state;
    //}
    public void SetActiveState(bool state)
    {
        isActive = state;
        moveInput = 0;

        // Turn physics ON/OFF
        if (rb != null)
        {
            if (state)
            {
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
            else
            {
                // Stop horizontal motion immediately
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

                // Freeze left/right movement but allow falling
                rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
            }
        }



        // Force detach swing if becoming inactive
        SimpleSwing swing = GetComponent<SimpleSwing>();
        if (swing != null && !state)
            swing.ForceDetach();
    }

}
