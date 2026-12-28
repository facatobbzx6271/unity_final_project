using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Damage hitbox. Put this on a trigger collider that overlaps a Character.
/// </summary>
public class Attack : MonoBehaviour
{
    [Min(0f)] public float damage = 1f;
    [Min(0f)] public float attackRange = 1.5f;
    [Range(0f, 180f)] public float attackAngle = 100f;
    [Min(0f)] public float attackTimer = 0.2f;

    private float nextAttackTime;
    private readonly HashSet<Character> hitCharacters = new HashSet<Character>();

    private void Awake()
    {
        // A hitbox is positioned by its parent/animation, not by physics forces.
        Rigidbody2D hitboxBody = GetComponent<Rigidbody2D>();
        if (hitboxBody != null)
        {
            hitboxBody.gravityScale = 0f;
            hitboxBody.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void OnEnable()
    {
        hitCharacters.Clear();
    }

    /// <summary>Applies one directional melee hit when the player presses Attack.</summary>
    public void PerformAttack(Vector2 direction)
    {
        if (attackRange <= 0f || Time.time < nextAttackTime || direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();
        nextAttackTime = Time.time + attackTimer;

        Character attacker = GetComponentInParent<Character>();
        Vector2 origin = transform.position;
        float radius = attackRange * 0.5f;
        Vector2 center = origin + direction * radius;
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(center, radius);
        HashSet<Character> hitCharacters = new HashSet<Character>();

        foreach (Collider2D overlap in overlaps)
        {
            if (overlap == null)
                continue;

            Character target = overlap.GetComponentInParent<Character>();
            if (target == null || target == attacker || !hitCharacters.Add(target))
                continue;

            Vector2 toTarget = (Vector2)target.transform.position - origin;
            if (toTarget.sqrMagnitude > 0.001f &&
                Vector2.Angle(direction, toTarget) > attackAngle * 0.5f)
            {
                continue;
            }

            target.Hurt(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Character target = other.GetComponentInParent<Character>();
        // Use the actual character root; hitbox objects may have accidental
        // duplicate controller components attached in the scene.
        Transform characterRoot = transform.root;
        Character owner = characterRoot.GetComponent<Character>();
        if (target == null || target == owner)
            return;

        playerController player = characterRoot.GetComponent<playerController>();
        if (player != null && !player.isAttack)
            return;

        // One player hitbox should damage each target only once while active,
        // even if the target has more than one collider.
        if (player != null && !hitCharacters.Add(target))
            return;

        target.Hurt(this);
    }
}
