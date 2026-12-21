using UnityEngine;

public class EnemyDamage : MonoBehaviour, IDamageable
{

    private EnemyController parent;


    //Dealing damage
    public bool DealDamageOnContact;
    public float contactDamage;
    IDamageable DamageableTarget;

    void Start()
    {
        parent = GetComponentInParent<EnemyController>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (DealDamageOnContact)
        {

            if (collision.gameObject.CompareTag(parent.targetTag))
            {

                if (collision.gameObject.TryGetComponent(out IDamageable i))
                {
                    DamageableTarget = collision.gameObject.GetComponent<IDamageable>();

                    DamageableTarget.Damage(contactDamage);
                }
            }
        }
    }


    public void Damage(float damageTaken)
    {
        parent.Damage(damageTaken);
    }
}
