using TMPro;
using UnityEngine;

public class WeaponGUI : MonoBehaviour
{
    public RectTransform CooldownBlur; // attach cooldown blur
    public RectTransform CooldownText; // attach text ui
    TMP_Text CooldownTextTMP;
    public Transform weapon; // attach the weapon
    WeaponController weaponController;

    // weapon stats
    float Current_useCooldown;
    float Max_UseCooldown;
    bool isAttacking;

    void Start()
    {
        CooldownTextTMP = CooldownText.GetComponent<TMP_Text>();
        weaponController = weapon.GetComponent<WeaponController>();
        Current_useCooldown = weaponController.getCurrentUseCooldown();
        Max_UseCooldown = weaponController.getMaxUseCooldown();
        isAttacking = weaponController.getIsAttacking();

    }

    public void updateGUI()
    {
        Current_useCooldown = weaponController.getCurrentUseCooldown();
        Max_UseCooldown = weaponController.getMaxUseCooldown();
        isAttacking = weaponController.getIsAttacking();

        // 3 states; ready to use / attacking / on cooldown

        // attacking
        if (isAttacking)
        {
            CooldownBlur.gameObject.SetActive(true);
            CooldownText.gameObject.SetActive(false);
        }
        // on cooldown
        else if (Current_useCooldown <= Max_UseCooldown)
        {
            CooldownBlur.gameObject.SetActive(true);
            CooldownText.gameObject.SetActive(true);

            // update cooldown text
            CooldownTextTMP.text = (Mathf.Round((Max_UseCooldown - Current_useCooldown) * 10) / 10).ToString();
        }
        // ready to use
        else
        {
            CooldownBlur.gameObject.SetActive(false);
            CooldownText.gameObject.SetActive(false);
        }
    }

    

}


