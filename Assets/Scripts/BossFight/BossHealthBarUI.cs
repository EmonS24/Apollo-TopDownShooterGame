using UnityEngine;
using UnityEngine.UI;

public class BossHealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthBarForegroundImage;

    public void UpdateHealthBar(BossHealth bossHealth)
    {
        healthBarForegroundImage.fillAmount = bossHealth.RemainingHealthPercentage;
    }
}