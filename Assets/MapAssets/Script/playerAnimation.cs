using UnityEngine;

/// <summary>
/// Sends movement and action state from playerController to the Animator.
/// </summary>
public class playerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private playerController controller;

    private static readonly int VelocityX = Animator.StringToHash("VelocityX");
    private static readonly int VelocityY = Animator.StringToHash("VelocityY");
    private static readonly int IsGround = Animator.StringToHash("isGround");
    private static readonly int IsCrouch = Animator.StringToHash("isCrouch");
    private static readonly int IsAttack = Animator.StringToHash("isAttack");
    private static readonly int IsDead = Animator.StringToHash("isDead");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsRunning = Animator.StringToHash("isRunning");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Hurt = Animator.StringToHash("hurt");

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
        if (body == null) body = GetComponentInParent<Rigidbody2D>();
        if (controller == null) controller = GetComponentInParent<playerController>();
    }

    private void Update()
    {
        if (animator == null || body == null || controller == null) return;

        animator.SetFloat(VelocityX, Mathf.Abs(body.linearVelocity.x));
        animator.SetFloat(VelocityY, body.linearVelocity.y);
        animator.SetBool(IsGround, controller.IsGroundedForAnimation);
        animator.SetBool(IsCrouch, controller.IsCrouching);
        animator.SetBool(IsAttack, controller.isAttack);
        animator.SetBool(IsDead, controller.isDeath);
        animator.SetBool(IsWalking, controller.IsMoving && !controller.IsRunning);
        animator.SetBool(IsRunning, controller.IsRunning);
    }

    /// <summary>Called by playerController when K is pressed.</summary>
    public void PlayAttack()
    {
        if (animator != null && controller != null && controller.IsGrounded)
            animator.SetTrigger(Attack);
    }

    /// <summary>Called only when a buffered jump is actually performed.</summary>
    public void PlayJump()
    {
        if (animator != null)
            animator.SetTrigger(Jump);
    }

    /// <summary>Connect this to Character.onHurt in the Inspector.</summary>
    public void PlayHurt()
    {
        if (animator != null && controller != null && !controller.isDeath)
            animator.SetTrigger(Hurt);
    }
}
