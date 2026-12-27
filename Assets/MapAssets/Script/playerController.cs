using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// 2D platform character controls using Unity's Input System.
/// Default sprite orientation is facing right.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class playerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float runSpeed = 8f;
    [SerializeField, Min(0f)] private float jumpForce = 10f;
    [SerializeField, Min(0f)] private float coyoteTime = 0.1f;
    [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;
    [SerializeField, Min(0.1f)] private float hurtLockDuration = 0.75f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Physics Materials")]
    public PhysicsMaterial2D frictionless;
    public PhysicsMaterial2D ground;

    [Header("Attack")]
    [SerializeField] private UnityEvent onAttack;

    [Header("Hurt and Death")]
    public bool isHurt;
    [Min(0f)] public float HurtForce = 5f;
    public bool isDeath;

    private Rigidbody2D body;
    private Collider2D coll;
    private InputAction moveAction;
    private InputAction runAction;
    private InputAction crouchAction;
    private InputAction jumpAction;
    private InputAction attackAction;
    private playerAnimation animationController;
    private Attack playerAttack;
    private float moveInput;
    public bool isCrouch;
    public bool isAttack;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private float hurtLockCounter;
    private int jumpsRemaining = 2;
    private readonly HashSet<Collider2D> groundColliders = new HashSet<Collider2D>();

    public bool IsGrounded => groundColliders.Count > 0;
    public bool IsGroundedForAnimation => IsGrounded || coyoteCounter > 0f;
    public bool IsCrouching => isCrouch;
    public bool IsMoving => Mathf.Abs(moveInput) > 0.01f;
    public bool IsRunning => IsMoving && runAction != null && runAction.IsPressed();

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animationController = GetComponentInChildren<playerAnimation>();
        playerAttack = GetComponent<Attack>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");

        runAction = new InputAction("Run", InputActionType.Button, "<Keyboard>/leftShift");
        runAction.AddBinding("<Keyboard>/rightShift");
        crouchAction = new InputAction("Crouch", InputActionType.Button);
        crouchAction.AddBinding("<Keyboard>/s");
        crouchAction.AddBinding("<Keyboard>/downArrow");
        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        attackAction = new InputAction("Attack", InputActionType.Button, "<Keyboard>/k");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        runAction.Enable();
        crouchAction.Enable();
        jumpAction.Enable();
        attackAction.Enable();
        jumpAction.performed += OnJump;
        attackAction.performed += OnAttack;
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJump;
        attackAction.performed -= OnAttack;
        moveAction.Disable();
        runAction.Disable();
        crouchAction.Disable();
        jumpAction.Disable();
        attackAction.Disable();
    }

    private void OnDestroy()
    {
        moveAction.Dispose();
        runAction.Dispose();
        crouchAction.Dispose();
        jumpAction.Dispose();
        attackAction.Dispose();
    }

    private void Update()
    {
        if (coll != null && frictionless != null && ground != null)
            coll.sharedMaterial = IsGrounded ? ground : frictionless;

        if (isHurt)
        {
            hurtLockCounter -= Time.deltaTime;
            if (hurtLockCounter <= 0f)
                FinishHurt();
        }

        if (isDeath || isHurt)
        {
            moveInput = 0f;
            isCrouch = false;
            return;
        }

        moveInput = moveAction.ReadValue<float>();
        isCrouch = crouchAction.IsPressed();

        if (spriteRenderer != null)
        {
            if (moveInput < 0f) spriteRenderer.flipX = true;
            else if (moveInput > 0f) spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        if (isDeath || isHurt)
        {
            jumpBufferCounter = 0f;
            return;
        }

        // Read movement at the physics rate so the latest input is used for each step.
        moveInput = moveAction.ReadValue<float>();
        float currentSpeed = runAction.IsPressed() ? runSpeed : moveSpeed;
        body.linearVelocity = new Vector2(moveInput * currentSpeed, body.linearVelocity.y);

        if (groundColliders.Count > 0)
        {
            coyoteCounter = coyoteTime;
            if (body.linearVelocity.y <= 0.01f)
                jumpsRemaining = 2;
        }
        else
            coyoteCounter = Mathf.Max(0f, coyoteCounter - Time.fixedDeltaTime);

        jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.fixedDeltaTime);
        if (jumpBufferCounter > 0f && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            jumpsRemaining--;
            groundColliders.Clear();
            if (animationController != null)
                animationController.PlayJump();
        }
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isHurt || isDeath) return;
        jumpBufferCounter = jumpBufferTime;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (isHurt || isDeath) return;
        // Do not queue an attack while airborne; it must not fire after landing.
        if (!IsGrounded)
            return;

        isAttack = true;
        if (animationController != null)
            animationController.PlayAttack();
        if (playerAttack != null)
        {
            Vector2 attackDirection = spriteRenderer != null && spriteRenderer.flipX
                ? Vector2.left
                : Vector2.right;
            playerAttack.PerformAttack(attackDirection);
        }
        onAttack?.Invoke();
    }

    public void FinishAttack()
    {
        isAttack = false;
    }

    /// <summary>Called by Character.onHurt with the attacking object's transform.</summary>
    public void GetHurt(Transform attacker)
    {
        if (isDeath || attacker == null) return;

        isHurt = true;
        hurtLockCounter = hurtLockDuration;
        jumpBufferCounter = 0f;
        body.linearVelocity = Vector2.zero;
        Vector2 direction = new Vector2(transform.position.x - attacker.position.x, 0f).normalized;
        body.AddForce(direction * HurtForce, ForceMode2D.Impulse);
    }

    public void FinishHurt()
    {
        isHurt = false;
        hurtLockCounter = 0f;
    }

    /// <summary>Called by Character.onDeath.</summary>
    public void PlayerDeath()
    {
        if (isDeath) return;

        isDeath = true;
        isAttack = false;
        isCrouch = false;
        moveInput = 0f;
        jumpBufferCounter = 0f;
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

        moveAction.Disable();
        runAction.Disable();
        crouchAction.Disable();
        jumpAction.Disable();
        attackAction.Disable();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        bool hasGroundContact = false;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                hasGroundContact = true;
                break;
            }
        }

        if (hasGroundContact) groundColliders.Add(collision.collider);
        else groundColliders.Remove(collision.collider);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        groundColliders.Remove(collision.collider);
    }
}
