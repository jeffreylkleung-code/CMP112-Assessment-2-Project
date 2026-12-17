using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour, IDamageable
{

    /// Player VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer Variables
    /// Player Variables
    /// Player VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer VariablesPlayer Variables

    // Health & damage
    public float Health;

    public string damageableTag;

    /// Start and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and Update
    /// Start and Update
    /// Start and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and UpdateStart and Update

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    /// Player FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer Functions
    /// Player Functions
    /// Player FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer FunctionsPlayer Functions

    // Player Health 

    public void Kill()
    {
        
    }

    public void Damage(float damageTaken)
    {
        Health -= damageTaken;

        if (Health <= 0)
        {
            Kill();
        }
    }


    /// Player Controls
    // Called by input actions

    public void OnAtk_MainHnd(InputAction.CallbackContext context)
    {
        Debug.Log(context);
    }


}
