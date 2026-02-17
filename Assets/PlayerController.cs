using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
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
        // Ground check
        isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.01f;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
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
        if (context.performed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
  

    public void OnSwitchWeapon(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            inventory.ToggleGun();
        }
    }
    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed && inventory.IsGunActive())
        {
            gun.Fire(facingDirection);
        }
    }
    public int health = 5;

    public void TakeDamage(int amount)
    {
        health -= amount;

        Debug.Log("PLAYER HEALTH: " + health);

        if (health <= 0)
        {
            Debug.Log("PLAYER DIED");
            transform.position = Vector3.zero;
            health = 5;
        }
    }



}
