using UnityEngine;

public class UIManager : MonoBehaviour
{
    public PlayerStateBar playerStateBar;

    [Header("事件監聽")]
    public CharacterEventSO healthEvent;

    private void OnEnable()
    {
        if (healthEvent != null)
            healthEvent.OnEventRaised += OnHealthEvent;
    }

    private void OnDisable()
    {
        if (healthEvent != null)
            healthEvent.OnEventRaised -= OnHealthEvent;
    }

    private void OnHealthEvent(Character character)
    {
        if (character == null || playerStateBar == null)
            return;

        float percentage = character.maxHealth > 0f
            ? character.currentHealth / character.maxHealth
            : 0f;
        playerStateBar.OnHealthChange(percentage);
    }
}
