using UnityEngine;

public class Weapon : MonoBehaviour
{

    /// Weapon Values
    float Damage;
    bool dealDamage;
    float launchStrength;

    // Dealing damage
    IDamageable damageableTarget;

    // launching the player;
    bool launchPlayer; // make sure that it doesnt launch the player multiple times


    private PlayerController playerController;
    private WeaponController weaponController;

    private void OnEnable()
    {
        launchPlayer = false; 
        playerController = GetComponentInParent<PlayerController>();
        weaponController = GetComponentInParent<WeaponController>();
        dealDamage = weaponController.dealDamage;
        Damage = weaponController.Damage;
        launchStrength = weaponController.launchStrength;
        
    }


    // it can only launch the player once per use with launchPlayer bool
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        // deal damage if hit enemy; and launch player
        if (dealDamage && collision.gameObject.CompareTag(playerController.damageableTag))
        {
            if (collision.gameObject.TryGetComponent(out IDamageable i))
            {
                damageableTarget = collision.gameObject.GetComponent<IDamageable>();

                damageableTarget.Damage(Damage);

                if (!launchPlayer)
                {
                    launchPlayer = true;
                    //playerController.launchPlayer(transform.rotation.z, launchStrength);
                    weaponController.launch();
                }
            }
        }
        // if hit the map; launch player
        if (collision.gameObject.CompareTag("Map"))
        {
            if (!launchPlayer)
            {
                launchPlayer = true;
                weaponController.launch();

            }
        }
    }
}
