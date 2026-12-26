using UnityEngine;

/// <summary>
/// Clears the controller's attack flag when an attack state exits.
/// Add this StateMachineBehaviour to Attack1, Attack2, and Attack3.
/// </summary>
public class AttackFinish : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerController controller = animator.GetComponentInParent<playerController>();
        if (controller != null)
            controller.FinishAttack();
    }
}
