using System.Collections;
using UnityEngine;
using UnityEngine.Events;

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

    [Header("受傷與死亡")]
    public bool isHurt;
    public bool isDeath;
    [Min(0f)] public float hurtForce = 5f;

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        anim = gameObject.GetComponent<Animator>();
        currentSpeed = normalSpeed;
        physicsCheck = gameObject.GetComponent<PhysicsCheck>();
        waitTimeCounter = waitTime;

        Character character = GetComponent<Character>();
        if (character != null)
        {
            if (!HasPersistentListener(character.onHurt, this, nameof(OnHurt)))
                character.onHurt.AddListener(OnHurt);
            if (!HasPersistentListener(character.onDeath, this, nameof(OnDeath)))
                character.onDeath.AddListener(OnDeath);
        }
    }

    private static bool HasPersistentListener(UnityEventBase unityEvent, Object target, string methodName)
    {
        if (unityEvent == null || target == null)
            return false;

        for (int i = 0; i < unityEvent.GetPersistentEventCount(); i++)
        {
            if (unityEvent.GetPersistentTarget(i) == target &&
                unityEvent.GetPersistentMethodName(i) == methodName)
                return true;
        }

        return false;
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
        if (isDeath)
            return;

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
        if (isDeath)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (isHurt)
            return;

        float horizontalSpeed = wait ? 0f : currentSpeed * faceDir.x;
        rb.linearVelocity = new Vector2(horizontalSpeed, rb.linearVelocity.y);
    }

    public void OnHurt(Transform attacker)
    {
        if (attacker == null || isDeath)
            return;

        if (attacker.position.x > transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (attacker.position.x < transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        isHurt = true;
        if (anim != null && HasAnimatorParameter("hurt", AnimatorControllerParameterType.Trigger))
            anim.SetTrigger("hurt");

        Vector2 direction = new Vector2(transform.position.x - attacker.position.x, 0f).normalized;
        StartCoroutine(HurtBack(direction));
    }

    private IEnumerator HurtBack(Vector2 direction)
    {
        if (rb != null)
            rb.AddForce(direction * hurtForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.5f);
        if (!isDeath)
            isHurt = false;
    }

    public void OnDeath()
    {
        isDeath = true;
        isHurt = false;
        StopAllCoroutines();
        gameObject.layer = 2; // Ignore Raycast

        if (rb != null)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (anim != null && HasAnimatorParameter("death", AnimatorControllerParameterType.Bool))
            anim.SetBool("death", true);
    }

    public void DestroyAfterAnimation()
    {
        Destroy(gameObject);
    }

    private bool HasAnimatorParameter(string parameterName, AnimatorControllerParameterType type)
    {
        if (anim == null)
            return false;

        int parameterHash = Animator.StringToHash(parameterName);
        foreach (AnimatorControllerParameter parameter in anim.parameters)
        {
            if (parameter.nameHash == parameterHash && parameter.type == type)
                return true;
        }

        return false;
    }
}
