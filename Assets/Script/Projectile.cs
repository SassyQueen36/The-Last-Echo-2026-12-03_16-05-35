using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 7f;
    public float maxDistance = 8f; // distanza massima prima di iniziare il fade

    [Header("Danno")]
    public int damage = 10;
    public Vector2 knockback = new Vector2(3f, 0f);

    [Header("Fade")]
    public float fadeDuration = 0.25f; // quanto ci mette a sparire

    [Header("Bersagli e Ostacoli")]
    public LayerMask targetLayer;   // imposta su Player
    public LayerMask obstacleLayer; // imposta su Ground / Wall

    private Vector2 moveDirection;
    private Vector2 startPosition;
    private bool isFading = false;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    // Da chiamare subito dopo Instantiate per dare la direzione di volo
    public void Initialize(Vector2 direction)
    {
        moveDirection = direction.normalized;
        startPosition = transform.position;

        // Gira lo sprite se il proiettile va verso sinistra
        if (moveDirection.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    void Update()
    {
        if (isFading) return;

        // Muove il proiettile in linea retta
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);

        // Se ha percorso tutta la distanza massima, sfuma e sparisce
        if (Vector2.Distance(startPosition, transform.position) >= maxDistance)
        {
            StartFadeAndDestroy();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isFading) return;

        int hitLayer = 1 << collision.gameObject.layer;

        // Se colpisce il player, applica il danno e poi fa il fade
        if ((hitLayer & targetLayer.value) != 0)
        {
            Damageable damageable = collision.GetComponent<Damageable>();
            if (damageable != null)
            {
                Vector2 finalKnockback = new Vector2(knockback.x * Mathf.Sign(moveDirection.x), knockback.y);
                damageable.Hit(damage, finalKnockback);
                StartFadeAndDestroy();
            }
        }
        // Se colpisce un muro/terreno, non distrugge il muro ma sfuma e si distrugge
        else if ((hitLayer & obstacleLayer.value) != 0)
        {
            StartFadeAndDestroy();
        }
    }

    private void StartFadeAndDestroy()
    {
        if (isFading) return;
        isFading = true;

        // Disattiva subito il collider cosi non fa danno durante il fade
        if (col != null)
            col.enabled = false;

        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        if (spriteRenderer != null)
        {
            Color startColor = spriteRenderer.color;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(startColor.a, 0f, elapsed / fadeDuration);
                spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }

        // Distrugge solo il proiettile stesso, mai gli oggetti colpiti
        Destroy(gameObject);
    }
}