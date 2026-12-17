using UnityEngine;

public class AttackNear : MonoBehaviour
{
    Collider2D attackCollider;
    [SerializeField]
    public int attackDamage = 10;

    public Vector2 knockBack = Vector2.zero;

    private void Awake()
    {
        attackCollider = GetComponent<Collider2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {   // ha bisogno un damageable component 
        Damageable damageable = collision.GetComponent<Damageable>();

        if (damageable != null)
        {
            // calcola la direzione del knockback in base alla posizione relativa
            float dir = collision.transform.position.x > transform.position.x ? 1 : -1;
            Vector2 deliveredKnockBack = new Vector2(knockBack.x * dir, knockBack.y);

            // se non è nullo colpiamo il nemico

            //colpisci il nemico 
            bool getHit = damageable.Hit(attackDamage, deliveredKnockBack);

            if (getHit)
            {
                Debug.Log(collision.name + " hi for " + attackDamage);
            }
        }
    }
}