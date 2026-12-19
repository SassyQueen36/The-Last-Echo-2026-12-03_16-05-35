using UnityEngine;

public class VillagerPatrol : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float waitTime = 1.5f; // Pausa prima di girarsi

    [Header("Componenti (opzionale)")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector2 startPosition;
    private int direction = 1; // 1 = destra, -1 = sinistra
    private float waitTimer = 0f;
    private bool isWaiting = false;

    void Start()
    {
        startPosition = transform.position;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            SetWalkingAnimation(false);

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                direction *= -1;
                FlipSprite();
            }
            return;
        }

        // Movimento orizzontale
        transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);
        SetWalkingAnimation(true);

        // Controllo limiti di pattuglia
        if (direction == 1 && transform.position.x >= startPosition.x + patrolDistance)
        {
            StartWaiting();
        }
        else if (direction == -1 && transform.position.x <= startPosition.x - patrolDistance)
        {
            StartWaiting();
        }
    }

    private void StartWaiting()
    {
        isWaiting = true;
        waitTimer = waitTime;
    }

    private void FlipSprite()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = (direction == -1);
        }
        else
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            transform.localScale = scale;
        }
    }

    private void SetWalkingAnimation(bool walking)
    {
        if (animator != null)
        {
            // Assicurati di avere un parametro Bool chiamato "isWalking" nell'Animator
            animator.SetBool("isWalking", walking);
        }
    }
}