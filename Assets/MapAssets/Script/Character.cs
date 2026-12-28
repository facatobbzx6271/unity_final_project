using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Health, damage, and temporary invulnerability for actors that can be attacked.
/// </summary>
public class Character : MonoBehaviour
{
    [Header("基本屬性")]
    [Min(1f)] public float maxHealth = 3f;
    public float currentHealth;

    [Header("無敵時間")]
    [Min(0f)] public float invulnerableDuration = 0.5f;
    public float invulnerableCount;
    public bool invulnerable;

    public UnityEvent<Transform> onHurt = new UnityEvent<Transform>();
    public UnityEvent onDeath = new UnityEvent();
    public UnityEvent<Character> onHealthChange = new UnityEvent<Character>();

    private bool hasDied;

    private void Awake()
    {
        if (onHurt == null)
            onHurt = new UnityEvent<Transform>();
        if (onDeath == null)
            onDeath = new UnityEvent();
        if (onHealthChange == null)
            onHealthChange = new UnityEvent<Character>();

        // Keep the UnityEvents usable in the Inspector while guaranteeing that
        // player damage also applies knockback and death disables player input.
        playerController controller = GetComponent<playerController>();
        if (controller == null)
            controller = GetComponentInParent<playerController>();
        if (controller == null)
            return;

        if (!HasPersistentListener(onHurt, controller, nameof(playerController.GetHurt)))
            onHurt.AddListener(controller.GetHurt);

        playerAnimation animationController = controller.GetComponentInChildren<playerAnimation>();
        if (animationController != null &&
            !HasPersistentListener(onHurt, animationController, nameof(playerAnimation.PlayHurt)))
        {
            onHurt.AddListener(_ => animationController.PlayHurt());
        }

        if (!HasPersistentListener(onDeath, controller, nameof(playerController.PlayerDeath)))
            onDeath.AddListener(controller.PlayerDeath);
    }

    private static bool HasPersistentListener(UnityEventBase unityEvent, Object target, string methodName)
    {
        if (unityEvent == null || target == null)
            return false;

        for (int i = 0; i < unityEvent.GetPersistentEventCount(); i++)
        {
            if (unityEvent.GetPersistentTarget(i) == target &&
                unityEvent.GetPersistentMethodName(i) == methodName)
            {
                return true;
            }
        }

        return false;
    }

    private void Start()
    {
        currentHealth = maxHealth;
        onHealthChange?.Invoke(this);
    }

    private void Update()
    {
        if (!invulnerable) return;

        invulnerableCount -= Time.deltaTime;
        if (invulnerableCount <= 0f)
        {
            invulnerable = false;
            invulnerableCount = 0f;
        }
    }

    public void Hurt(Attack attacker)
    {
        if (hasDied || attacker == null) return;

        // Player combo hitboxes should each register a hit during one combo.
        // Invulnerability still protects against enemy/contact damage.
        bool isPlayerAttack = attacker.GetComponentInParent<playerController>() != null;
        if (invulnerable && !isPlayerAttack) return;

        if (currentHealth - attacker.damage > 0f)
        {
            currentHealth -= attacker.damage;
            onHealthChange?.Invoke(this);
            TriggerInvulnerable();
            onHurt?.Invoke(attacker.transform);
        }
        else
        {
            currentHealth = 0f;
            hasDied = true;
            onHealthChange?.Invoke(this);
            onDeath?.Invoke();
        }
    }

    public void TriggerInvulnerable()
    {
        if (invulnerable) return;

        invulnerable = true;
        invulnerableCount = invulnerableDuration;
    }
}
