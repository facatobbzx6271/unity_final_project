using UnityEngine;

public class PhysicsCheck : MonoBehaviour
{
    private CapsuleCollider2D coll;

    [Header("檢測參數")]
    public Vector2 bottomOffset;
    public Vector2 leftOffset;
    public Vector2 rightOffset;
    public float checkRadius;
    public LayerMask groundLayer;

    [Header("狀態")]
    public bool isGround;
    public bool touchLeftWall;
    public bool touchRightWall;

    private void Awake()
    {
        coll = gameObject.GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        Check();
    }

    private void Check()
    {
        isGround = IsTouching((Vector2)transform.position + bottomOffset);
        touchLeftWall = IsTouching((Vector2)transform.position + leftOffset);
        touchRightWall = IsTouching((Vector2)transform.position + rightOffset);
    }

    private bool IsTouching(Vector2 position)
    {
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(position, checkRadius, groundLayer);
        foreach (Collider2D overlap in overlaps)
        {
            if (overlap == null || overlap == coll ||
                overlap.transform == transform || overlap.transform.IsChildOf(transform))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere((Vector2)transform.position + bottomOffset, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + leftOffset, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + rightOffset, checkRadius);
    }
}
