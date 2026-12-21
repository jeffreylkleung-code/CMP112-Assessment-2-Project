using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour, IDamageable
{

    /// Player VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer Variables
    /// Player Variables
    /// Player VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer Variables

    // Health & damage
    public float Health;
    public float MaxHealth;
    private bool isHit = false; // MAKE PRIVATE
    public float iFrames_Cooldown; // invincibility frames; ensure doesn't get hit multiple times per frame
    private float iFrames_count; // MAKE PRIVATE

    public string damageableTag; // What object with the specified tag the player can damage

    public RectTransform healthGUI; // update health guis
    HPGUI hpgui;

    // mouse and weapon calculations
    private Vector2 ScreenMousePos; // mouse position based on the screens area // MAKE PRIVATE
    private Vector2 WorldMousePos; // mouse position based on the world position // MAKE PRIVATE
    private float AngleMousePos; // angle between mouse pos and self // MAKE PRIVATE
    private Vector2 MovementDirection; // direction got from pressing WASD // MAKE PRIVATE
    Rigidbody2D rb;

    // Weapons
    WeaponController[] weapons;

    WeaponController mainHand;
    WeaponController offHand;



    /// Start and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and Update
    /// Start and Update
    /// Start and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and Update

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        hpgui = healthGUI.GetComponent<HPGUI>();

        // equipping the mainHand and offHand weapon
        weapons = GetComponentsInChildren<WeaponController>(); // get all weapons stored

        foreach (WeaponController weapon in weapons) { // doesn't use break; will use the last child object with correct tag; make sure doesn't have more than 1 main and offhand
            if (weapon.CompareTag("MainHand"))
            {
                mainHand = weapon;
                continue;
            }
            else if (weapon.CompareTag("OffHand"))
            {
                offHand = weapon; 
            }
        
        }


        hpgui.updateHealthGUI(); // update the hp gui
    }

    // Update is called once per frame
    void Update()
    {
        updateIFrames();
        updateMousePos();

    }



    /// Player FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer Functions
    /// Player Functions
    /// Player FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer Functions

    // Player Health 

    public void Kill()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    public void Damage(float damageTaken)
    {
        hpgui.updateHealthGUI();

        if (!isHit)
        {
            Health -= damageTaken;

            if (Health <= 0)
            {
                Kill();
            }
            isHit = true;
        }
    }

    // update iFrames cooldown
    void updateIFrames()
    {
        if (isHit && iFrames_count <= iFrames_Cooldown)
        {
            iFrames_count += (1 * Time.deltaTime);
        }
        else
        {
            isHit = false;
            iFrames_count = 0;
        }
    }

    // Update the mouse position and angle and related
    void updateMousePos()
    {
        WorldMousePos = Camera.main.ScreenToWorldPoint(ScreenMousePos); // get mouse position in world 
        AngleMousePos = Mathf.Atan2((WorldMousePos.y - transform.position.y ), (WorldMousePos.x - transform.position.x)) * Mathf.Rad2Deg; // get angle between self and mouse position
    }

    // launch the player depending on where the weapon hit
    // needs to make sure the rb freeze rotation is on or all the weapons and stuff also gets rotated 
    public void launchPlayer(Vector2 launchDirection, float launchStrength)
    {
        rb.AddForce(-launchDirection.normalized * launchStrength, ForceMode2D.Impulse);// negative because launch opposite to where it hit
    }





    /// Player Controls
    // Called by input actions

    //LMB
    public void OnAtk_MainHnd(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            mainHand.useWeapon();
        }
    }

    //RMB
    public void onAtk_OffHnd(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            offHand.useWeapon();
        }
    }

    // Mouse position
    public void onMousePos(InputAction.CallbackContext context)
    {
        ScreenMousePos = context.ReadValue<Vector2>();
    }

    // Keyboard WASD
    public void onAtk_OffHnd_WASD(InputAction.CallbackContext context)
    {
        MovementDirection = context.ReadValue<Vector2>();

        if (context.performed)
        {
            offHand.useWeapon(MovementDirection);
        }

    }








    // get functions

    public float getMousePosAngle()
    {
        return AngleMousePos;
    }

    public Vector3 getPosition()
    {
        return transform.position;
    }

    public Vector2 getMovementDirection()
    {
        return MovementDirection;
    }

    public float getHealth()
    {
        return Health;
    }
    
    public float getMaxHealth()
    {
        return MaxHealth;
    }

}
