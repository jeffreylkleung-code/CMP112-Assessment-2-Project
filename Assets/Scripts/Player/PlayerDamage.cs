using UnityEngine;

public class PlayerDamage : MonoBehaviour, IDamageable
{

    PlayerController controller;
    private void Start()
    {
        controller = GetComponentInParent<PlayerController>();
    }
    public void Damage(float damageTaken)
    {
        controller.Damage(damageTaken);
        Debug.Log(damageTaken);
    }
}
