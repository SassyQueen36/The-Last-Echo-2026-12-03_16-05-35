using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private int damage = 15;
    [SerializeField] private Vector2 knockback = new Vector2(3f, 1f);
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private LayerMask hitLayers;

    private Rigidbody2D rb;
    private Vector2 moveDirection = Vector2.right;
    private bool hasHit;
    private bool isInitialized;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Fallback di sicurezza: se per qualsiasi motivo non viene chiamato Initialize, sparisce comunque
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(Vector2 direction)
    {
        moveDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
        rb.linearVelocity = moveDirection * speed;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        isInitialized = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit || !isInitialized)
        {
            return;
        }

        if (((1 << collision.gameObject.layer) & hitLayers) == 0)
        {
            return;
        }

        Damageable targetDamageable = collision.GetComponentInParent<Damageable>();
        if (targetDamageable != null)
        {
            Vector2 appliedKnockback = new Vector2(moveDirection.x * Mathf.Abs(knockback.x), knockback.y);
            targetDamageable.Hit(damage, appliedKnockback);
        }

        // Sparisce sia se colpisce un nemico (con o senza danno applicato) sia se colpisce un muro/layer valido
        hasHit = true;
        Destroy(gameObject);
    }
}