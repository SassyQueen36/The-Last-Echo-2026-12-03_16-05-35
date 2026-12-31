using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class BossController : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movimento e Fasi")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 6.0f;
    public float exhaustedSpeed = 1.2f;
    [Range(0f, 1f)]
    public float phase2HealthThreshold = 0.5f;

    [Header("Bilanciamento Corsa / Rallentamento")]
    public float runBurstDuration = 3.0f;
    public float exhaustionDuration = 2.5f;

    [Header("Attacchi (da vicino)")]
    public BossDetectionZone attackDetectionZone;
    public float attackCooldown = 0.8f;
    public float normalAttackRecovery = 0.3f;
    public float areaAttackRecovery = 0.6f;
    public float attackFailSafeDuration = 1.2f;
    [Range(0f, 1f)]
    public float areaAttackChance = 0.45f;

    [Header("Stordimento")]
    public int damageToStun = 40;
    public float stunDuration = 3.0f;
    public Color flashColor = new Color(1f, 0.8f, 0.2f, 1f);

    [Header("Morte")]
    public float destroyDelay = 2.0f;

    [Header("Stato Iniziale / Fine")]
    public bool isFightStarted = false;
    public BossHealthBarUI bossHealthBar;
    public GameObject exitTeleportZone;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Damageable damageable;
    private Color originalColor;

    private bool isFacingRight = true;
    private bool isPhase2 = false;
    private bool isRunningBurst = false;
    private bool isStunned = false;
    private bool isAttacking = false;
    private bool isRecovering = false;
    private bool lastAttackWasArea = false;
    private bool isDead = false;

    private float nextAttackTime = 0f;
    private float attackEndFailSafeTime = 0f;
    private float recoveryEndTime = 0f;
    private float stateTimer = 0f;
    private int damageAccumulatedForStun = 0;
    private int lastKnownHealth;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        damageable = GetComponent<Damageable>();

        originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (damageable != null)
        {
            lastKnownHealth = damageable.Health;
            damageable.isSlideInvincible = !isFightStarted;
        }

        anim.SetBool("isHalfLife", false);
    }

    private void Update()
    {
        if (damageable != null && !damageable.IsAlive)
        {
            if (!isDead)
            {
                Die();
            }
            return;
        }

        if (!isFightStarted)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("isMoving", false);
            return;
        }

        if (player == null)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("isMoving", false);
            return;
        }

        CheckHealthAndDamage();

        if (isAttacking && Time.time >= attackEndFailSafeTime)
        {
            EndAttack();
        }

        if (isRecovering && Time.time >= recoveryEndTime)
        {
            isRecovering = false;
        }

        if (isStunned || isAttacking || isRecovering)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("isMoving", false);
            return;
        }

        float distanceX = player.position.x - transform.position.x;
        FacePlayer(distanceX);

        if (isPhase2)
        {
            UpdateRunExhaustCycle();
        }

        bool inRange = attackDetectionZone != null && attackDetectionZone.isPlayerInRange;

        if (inRange)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("isMoving", false);

            if (Time.time >= nextAttackTime)
            {
                ChooseRandomAttack();
            }
        }
        else
        {
            MoveTowardsPlayer(Mathf.Sign(distanceX));
        }
    }

    public void StartFight()
    {
        isFightStarted = true;
        if (damageable != null)
        {
            damageable.isSlideInvincible = false;
            lastKnownHealth = damageable.Health;
        }
    }

    private void CheckHealthAndDamage()
    {
        if (damageable == null) return;

        int currentHealth = damageable.Health;

        if (bossHealthBar != null && isFightStarted)
        {
            bossHealthBar.SetHealth(currentHealth);
        }

        if (currentHealth < lastKnownHealth)
        {
            int damageTaken = lastKnownHealth - currentHealth;

            if (!isStunned)
            {
                damageAccumulatedForStun += damageTaken;
                if (damageAccumulatedForStun >= damageToStun)
                {
                    damageAccumulatedForStun = 0;
                    StartCoroutine(StunRoutine());
                }
            }

            lastKnownHealth = damageable.Health;
        }

        float healthPercent = (float)damageable.Health / damageable.MaxHealth;
        if (!isPhase2 && healthPercent <= phase2HealthThreshold)
        {
            isPhase2 = true;
            isRunningBurst = true;
            stateTimer = runBurstDuration;

            // Attiva la booleana nell'Animator per le animazioni della Fase 2
            anim.SetBool("isHalfLife", true);
        }
    }

    private void UpdateRunExhaustCycle()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            if (isRunningBurst)
            {
                isRunningBurst = false;
                stateTimer = exhaustionDuration;
            }
            else
            {
                isRunningBurst = true;
                stateTimer = runBurstDuration;
            }
        }
    }

    private void MoveTowardsPlayer(float dirX)
    {
        float currentSpeed = walkSpeed;

        if (isPhase2)
        {
            currentSpeed = isRunningBurst ? runSpeed : exhaustedSpeed;
        }

        rb.linearVelocity = new Vector2(dirX * currentSpeed, rb.linearVelocity.y);
        anim.SetBool("isMoving", true);
        anim.SetBool("isRunning", isPhase2 && isRunningBurst);
    }

    private void FacePlayer(float distanceX)
    {
        if (distanceX > 0.1f && !isFacingRight)
        {
            isFacingRight = true;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (distanceX < -0.1f && isFacingRight)
        {
            isFacingRight = false;
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    private void ChooseRandomAttack()
    {
        isAttacking = true;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool("isMoving", false);

        anim.ResetTrigger("attackArea");
        anim.ResetTrigger("attackNormal");

        nextAttackTime = Time.time + attackCooldown + attackFailSafeDuration;
        attackEndFailSafeTime = Time.time + attackFailSafeDuration;

        if (Random.value <= areaAttackChance)
        {
            lastAttackWasArea = true;
            anim.SetTrigger("attackArea");
        }
        else
        {
            lastAttackWasArea = false;
            anim.SetTrigger("attackNormal");
        }
    }

    private IEnumerator StunRoutine()
    {
        isStunned = true;
        isAttacking = false;
        isRecovering = false;
        anim.ResetTrigger("attackArea");
        anim.ResetTrigger("attackNormal");
        anim.SetBool("isStunned", true);

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashSpriteRoutine());

        yield return new WaitForSeconds(stunDuration);

        isStunned = false;
        anim.SetBool("isStunned", false);

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        spriteRenderer.color = originalColor;
    }

    private IEnumerator FlashSpriteRoutine()
    {
        while (isStunned)
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(0.12f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.12f);
        }
    }

    public void EndAttack()
    {
        if (isStunned) return;

        isAttacking = false;

        float recovery = lastAttackWasArea ? areaAttackRecovery : normalAttackRecovery;
        isRecovering = true;
        recoveryEndTime = Time.time + recovery;

        nextAttackTime = Time.time + recovery + attackCooldown;
    }

    private void Die()
    {
        isDead = true;
        isStunned = false;
        isAttacking = false;
        isRecovering = false;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        anim.SetBool("isMoving", false);
        anim.SetBool("isAlive", false);

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (bossHealthBar != null)
        {
            bossHealthBar.HideBar();
        }

        if (exitTeleportZone != null)
        {
            exitTeleportZone.SetActive(true);
        }

        Destroy(gameObject, destroyDelay);
    }
}