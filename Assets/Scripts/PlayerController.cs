using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Clone Settings")]
    public bool isActive = true;
    public bool isOriginal = true;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float moveInput;
    private bool isGrounded = false;
    private float facingDirection = 1f;

    public InventoryManager inventory;
    public Gun gun;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // --- VISUAL DEBUG: Gray = Inactive, White = Active ---
        if (isActive)
        {
            sr.color = Color.white;
        }
        else
        {
            sr.color = Color.gray;
        }

        // --- GROUND CHECK (Using linearVelocity) ---
        isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.01f;
    }

    void FixedUpdate()
    {
        if (!isActive)
        {
            // Stop horizontal movement, keep vertical gravity
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        // Apply movement
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        moveInput = context.ReadValue<float>();

        if (moveInput > 0)
        {
            sr.flipX = false;
            facingDirection = 1f;
        }
        else if (moveInput < 0)
        {
            sr.flipX = true;
            facingDirection = -1f;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        if (context.performed && isGrounded)
        {
            // Jump using linearVelocity
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void OnClone(InputAction.CallbackContext context)
    {
        // Only the ACTIVE player can initiate the clone swap
        if (context.performed && isActive)
        {
            Debug.Log($"{gameObject.name} pressed Shift. Requesting Clone/Swap.");
            CloneManager.Instance.HandleCloneInput(this);
        }
    }

    // ... (Keep your Weapon and Damage methods the same) ...

    public void SetActiveState(bool state)
    {
        isActive = state;
        if (!state) moveInput = 0; // Stop running animation/logic
    }
}