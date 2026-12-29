using UnityEngine;

public class BossAttackNear : MonoBehaviour
{
    [Header("Impostazioni Danno Boss")]
    public int attackDamage = 20;
    public Vector2 knockBack = new Vector2(3f, 3f);

    private bool hasHitThisActivation = false;

    private void OnEnable()
    {
        hasHitThisActivation = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryHit(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        TryHit(collision);
    }

    private void TryHit(Collider2D collision)
    {
        if (hasHitThisActivation) return;
        if (!collision.CompareTag("Player")) return;

        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable != null)
        {
            float dir = collision.transform.position.x > transform.position.x ? 1f : -1f;
            Vector2 deliveredKnockBack = new Vector2(knockBack.x * dir, knockBack.y);

            bool getHit = damageable.Hit(attackDamage, deliveredKnockBack);
            if (getHit)
            {
                hasHitThisActivation = true;
            }
        }
    }
}