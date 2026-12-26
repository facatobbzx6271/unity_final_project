using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    protected Animator anim;
    private PhysicsCheck physicsCheck;

    [Header("基本參數")]
    public float normalSpeed;
    public float chaseSpeed;
    public float currentSpeed;
    public Vector2 faceDir;

    [Header("計時器")]
    public float waitTime;
    public float waitTimeCounter;
    public bool wait;

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        anim = gameObject.GetComponent<Animator>();
        currentSpeed = normalSpeed;
        physicsCheck = gameObject.GetComponent<PhysicsCheck>();
        waitTimeCounter = waitTime;
    }

    private void Timer()
    {
        if (!wait)
            return;

        waitTimeCounter -= Time.deltaTime;
        if (waitTimeCounter <= 0f)
        {
            wait = false;
            waitTimeCounter = waitTime;
            transform.localScale = new Vector3(faceDir.x, transform.localScale.y, transform.localScale.z);
        }
    }

    private void Update()
    {
        float scaleDirection = Mathf.Sign(transform.localScale.x);
        if (Mathf.Approximately(scaleDirection, 0f))
            scaleDirection = 1f;

        faceDir = new Vector2(-scaleDirection, 0f);
        bool hitWallAhead = physicsCheck != null &&
            ((physicsCheck.touchLeftWall && faceDir.x < 0f) ||
             (physicsCheck.touchRightWall && faceDir.x > 0f));
        if (!wait && hitWallAhead)
        {
            wait = true;
            waitTimeCounter = waitTime;
        }
        Timer();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public virtual void Move()
    {
        float horizontalSpeed = wait ? 0f : currentSpeed * faceDir.x;
        rb.linearVelocity = new Vector2(horizontalSpeed, rb.linearVelocity.y);
    }
}
