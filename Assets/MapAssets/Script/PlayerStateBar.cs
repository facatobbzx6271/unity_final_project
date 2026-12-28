using UnityEngine;
using UnityEngine.UI;

public class PlayerStateBar : MonoBehaviour
{
    public Image healthImage;
    public Image healthDelayImage;
    public Image powerImage;

    public void OnHealthChange(float percentage)
    {
        if (healthImage == null)
            return;

        healthImage.fillAmount = Mathf.Clamp01(percentage);
    }

    public void OnHealthChange(Character character)
    {
        if (character == null)
            return;

        float percentage = character.maxHealth > 0f
            ? character.currentHealth / character.maxHealth
            : 0f;
        OnHealthChange(percentage);
    }

    private void Update()
    {
        if (healthImage == null || healthDelayImage == null)
            return;

        if (healthDelayImage.fillAmount > healthImage.fillAmount)
        {
            healthDelayImage.fillAmount = Mathf.MoveTowards(
                healthDelayImage.fillAmount,
                healthImage.fillAmount,
                Time.deltaTime);
        }
    }
}
