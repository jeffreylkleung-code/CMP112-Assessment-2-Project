using UnityEngine;
using UnityEngine.Rendering;

public class CaveController : MonoBehaviour, IDamageable
{
    // health
    public float MaxHealth;
    public float Health;
    [SerializeField] private bool isOpen = false;

    // iframes
    public float iFrames;
    [SerializeField] private float iFrames_Count;

    // health bar
    [SerializeField] Transform healthBar;
    [SerializeField] Transform maxHealthBar;
    [SerializeField] Transform entrance;
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (iFrames_Count <= iFrames)
        {
            iFrames_Count += (1 * Time.deltaTime);
        }
    }

    void Kill()
    {
        healthBar.gameObject.SetActive(false);
        maxHealthBar.gameObject.SetActive(false);
        isOpen = true;
        animator.SetBool("isOpen", true);
        entrance.gameObject.SetActive(true);    
    }

    public void Damage(float damageTaken)
    {
        if (!isOpen && iFrames_Count >= iFrames)
        {
            Health -= damageTaken;

            healthBar.localScale = new Vector3((Health/MaxHealth) * maxHealthBar.localScale.x, maxHealthBar.localScale.y);

            if (Health <= 0)
            {
                Kill();
            }

            iFrames_Count = 0;
        }
    }

    

}
