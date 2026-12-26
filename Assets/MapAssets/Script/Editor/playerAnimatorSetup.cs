#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Adds the Animator parameters and transitions used by playerAnimation.
/// Select the character Animator Controller asset before running the menu command.
/// </summary>
public static class playerAnimatorSetup
{
    [MenuItem("Tools/Player/Set Up Animation Conditions")]
    private static void SetUpAnimationConditions()
    {
        AnimatorController controller = Selection.activeObject as AnimatorController;
        if (controller == null && Selection.activeGameObject != null)
        {
            Animator animator = Selection.activeGameObject.GetComponentInChildren<Animator>();
            if (animator != null)
                controller = animator.runtimeAnimatorController as AnimatorController;
        }

        if (controller == null)
        {
            EditorUtility.DisplayDialog("Animator Controller Required",
                "Select the character object with an Animator, or select its Animator Controller asset in the Project window, then run this command again.", "OK");
            return;
        }

        AddParameter(controller, "VelocityX", AnimatorControllerParameterType.Float);
        AddParameter(controller, "VelocityY", AnimatorControllerParameterType.Float);
        AddParameter(controller, "isGround", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "isCrouch", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "isAttack", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "isWalking", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "isRunning", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "Attack", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "Jump", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "Hurt", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "isDead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idle = FindState(machine, "idle");
        AnimatorState walk = FindState(machine, "walk");
        AnimatorState run = FindState(machine, "run");

        if (idle == null || walk == null || run == null)
        {
            EditorUtility.DisplayDialog("Locomotion States Missing",
                "The selected controller must contain states named idle, walk, and run (lowercase). Parameters were added; transitions were not created.", "OK");
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return;
        }

        AddTransition(idle, walk, false, new ConditionData(AnimatorConditionMode.If, 0f, "isWalking"));
        AddTransition(idle, run, false, new ConditionData(AnimatorConditionMode.If, 0f, "isRunning"));
        AddTransition(walk, idle, false,
            new ConditionData(AnimatorConditionMode.IfNot, 0f, "isWalking"),
            new ConditionData(AnimatorConditionMode.IfNot, 0f, "isRunning"));
        AddTransition(walk, run, false, new ConditionData(AnimatorConditionMode.If, 0f, "isRunning"));
        AddTransition(run, walk, false,
            new ConditionData(AnimatorConditionMode.If, 0f, "isWalking"),
            new ConditionData(AnimatorConditionMode.IfNot, 0f, "isRunning"));
        AddTransition(run, idle, false,
            new ConditionData(AnimatorConditionMode.IfNot, 0f, "isWalking"),
            new ConditionData(AnimatorConditionMode.IfNot, 0f, "isRunning"));

        AnimatorState attack1 = FindState(machine, "Attack1");
        AnimatorState attack2 = FindState(machine, "Attack2");
        AnimatorState attack3 = FindState(machine, "Attack3");
        if (attack1 != null)
        {
            AddAttackStart(idle, attack1);
            AddAttackStart(walk, attack1);
            AddAttackStart(run, attack1);
            RemoveTransitionsTo(attack1, idle);
            AddExitTransition(attack1);
            AddAttackFinishBehaviour(attack1);
        }
        if (attack2 != null)
        {
            RemoveTransitionsTo(attack2, idle);
            AddExitTransition(attack2);
            AddAttackFinishBehaviour(attack2);
        }
        if (attack3 != null)
        {
            RemoveTransitionsTo(attack3, idle);
            AddExitTransition(attack3);
            AddAttackFinishBehaviour(attack3);
        }
        if (attack1 != null && attack2 != null)
            AddAttackChain(attack1, attack2);
        if (attack2 != null && attack3 != null)
            AddAttackChain(attack2, attack3);

        AnimatorState crouch = FindState(machine, "crouch");
        if (crouch == null) crouch = FindState(machine, "Crouch");
        if (crouch != null)
        {
            AddAnyStateTransition(machine, crouch, false,
                new ConditionData(AnimatorConditionMode.If, 0f, "isCrouch"));
            AddTransition(crouch, idle, false,
                new ConditionData(AnimatorConditionMode.IfNot, 0f, "isCrouch"));
        }

        AnimatorState jump = FindState(machine, "jump");
        if (jump == null) jump = FindState(machine, "Jump");
        AnimatorState landing = FindState(machine, "landing");
        if (landing == null) landing = FindState(machine, "Landing");
        if (jump != null)
            AddAnyStateTransition(machine, jump, true,
                new ConditionData(AnimatorConditionMode.If, 0f, "Jump"));
        if (landing != null)
            AddAnyStateTransition(machine, landing, false,
                new ConditionData(AnimatorConditionMode.Less, -0.1f, "VelocityY"),
                new ConditionData(AnimatorConditionMode.IfNot, 0f, "isGround"));
        if (jump != null && landing != null)
        {
            AddTransition(jump, landing, false,
                new ConditionData(AnimatorConditionMode.Less, -0.1f, "VelocityY"),
                new ConditionData(AnimatorConditionMode.IfNot, 0f, "isGround"));
            RemoveExitTransitions(landing);
            AddTransition(landing, idle, false,
                new ConditionData(AnimatorConditionMode.If, 0f, "isGround"),
                new ConditionData(AnimatorConditionMode.IfNot, 0f, "isWalking"),
                new ConditionData(AnimatorConditionMode.IfNot, 0f, "isRunning"));
            AddTransition(landing, walk, false,
                new ConditionData(AnimatorConditionMode.If, 0f, "isGround"),
                new ConditionData(AnimatorConditionMode.If, 0f, "isWalking"));
            AddTransition(landing, run, false,
                new ConditionData(AnimatorConditionMode.If, 0f, "isGround"),
                new ConditionData(AnimatorConditionMode.If, 0f, "isRunning"));
        }

        AnimatorState hurt = FindState(machine, "Hurt");
        if (hurt == null) hurt = FindState(machine, "hurt");
        if (hurt != null)
        {
            AddAnyStateTransition(machine, hurt, false,
                new ConditionData(AnimatorConditionMode.If, 0f, "Hurt"));
            AddTimedTransition(hurt, idle);
        }

        AnimatorState death = FindState(machine, "Death");
        if (death == null) death = FindState(machine, "death");
        if (death != null)
            AddAnyStateTransition(machine, death, false,
                new ConditionData(AnimatorConditionMode.If, 0f, "isDead"));

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Animator Set Up",
            "Animation parameters and matching Walk/Run, Jump/Landing, and attack transitions have been added. AttackFinish behaviours were added to the attack states.", "OK");
    }

    private static void AddParameter(AnimatorController controller, string name, AnimatorControllerParameterType type)
    {
        foreach (AnimatorControllerParameter parameter in controller.parameters)
            if (parameter.name == name) return;
        controller.AddParameter(name, type);
    }

    private static AnimatorState FindState(AnimatorStateMachine machine, string name)
    {
        foreach (ChildAnimatorState child in machine.states)
            if (child.state.name == name) return child.state;
        return null;
    }

    private static void AddAttackStart(AnimatorState from, AnimatorState attack1)
    {
        AddTransition(from, attack1, false,
            new ConditionData(AnimatorConditionMode.If, 0f, "isAttack"),
            new ConditionData(AnimatorConditionMode.If, 0f, "Attack"));
    }

    private static void AddAttackChain(AnimatorState from, AnimatorState to)
    {
        RemoveTransitionsTo(from, to);
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = true;
        transition.exitTime = 0.9f;
        transition.hasFixedDuration = false;
        transition.duration = 0f;
        transition.canTransitionToSelf = false;
        transition.AddCondition(AnimatorConditionMode.If, 0f, "isAttack");
        transition.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
    }

    private static void AddAnyStateTransition(AnimatorStateMachine machine, AnimatorState to, bool allowSelfTransition, params ConditionData[] conditions)
    {
        foreach (AnimatorStateTransition existing in machine.anyStateTransitions)
            if (existing.destinationState == to) machine.RemoveAnyStateTransition(existing);

        AnimatorStateTransition transition = machine.AddAnyStateTransition(to);
        transition.hasExitTime = false;
        transition.hasFixedDuration = true;
        transition.duration = 0.08f;
        transition.canTransitionToSelf = allowSelfTransition;
        foreach (ConditionData condition in conditions)
            transition.AddCondition(condition.mode, condition.threshold, condition.parameter);
    }

    private static void AddTimedTransition(AnimatorState from, AnimatorState to)
    {
        RemoveTransitionsTo(from, to);
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = true;
        transition.exitTime = 0.9f;
        transition.hasFixedDuration = true;
        transition.duration = 0.08f;
        transition.canTransitionToSelf = false;
    }

    private static void AddExitTransition(AnimatorState from)
    {
        RemoveExitTransitions(from);
        AnimatorStateTransition transition = from.AddExitTransition();
        transition.hasExitTime = true;
        transition.exitTime = 1f;
        transition.hasFixedDuration = false;
        transition.duration = 0f;
        transition.canTransitionToSelf = false;
    }

    private static void AddTransition(AnimatorState from, AnimatorState to, bool hasExitTime, params ConditionData[] conditions)
    {
        RemoveTransitionsTo(from, to);
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = hasExitTime;
        transition.hasFixedDuration = true;
        transition.duration = 0.08f;
        transition.canTransitionToSelf = false;
        foreach (ConditionData condition in conditions)
            transition.AddCondition(condition.mode, condition.threshold, condition.parameter);
    }

    private static void RemoveTransitionsTo(AnimatorState from, AnimatorState to)
    {
        foreach (AnimatorStateTransition existing in from.transitions)
            if (existing.destinationState == to) from.RemoveTransition(existing);
    }

    private static void RemoveExitTransitions(AnimatorState from)
    {
        foreach (AnimatorStateTransition existing in from.transitions)
            if (existing.isExit) from.RemoveTransition(existing);
    }

    private static void AddAttackFinishBehaviour(AnimatorState state)
    {
        foreach (StateMachineBehaviour behaviour in state.behaviours)
            if (behaviour is AttackFinish) return;
        state.AddStateMachineBehaviour<AttackFinish>();
    }

    private struct ConditionData
    {
        public AnimatorConditionMode mode;
        public float threshold;
        public string parameter;

        public ConditionData(AnimatorConditionMode mode, float threshold, string parameter)
        {
            this.mode = mode;
            this.threshold = threshold;
            this.parameter = parameter;
        }
    }
}
#endif
