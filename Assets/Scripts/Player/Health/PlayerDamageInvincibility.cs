using UnityEngine;

public class PlayerDamageInvincibility : MonoBehaviour
{
    [SerializeField] private float invincibilityDuration = 1f; 
    private InvincibilityController invincibilityController;

    public void Awake()
    {
        invincibilityController = GetComponent<InvincibilityController>();
    }

    public void StartInvincibility()
    {
        invincibilityController.StartInvincibility(invincibilityDuration);
    }
}
