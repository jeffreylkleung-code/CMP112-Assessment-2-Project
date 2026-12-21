using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Transform followObject;
    PlayerController player;
    Weapon weapon;

    //Weapon stats
    public bool dealDamage;
    public float Damage;
    private bool isAttacking; // MAKE PRIVATE
    private Vector2 swordDirection; // MAKE PRIVATE

    public float useCooldown; // cooldown between each weapon use
    [SerializeField] private float useCooldown_Count;  // MAKE PRIVATE
    public float useDuration; // How long the weapon will be used for between each use
    private float useDuration_Count; // MAKE PRIVATE
    public float attackRange; // how far the sword attacks
    public float launchStrength; // how strong it will launch the player

    // attack variables
    private float attackMovement;  // MAKE PRIVATE

    // audio
    SfxPlayer sfxPlayer;

    // GUI
    public RectTransform WeaponUI; // attach weapon GUI for cooldowns
    WeaponGUI weaponGUI;

    private void Start()
    {
        player = followObject.GetComponent<PlayerController>();
        sfxPlayer = player.gameObject.GetComponentInChildren<SfxPlayer>();
        weaponGUI = WeaponUI.GetComponent<WeaponGUI>();
        weapon = GetComponentInChildren<Weapon>(true); // make sure only 1 sword body as child; true also checks inactive objects
    }

    // Update is called once per frame
    void Update()
    {

        // cooldown 
        if (!isAttacking && useCooldown_Count <= useCooldown)
        {
            useCooldown_Count += (1 * Time.deltaTime);
            weaponGUI.updateGUI();

        }
        else if (isAttacking)
        {
            attack();
            weaponGUI.updateGUI();
        }



    }

    // Attack idea:
    // make weapon active > point towards mouse cursor > weapon go towards mouse cursor while relative to controller position
    public void useWeapon()
    {
        if (!isAttacking && useCooldown_Count > useCooldown) // ensure it cannot spam attacks
        {
            isAttacking = true;

            //make the sword active to work
            weapon.transform.rotation = Quaternion.Euler(0, 0, player.getMousePosAngle() - 50); // the sword asset is tilted at about this degree
            swordDirection = new Vector2(
                Mathf.Cos(player.getMousePosAngle() * Mathf.Deg2Rad), 
                Mathf.Sin(player.getMousePosAngle() * Mathf.Deg2Rad)); // turn angle to radian, and use formula to turn into direction
            weapon.gameObject.SetActive(true);

            sfxPlayer.useWeapon(); //play sword audio
        }
    }

    // overload function: for wasd
    public void useWeapon(Vector2 attackDirection)
    {
        if (!isAttacking && useCooldown_Count > useCooldown) // ensure it cannot spam attacks
        {
            isAttacking = true;

            float swordAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg; // turn direction into radian, then turn into degree so it can rotate

            //make the sword active to work
            weapon.transform.rotation = Quaternion.Euler(0, 0, swordAngle - 50); // the sword asset is tilted at about this degree
            swordDirection = attackDirection;
            weapon.gameObject.SetActive(true);

            sfxPlayer.useWeapon(); //play sword audio

        }
    }


    // attacking animation 
    // make sword go forward and backward
    // make sure that it is relative to player position
    private void attack()
    {

        if (useDuration_Count <= useDuration)
        {
            attackMovement = attackRange * Mathf.PingPong((useDuration_Count / useDuration) *2, 1); // pingpong will decrease the count when passing halfway; so sword will retract half way animation

            weapon.transform.position = new Vector3(
                transform.position.x + (swordDirection.x * attackMovement), 
                transform.position.y + (swordDirection.y * attackMovement), 
                weapon.transform.position.z);

            useDuration_Count += (1 * Time.deltaTime);
        }
        else
        {// reset cooldowns and disable the weapon
            useCooldown_Count = 0;
            useDuration_Count = 0;
            isAttacking = false;

            weapon.gameObject.SetActive(false);

        }
    }

    // called by weapon; takes direction and strength and calls player launch
    public void launch()
    {
        player.launchPlayer(swordDirection, launchStrength);
    }

    public float getCurrentUseCooldown()
    {
        return useCooldown_Count;
    }

    public float getMaxUseCooldown()
    {
        return useCooldown;
    }

    public bool getIsAttacking()
    {
        return isAttacking;
    }

}
