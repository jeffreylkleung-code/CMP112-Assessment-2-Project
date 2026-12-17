using UnityEngine;

public class Weapon : MonoBehaviour
{

    /// Weapon Values
    public float Damage;
    public float useCooldown;
    public float attackRange;

    // Weapon slot
    public enum WeaponSlot{ MAINHAND, OFFHAND, NONE }
    public WeaponSlot weaponSlot = WeaponSlot.NONE;

    // Dealing damage
    IDamageable damageableTarget;

    private PlayerController playerController;

    void Start()
    {
        playerController = GetComponentInParent<PlayerController>(); 
    }

    // deal damage on trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(playerController.damageableTag))
        {

            if (collision.gameObject.TryGetComponent(out IDamageable i))
            {
                damageableTarget = collision.gameObject.GetComponent<IDamageable>();

                damageableTarget.Damage(Damage);
            }
        }
    }


}
