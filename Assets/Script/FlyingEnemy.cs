using UnityEngine;

// Controlla un nemico volante con hover verso il player, pattugliamento, attacco a distanza via Animation Event
// e sequenza di morte con caduta controllata fino al terreno prima di avviare l'animazione.
[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class FlyingEnemy : MonoBehaviour
{
    [Header("Detection Zones")]
    [SerializeField] private FlyingDetectionZone groundOrCircleZone; // Area circolare/base di rilevamento player
    [SerializeField] private FlyingDetectionZone jumpDetectionZone;    // Area secondaria per intercettare il player
    [SerializeField] private Transform playerTransform;                // Riferimento al player (auto-risolto via tag se vuoto)

    [Header("Hover / Movement")]
    [SerializeField] private bool followPlayer = true;                 // Se attivo, segue il player entro i limiti impostati
    [SerializeField] private float hoverSpeed = 2f;                    // Velocità massima di spostamento in volo
    [SerializeField] private float preferredDistanceX = 2.5f;          // Distanza orizzontale preferita rispetto al player
    [SerializeField] private float preferredHeightAbovePlayer = 3.5f;  // Quota desiderata sopra il player
    [SerializeField] private float knockbackDamping = 6f;              // Velocità con cui si smorza la spinta da colpo
    [SerializeField] private float knockbackMultiplier = 1f;           // Moltiplicatore della spinta ricevuta
    [SerializeField] private float maxKnockbackSpeed = 9f;             // Limite massimo di velocità del knockback
    [SerializeField] private float investigateDuration = 3f;           // Secondi in cui si sposta verso la zona del colpo ricevuto

    [Header("Patrol")]
    [SerializeField] private bool enablePatrol = true;                 // Se attivo, pattuglia attorno a homePosition quando non vede il player
    [SerializeField] private float patrolDistance = 2.0f;              // Raggio orizzontale di pattuglia (+/- rispetto a homePosition.x)
    [SerializeField] private float patrolSpeed = 1.2f;                 // Velocità durante il pattugliamento

    [Header("Attack")]
    [SerializeField] private Transform firePoint;                      // Punto di spawn del proiettile
    [SerializeField] private EnemyProjectile projectilePrefab;         // Prefab del proiettile sparato
    [SerializeField] private float attackCooldown = 3.5f;              // Secondi tra un attacco e il successivo
    [SerializeField] private float initialAttackDelay = 0.6f;          // Ritardo prima del primo sparo quando aggancia il player
    [SerializeField] private float hitAttackLockDuration = 0.45f;      // Frazione di tempo in cui non può attaccare dopo un colpo
    [SerializeField] private string attackTriggerName = "Attack";      // Nome del Trigger nell'Animator per l'attacco

    [Header("Death")]
    [SerializeField] private string deathTriggerName = "Death";        // Nome del Trigger nell'Animator per la morte
    [SerializeField] private Collider2D bodyCollider;                  // Collider principale del corpo (disattivato alla morte)
    [SerializeField] private bool fallToGroundOnDeath = true;          // Se true, scende a terra prima di dissolversi
    [SerializeField] private float deathFallSpeed = 6f;                // Velocità costante di caduta durante la morte
    [SerializeField] private float bodyHalfHeight = 0.5f;              // Metà altezza del corpo (aggiornata in Awake dai bounds)
    [SerializeField] private float groundCheckSkin = 0.1f;             // Margine extra per intercettare il pavimento in anticipo
    [SerializeField] private float deathFallTimeout = 1.5f;            // Timeout di sicurezza se non trova terreno (es. burroni)
    [SerializeField] private LayerMask groundLayer;                  // Layer del pavimento/Tilemap per il raycast di atterraggio

    private Rigidbody2D rb;
    private Animator animator;
    private Damageable damageable;
    private Damageable playerDamageable;
    private float cooldownTimer;
    private float hitAttackLockTimer;
    private bool hadTargetLastFrame;
    private Vector2 externalVelocity;
    private Vector2 homePosition;
    private bool isFacingRight = true;
    private bool isDeadHandled;         // Evita di ri-eseguire il setup di morte più volte
    private bool isDeathAnimTriggered;  // Evita di rilanciare il trigger Death a ogni tick
    private float deathTimer;
    private int lastHitFrame = -1;
    private int patrolDirection = 1;    // 1 = destra, -1 = sinistra
    private bool isInvestigatingHit;
    private Vector2 investigatePosition;
    private float investigateTimer;

    private bool HasValidAnimatorController =>
        animator != null && animator.runtimeAnimatorController != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        damageable = GetComponent<Damageable>();
        homePosition = rb.position;

        if (bodyCollider == null)
        {
            bodyCollider = GetComponent<Collider2D>();
        }

        // Salviamo l'altezza qui finché il collider è attivo: in HandleDeathOnce() verrà spento.
        if (bodyCollider != null)
        {
            bodyHalfHeight = bodyCollider.bounds.extents.y;
        }

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        if (playerTransform != null)
        {
            playerDamageable = playerTransform.GetComponent<Damageable>();
        }
    }

    private void OnEnable()
    {
        if (damageable != null)
        {
            damageable.damageableHit.AddListener(OnHit);
        }
    }

    private void OnDisable()
    {
        if (damageable != null)
        {
            damageable.damageableHit.RemoveListener(OnHit);
        }
    }

    private void Update()
    {
        // Se è morto, blocca la logica di combattimento; la caduta viene gestita in FixedUpdate.
        if (damageable != null && !damageable.IsAlive)
        {
            HandleDeathOnce();
            return;
        }

        if (DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            if (HasValidAnimatorController)
            {
                animator.ResetTrigger(attackTriggerName);
            }
            return;
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (hitAttackLockTimer > 0f)
        {
            hitAttackLockTimer -= Time.deltaTime;
        }

        if (investigateTimer > 0f)
        {
            investigateTimer -= Time.deltaTime;
            if (investigateTimer <= 0f)
            {
                isInvestigatingHit = false;
            }
        }

        bool hasTarget = HasPlayerInZones();
        if (hasTarget && !hadTargetLastFrame && cooldownTimer < initialAttackDelay)
        {
            cooldownTimer = initialAttackDelay;
        }
        hadTargetLastFrame = hasTarget;

        if (hasTarget && playerTransform != null)
        {
            isInvestigatingHit = false;
            investigateTimer = 0f;

            FaceTarget(playerTransform.position.x);

            bool isStaggered = hitAttackLockTimer > 0f || (damageable != null && damageable.isHit);
            if (isStaggered)
            {
                if (HasValidAnimatorController)
                {
                    animator.ResetTrigger(attackTriggerName);
                }
            }
            else if (cooldownTimer <= 0f)
            {
                cooldownTimer = attackCooldown;
                if (HasValidAnimatorController)
                {
                    animator.SetTrigger(attackTriggerName);
                }
            }
        }
        else if (HasValidAnimatorController)
        {
            animator.ResetTrigger(attackTriggerName);
        }
    }

    private void FixedUpdate()
    {
        // Gestione dedicata alla morte in FixedUpdate per evitare che la caduta superi il pavimento.
        if (isDeadHandled || (damageable != null && !damageable.IsAlive))
        {
            HandleDeathOnce();

            if (!isDeathAnimTriggered && fallToGroundOnDeath)
            {
                UpdateDeathFallFixed();
            }
            else if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }
        if (DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        externalVelocity = Vector2.Lerp(externalVelocity, Vector2.zero, knockbackDamping * Time.fixedDeltaTime);

        Vector2 desiredVelocity = Vector2.zero;
        bool isHit = damageable != null && damageable.isHit;

        if (!isHit && followPlayer)
        {
            if (HasPlayerInZones() && playerTransform != null)
            {
                float targetX = playerTransform.position.x + (isFacingRight ? -preferredDistanceX : preferredDistanceX);
                float rawTargetY = playerTransform.position.y + preferredHeightAbovePlayer;
                // Limita la quota massima per non far salire troppo il nemico quando il player salta.
                float targetY = Mathf.Min(rawTargetY, homePosition.y + 1.0f);
                Vector2 desiredPos = new Vector2(targetX, targetY);
                Vector2 toTarget = desiredPos - rb.position;
                if (toTarget.magnitude > 0.15f)
                {
                    desiredVelocity = Vector2.ClampMagnitude(toTarget * hoverSpeed, hoverSpeed);
                }
            }
            else if (isInvestigatingHit)
            {
                FaceTarget(investigatePosition.x);
                Vector2 toHitZone = investigatePosition - rb.position;
                if (toHitZone.magnitude > 0.2f)
                {
                    desiredVelocity = Vector2.ClampMagnitude(toHitZone * hoverSpeed, hoverSpeed);
                }
                else
                {
                    isInvestigatingHit = false;
                }
            }
            else if (enablePatrol && patrolDistance > 0.01f)
            {
                float leftBound = homePosition.x - patrolDistance;
                float rightBound = homePosition.x + patrolDistance;

                if (rb.position.x >= rightBound)
                {
                    patrolDirection = -1;
                }
                else if (rb.position.x <= leftBound)
                {
                    patrolDirection = 1;
                }

                float targetY = homePosition.y;
                float deltaY = targetY - rb.position.y;
                float vy = Mathf.Clamp(deltaY * hoverSpeed, -hoverSpeed, hoverSpeed);
                float vx = patrolDirection * patrolSpeed;

                desiredVelocity = new Vector2(vx, vy);
                FaceTarget(rb.position.x + patrolDirection);
            }
            else
            {
                Vector2 toHome = homePosition - rb.position;
                if (toHome.magnitude > 0.08f)
                {
                    desiredVelocity = Vector2.ClampMagnitude(toHome * hoverSpeed, hoverSpeed);
                }
            }
        }

        rb.linearVelocity = desiredVelocity + externalVelocity;
    }

    // Chiamato da Animation Event durante la clip di attacco.
    public void SpawnProjectile()
    {   
        if (DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            return;
        }

        if (isDeadHandled || hitAttackLockTimer > 0f || projectilePrefab == null || firePoint == null)
        {
            return;
        }

        if (playerDamageable != null && !playerDamageable.IsAlive)
        {
            return;
        }

        Vector2 aimDirection = Vector2.down;
        if (playerTransform != null)
        {
            aimDirection = (playerTransform.position - firePoint.position).normalized;
        }

        EnemyProjectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        projectile.Initialize(aimDirection);
    }

    // Applica un knockback smorzato quando il nemico subisce danno.
    public void OnHit(int damage, Vector2 knockback)
    {
        if (isDeadHandled)
        {
            return;
        }

        // Evita doppio knockback nello stesso frame se OnHit è collegato anche nell'Inspector.
        if (Time.frameCount == lastHitFrame)
        {
            return;
        }
        lastHitFrame = Time.frameCount;

        hitAttackLockTimer = Mathf.Max(hitAttackLockTimer, hitAttackLockDuration);
        if (cooldownTimer < hitAttackLockDuration)
        {
            cooldownTimer = hitAttackLockDuration;
        }
        if (HasValidAnimatorController)
        {
            animator.ResetTrigger(attackTriggerName);
        }

        // Salva la zona da cui è arrivato il colpo per raggiungerla una volta terminato il knockback.
        if (playerTransform != null)
        {
            investigatePosition = new Vector2(playerTransform.position.x, Mathf.Min(playerTransform.position.y + preferredHeightAbovePlayer, homePosition.y + 1.0f));
        }
        else
        {
            Vector2 hitDir = knockback.sqrMagnitude > 0.0001f ? -knockback.normalized : Vector2.right * (isFacingRight ? 1f : -1f);
            investigatePosition = rb.position + hitDir * preferredDistanceX;
        }
        isInvestigatingHit = true;
        investigateTimer = investigateDuration;

        Vector2 scaledKnockback = knockback * knockbackMultiplier;
        externalVelocity = Vector2.ClampMagnitude(scaledKnockback, maxKnockbackSpeed);

        if (rb != null)
        {
            rb.linearVelocity = externalVelocity;
        }
    }

    private void HandleDeathOnce()
    {
        if (isDeadHandled)
        {
            return;
        }

        isDeadHandled = true;
        externalVelocity = Vector2.zero;
        deathTimer = 0f;

        // Azzera subito spinte e gravità standard: se fallToGroundOnDeath è attivo, scenderà con velocità controllata.
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
        }

        // Disattiva hitbox e zone così il nemico non può più colpire o essere colpito durante la morte.
        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

        if (groundOrCircleZone != null)
        {
            groundOrCircleZone.gameObject.SetActive(false);
        }

        if (jumpDetectionZone != null)
        {
            jumpDetectionZone.gameObject.SetActive(false);
        }

        if (!fallToGroundOnDeath)
        {
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
            TriggerDeathAnimOnce();
        }
    }

    private void UpdateDeathFallFixed()
    {
        if (rb == null)
        {
            TriggerDeathAnimOnce();
            return;
        }

        deathTimer += Time.fixedDeltaTime;

        // Raycast anticipato con lo spazio del prossimo step per fermarsi prima di entrare nel Tilemap.
        float step = deathFallSpeed * Time.fixedDeltaTime;
        float rayDistance = bodyHalfHeight + step + groundCheckSkin;
        RaycastHit2D hit = Physics2D.Raycast(rb.position, Vector2.down, rayDistance, groundLayer);

        if (hit.collider != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = new Vector2(rb.position.x, hit.point.y + bodyHalfHeight);
            rb.bodyType = RigidbodyType2D.Kinematic;
            TriggerDeathAnimOnce();
            return;
        }

        if (deathTimer >= deathFallTimeout)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
            TriggerDeathAnimOnce();
            return;
        }

        rb.linearVelocity = new Vector2(0f, -deathFallSpeed);
    }

    private void TriggerDeathAnimOnce()
    {
        if (isDeathAnimTriggered)
        {
            return;
        }

        isDeathAnimTriggered = true;

        if (HasValidAnimatorController && !string.IsNullOrEmpty(deathTriggerName))
        {
            animator.ResetTrigger(attackTriggerName);
            animator.SetTrigger(deathTriggerName);
        }
    }

    // Chiamato da Animation Event sull'ultimo frame della clip di morte.
    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private bool HasPlayerInZones()
    {
        if (playerDamageable != null && !playerDamageable.IsAlive)
        {
            return false;
        }

        bool inCircle = groundOrCircleZone != null && groundOrCircleZone.detectedColliders.Count > 0;
        bool inJumpBox = jumpDetectionZone != null && jumpDetectionZone.detectedColliders.Count > 0;
        return inCircle || inJumpBox;
    }

    private void FaceTarget(float targetX)
    {
        bool shouldFaceRight = targetX >= transform.position.x;
        if (shouldFaceRight == isFacingRight)
        {
            return;
        }

        isFacingRight = shouldFaceRight;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1f : -1f);
        transform.localScale = scale;
    }
}