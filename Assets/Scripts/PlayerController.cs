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

    [Header("Combat")]
    [HideInInspector]
    public Weapon weapon;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float moveInput;
    private bool isGrounded;
    private PlayerInput playerInput;

    private bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();

        weapon = GetComponentInChildren<Weapon>();

        if (weapon == null)
            Debug.LogError($"{gameObject.name} has NO Weapon child!");
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        // Visual indicator for active player
        if (sr != null)
            sr.color = isActive ? Color.white : Color.gray;

        if (rb != null)
            isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
    }

    void FixedUpdate()
    {
        if (!isActive || isDead) return;

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // -------- INPUT --------

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!isActive || isDead) return;

        moveInput = context.ReadValue<float>();

        if (moveInput > 0) sr.flipX = false;
        if (moveInput < 0) sr.flipX = true;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!isActive || isDead) return;

        if (context.performed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void OnClone(InputAction.CallbackContext context)
    {
        if (!isActive || isDead) return;
        if (!context.performed) return;

        if (CloneManager.Instance == null)
        {
            Debug.LogError("CloneManager Instance is NULL!");
            return;
        }

        CloneManager.Instance.HandleCloneInput(this);
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (!isActive || isDead) return;
        if (!context.performed) return;

        if (weapon == null)
        {
            Debug.LogError("Weapon reference is NULL on PlayerController");
            return;
        }

        float direction = sr.flipX ? -1f : 1f;
        weapon.Fire(direction);
    }

    // -------- HEALTH --------

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took damage. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log($"{gameObject.name} died.");

        // If clone dies → notify clone manager
        if (!isOriginal && CloneManager.Instance != null)
        {
            CloneManager.Instance.NotifyCloneDied(this);
        }

        // If original dies → trigger game over
        if (isOriginal && GameManager.Instance != null)
        {
            GameManager.Instance.SetGameOver();
        }

        Destroy(gameObject);
    }

    // -------- ACTIVE STATE --------

    public void SetActiveState(bool state)
    {
        if (isDead) return;

        isActive = state;
        moveInput = 0;

        if (playerInput != null)
            playerInput.enabled = state;

        if (rb != null)
        {
            if (state)
            {
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
            }
        }

        SimpleSwing swing = GetComponent<SimpleSwing>();
        if (swing != null && !state)
            swing.ForceDetach();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (!isActive) return;
        if (!context.performed) return;

        Debug.Log("OnFire input received");
        Debug.Log($"{gameObject.name} RECEIVED FIRE INPUT");

        if (weapon == null)
        {
            Debug.LogError("Weapon reference is NULL on PlayerController");
            return;
        }

        float direction = sr.flipX ? -1f : 1f;
        weapon.Fire(direction);
    }
}
