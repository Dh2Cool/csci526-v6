using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public AudioClip collectSound;
    private AudioSource audioSource; 
    
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    [HideInInspector] public float speedMultiplier = 1f;
    private bool isOnIce = false;
    public float iceDeceleration = 1.5f;
    public float iceSpeedMultiplier = 1.5f;

    [Header("State")]
    public bool isActive = true;
    public bool isOriginal = true;

    [Header("Health")]
    public int maxHealth = 5;
    public Transform healthBarFill;

    [Header("Combat")]
    [HideInInspector]
    public Weapon weapon;

    [Header("Key System")]
    public bool hasKey = false;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private PlayerInput playerInput;

    private float moveInput;
    private bool isGrounded;
    private bool isDead = false;

    private bool isOnSand = false;

    void Awake()
    {
        CacheComponents();
        ValidateWeapon();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        InitialiseHealth();
    }

    void Update()
    {
        RefreshVisuals();
        CheckGrounded();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        ApplyMovement();
    }

    private void CacheComponents()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();
        weapon = GetComponentInChildren<Weapon>();
    }

    private void ValidateWeapon()
    {
        if (weapon == null)
            Debug.LogError($"{gameObject.name} has NO Weapon child!");
    }

    private void InitialiseHealth()
    {
        currentHealth = maxHealth;
    }

    private void RefreshVisuals()
    {
        if (sr == null) return;
        sr.color = isActive ? Color.white : Color.gray;
    }

    private void CheckGrounded()
    {
        if (rb == null) return;
        isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
    }

    private void UpdateAnimator()
    {
        if (anim == null || rb == null) return;

        anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetFloat("YVelocity", rb.linearVelocity.y);
    }

    private void ApplyMovement()
    {
        if (isDead) return;
        if (!isActive) return;

        float baseSpeed = moveSpeed * speedMultiplier;

        if (isOnIce)
            baseSpeed *= iceSpeedMultiplier;

        float targetX = moveInput * baseSpeed;

        if (isOnIce)
        {
            if (Mathf.Abs(moveInput) > 0.01f)
            {
                rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);
            }
            else
            {
                float newX = Mathf.MoveTowards(
                    rb.linearVelocity.x,
                    0f,
                    iceDeceleration * Time.fixedDeltaTime
                );

                rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);
        }
    }
    public void PlayCollectSound()
    {
        if (collectSound != null)
        {
            audioSource.PlayOneShot(collectSound);
        }
    }
    public void SetOnIce(bool state)
    {
        isOnIce = state;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (isDead || !isActive) return;

        moveInput = context.ReadValue<float>();
        UpdateFacingDirection();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;
        TryJump();
    }

    public void OnClone(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;
        TrySpawnClone();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;
        TryFire();
    }

    public void OnGetKey(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;

        GiveKey();
    }

    private void UpdateFacingDirection()
    {
        if (moveInput > 0)
            sr.flipX = false;
        else if (moveInput < 0)
            sr.flipX = true;
    }

    private void TryJump()
    {
        if (isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (AnalyticsManager.Instance != null)
            AnalyticsManager.Instance.RegisterJump();
    }

    private void TrySpawnClone()
    {
        if (CloneManager.Instance == null)
        {
            Debug.LogError("CloneManager Instance is NULL!");
            return;
        }

        CloneManager.Instance.HandleCloneInput(this);
    }

    private void TryFire()
    {
        if (weapon == null)
        {
            Debug.LogError("Weapon reference is NULL on PlayerController");
            return;
        }

        float direction = sr.flipX ? -1f : 1f;
        weapon.Fire(direction);
    }

    public void GiveKey()
    {
        hasKey = true;
        Debug.Log($"{gameObject.name} received a key.");
    }

    public void UseKey()
    {
        hasKey = false;
        Debug.Log($"{gameObject.name} used a key.");
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took damage. HP: {currentHealth}");

        UpdateHealthBar();
        CheckDeath();
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null) return;

        float fillAmount = currentHealth / (float)maxHealth;
        healthBarFill.localScale = new Vector3(fillAmount, 1f, 1f);
    }

    private void CheckDeath()
    {
        if (currentHealth > 0) return;
        Die();
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        if (AnalyticsManager.Instance != null)
        {
            Vector2 deathPosition = transform.position;
            AnalyticsManager.Instance.RegisterPlayerDeath(deathPosition, isOriginal);
        }

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();

        gameObject.SetActive(false);
    }

    private void NotifyOnDeath()
    {
        if (!isOriginal)
            NotifyCloneDeath();
        else
            NotifyOriginalDeath();
    }

    private void NotifyCloneDeath()
    {
        if (CloneManager.Instance != null)
            CloneManager.Instance.NotifyCloneDied(this);
    }

    private void NotifyOriginalDeath()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }

    public void SetActiveState(bool state)
    {
        if (isDead) return;

        isActive = state;
        moveInput = 0;

        ToggleInput(state);
        TogglePhysics(state);
        ToggleSwing(state);
    }

    private void ToggleInput(bool state)
    {
        if (playerInput == null) return;
        playerInput.enabled = state;
    }

    private void TogglePhysics(bool state)
    {
        if (rb == null) return;

        if (state)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            rb.constraints = RigidbodyConstraints2D.FreezeRotation
                           | RigidbodyConstraints2D.FreezePositionX;
        }
    }

    private void ToggleSwing(bool state)
    {
        if (state) return;

        SimpleSwing swing = GetComponent<SimpleSwing>();
        if (swing != null)
            swing.ForceDetach();
    }

    public void SetOnSand(bool state)
    {
        isOnSand = state;
    }

    public bool IsOnIce => isOnIce;
    public bool IsOnSand => isOnSand;
}/*using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    [HideInInspector] public float speedMultiplier = 1f;
    private bool isOnIce = false;
    public float iceDeceleration = 1.5f;
    public float iceSpeedMultiplier = 1.5f;

    [Header("State")]
    public bool isActive = true;
    public bool isOriginal = true;

    [Header("Health")]
    public int maxHealth = 5;
    public Transform healthBarFill;

    [Header("Combat")]
    [HideInInspector]
    public Weapon weapon;

    [Header("Key System")]
    public bool hasKey = false;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private PlayerInput playerInput;

    private float moveInput;
    private bool isGrounded;
    private bool isDead = false;

    private bool isOnSand = false;

    // ─────────────────────────────────────────
    // UNITY LIFECYCLE
    // ─────────────────────────────────────────

    void Awake()
    {
        CacheComponents();
        ValidateWeapon();
    }

    void Start()
    {
        InitialiseHealth();
    }

    void Update()
    {
        RefreshVisuals();
        CheckGrounded();
    }

    void FixedUpdate()
    {
        ApplyMovement();
    }

    // ─────────────────────────────────────────
    // INITIALISATION HELPERS
    // ─────────────────────────────────────────

    private void CacheComponents()
    {
        rb          = GetComponent<Rigidbody2D>();
        sr          = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();
        weapon      = GetComponentInChildren<Weapon>();
    }

    private void ValidateWeapon()
    {
        if (weapon == null)
            Debug.LogError($"{gameObject.name} has NO Weapon child!");
    }

    private void InitialiseHealth()
    {
        currentHealth = maxHealth;
    }

    // ─────────────────────────────────────────
    // UPDATE HELPERS
    // ─────────────────────────────────────────

    private void RefreshVisuals()
    {
        if (sr == null) return;
        sr.color = isActive ? Color.white : Color.gray;
    }

    private void CheckGrounded()
    {
        if (rb == null) return;
        isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
    }

    private void ApplyMovement()
    {
        if (isDead) return;
        if (!isActive) return;

        float baseSpeed = moveSpeed * speedMultiplier;

        if (isOnIce)
            baseSpeed *= iceSpeedMultiplier;

        float targetX = moveInput * baseSpeed;

        if (isOnIce)
        {
            if (Mathf.Abs(moveInput) > 0.01f)
            {
                rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);
            }
            else
            {
                float newX = Mathf.MoveTowards(
                    rb.linearVelocity.x,
                    0f,
                    iceDeceleration * Time.fixedDeltaTime
                );

                rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);
        }
    }

    public void SetOnIce(bool state)
    {
        isOnIce = state;
    }

    // ─────────────────────────────────────────
    // INPUT HANDLERS
    // ─────────────────────────────────────────

    public void OnMove(InputAction.CallbackContext context)
    {
        if (isDead || !isActive) return;

        moveInput = context.ReadValue<float>();
        UpdateFacingDirection();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;
        TryJump();
    }

    public void OnClone(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;
        TrySpawnClone();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;
        TryFire();
    }

    // 🔑 NEW INPUT FOR KEY (Bind to E)
    public void OnGetKey(InputAction.CallbackContext context)
    {
        if (isDead || !isActive || !context.performed) return;

        GiveKey();
    }

    // ─────────────────────────────────────────
    // ACTION HELPERS
    // ─────────────────────────────────────────

    private void UpdateFacingDirection()
    {
        if (moveInput > 0)
            sr.flipX = false;
        else if (moveInput < 0)
            sr.flipX = true;
    }

    private void TryJump()
    {
        if (isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (AnalyticsManager.Instance != null)
            AnalyticsManager.Instance.RegisterJump();
    }

    private void TrySpawnClone()
    {
        if (CloneManager.Instance == null)
        {
            Debug.LogError("CloneManager Instance is NULL!");
            return;
        }

        CloneManager.Instance.HandleCloneInput(this);
    }

    private void TryFire()
    {
        if (weapon == null)
        {
            Debug.LogError("Weapon reference is NULL on PlayerController");
            return;
        }

        float direction = sr.flipX ? -1f : 1f;
        weapon.Fire(direction);
    }

    // ─────────────────────────────────────────
    // KEY SYSTEM
    // ─────────────────────────────────────────

    public void GiveKey()
    {
        hasKey = true;
        Debug.Log($"{gameObject.name} received a key.");
    }

    public void UseKey()
    {
        hasKey = false;
        Debug.Log($"{gameObject.name} used a key.");
    }

    // ─────────────────────────────────────────
    // HEALTH SYSTEM
    // ─────────────────────────────────────────

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took damage. HP: {currentHealth}");

        UpdateHealthBar();
        CheckDeath();
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null) return;

        float fillAmount = currentHealth / (float)maxHealth;
        healthBarFill.localScale = new Vector3(fillAmount, 1f, 1f);
    }

    private void CheckDeath()
    {
        if (currentHealth > 0) return;
        Die();
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        if (AnalyticsManager.Instance != null)
        {
            Vector2 deathPosition = transform.position;
            AnalyticsManager.Instance.RegisterPlayerDeath(deathPosition, isOriginal);
        }

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();

        gameObject.SetActive(false);
    }

    private void NotifyOnDeath()
    {
        if (!isOriginal)
            NotifyCloneDeath();
        else
            NotifyOriginalDeath();
    }

    private void NotifyCloneDeath()
    {
        if (CloneManager.Instance != null)
            CloneManager.Instance.NotifyCloneDied(this);
    }

    private void NotifyOriginalDeath()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }

    // ─────────────────────────────────────────
    // ACTIVE STATE
    // ─────────────────────────────────────────

    public void SetActiveState(bool state)
    {
        if (isDead) return;

        isActive = state;
        moveInput = 0;

        ToggleInput(state);
        TogglePhysics(state);
        ToggleSwing(state);
    }

    private void ToggleInput(bool state)
    {
        if (playerInput == null) return;
        playerInput.enabled = state;
    }

    private void TogglePhysics(bool state)
    {
        if (rb == null) return;

        if (state)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            rb.constraints = RigidbodyConstraints2D.FreezeRotation
                           | RigidbodyConstraints2D.FreezePositionX;
        }
    }

    private void ToggleSwing(bool state)
    {
        if (state) return;

        SimpleSwing swing = GetComponent<SimpleSwing>();
        if (swing != null)
            swing.ForceDetach();
    }

    public void SetOnSand(bool state)
    {
        isOnSand = state;
    }

    public bool IsOnIce => isOnIce;
    public bool IsOnSand => isOnSand;
}*/