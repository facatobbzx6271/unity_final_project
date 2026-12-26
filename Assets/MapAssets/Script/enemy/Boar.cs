public class Boar : Enemy
{
    public override void Move()
    {
        base.Move();
        if (anim != null)
            anim.SetBool("walk", !wait);
    }
}
