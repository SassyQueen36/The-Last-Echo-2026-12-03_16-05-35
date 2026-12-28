using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private int damage = 15;
    [SerializeField] private Vector2 knockback = new Vector2(3f, -1f);
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private LayerMask hitLayers;

    private Rigidbody2D rb;
    private Vector2 moveDirection = Vector2.down;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction)
    {
        moveDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.down;
        rb.linearVelocity = moveDirection * speed;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit)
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
            if (targetDamageable.isSlideInvincible)
            {
                return;
            }

            Vector2 appliedKnockback = new Vector2(moveDirection.x * Mathf.Abs(knockback.x), knockback.y);
            targetDamageable.Hit(damage, appliedKnockback);
        }

        hasHit = true;
        Destroy(gameObject);
    }
}