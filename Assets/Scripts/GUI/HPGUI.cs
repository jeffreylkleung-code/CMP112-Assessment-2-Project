using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class HPGUI : MonoBehaviour
{
    RectTransform RT;
    public Transform player; // attach player object
    PlayerController playerController;
    public RectTransform healthBar; // attach health bar object
    public RectTransform healthText; // attach health bar text object
    TMP_Text HealthTextTMP;
    float maxHP;
    float currentHP;
    float width;
    float height;

    void Start()
    {
        RT = GetComponent<RectTransform>();
        playerController = player.GetComponent<PlayerController>();
        HealthTextTMP = healthText.GetComponent<TMP_Text>();
        maxHP = playerController.getMaxHealth();
        currentHP = playerController.getHealth();
        width = RT.rect.width;
        height = RT.rect.height;    
    }

    // update the hp bar gui
    public void updateHealthGUI()
    {
        currentHP = playerController.getHealth();
        maxHP = playerController.getMaxHealth();

        healthBar.sizeDelta = new Vector2((currentHP/maxHP)*width, height);
        HealthTextTMP.text = currentHP.ToString() +" / " + maxHP.ToString();
    }
}
