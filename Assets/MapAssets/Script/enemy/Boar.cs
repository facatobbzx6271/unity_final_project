using UnityEngine;

public class Boar : Enemy
{
    public override void Move()
    {
        base.Move();
        if (anim != null)
        {
            anim.SetBool("walk", !wait && !isHurt && !isDeath);
            if (HasRunParameter())
                anim.SetBool("run", false);
        }
    }

    private bool HasRunParameter()
    {
        foreach (AnimatorControllerParameter parameter in anim.parameters)
        {
            if (parameter.name == "run" && parameter.type == AnimatorControllerParameterType.Bool)
                return true;
        }

        return false;
    }
}
