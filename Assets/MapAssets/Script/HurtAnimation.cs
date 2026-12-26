using UnityEngine;

/// <summary>
/// Releases the player's movement lock after the Hurt animation exits.
/// Attach this behaviour to the Hurt Animator state.
/// </summary>
public class HurtAnimation : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerController controller = animator.GetComponentInParent<playerController>();
        if (controller != null)
            controller.FinishHurt();
    }
}
