using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Touching_Directions), typeof(Damageable))]
public class SprouteMan : MonoBehaviour
{   //variabile per controllare se c'è il terreno o meno 

    public DetenctionZoneNear cliffDetectionZone;
    // variabile di camminata
    public float walkSpeed = 3f;
    public float walkStopRate = 0.6f;
    public DetenctionZoneNear attackZoneNear;

    [Header("Range Attack")]
    public DetenctionZoneNear attackZoneRange; 
    public GameObject projectilePrefab;        
    public Transform firePoint;                

    [Header("Alert Settings")]
    public float searchDuration = 1.5f; // quanto tempo resta in allerta prima di girarsi
    private float searchTimer = 0f;
    private bool wasAlerted = false;

    [Header("Target Lock Bubble")]
    public float targetLockRadius = 8f;
    public float targetMemoryDuration = 3f;
    private float targetMemoryTimer = 0f;
    private Transform lockedPlayerTransform;
    private Vector3 lastKnownPlayerPos;
    private bool hasLockedTarget = false;

    private bool isIntangible = false;
    private Collider2D[] cachedColliders;

    Animator animator;
    // riferimento al rigid body per poter settare la velocity
    Rigidbody2D rb;
    Touching_Directions td;
    Damageable damageable;
    // cosi il nemico cambierà direzione dx e sx
    public enum WalkableDirection { Right, Left };
    private WalkableDirection _walkDirection;
    private Vector2 walkDVector = Vector2.right;

    public WalkableDirection CurrentWalkDirection
    {
        get { return _walkDirection; }
        set
        {
            // controllo la direzione del personaggio
            if (_walkDirection != value)
            {
                // in quel caso flippiamo la direzione
                gameObject.transform.localScale = new Vector2(gameObject.transform.localScale.x * -1, gameObject.transform.localScale.y);
                if (value == WalkableDirection.Right)
                {
                    walkDVector = Vector2.right;

                }
                else if (value == WalkableDirection.Left)
                {
                    walkDVector = Vector2.left;
                }
            }


            _walkDirection = value;
        }
    }
    public bool _hasTarget = false; 
    public bool HasTarget
    {
        get
        {
            return _hasTarget;
        }
        private set
        {
            _hasTarget = value;
            animator.SetBool(AnimationStrings.hasTarget, value);
        }
    }

    public bool CanMove
    {
        get
        {
            return animator.GetBool(AnimationStrings.canMove);
        }
    }


    //metodo che serve ad impostare un cooldown fra un attacco nemico ed il prossimo 
    public float AttackCoolDown
    {
        get
        {
            return animator.GetFloat(AnimationStrings.attackCoolDown);
        }

        private set
        {
            //per evitare che il valore vado sotto lo zero usiamo Mathf.Max(), il valore di sinistra è quello minimo che può avere il value
            animator.SetFloat(AnimationStrings.attackCoolDown, Mathf.Max(value, 0));
        }
    }

    // appena parte l'animazione
    private void Awake()
    {
        // prendiamo il componente del rigid body
        rb = GetComponent<Rigidbody2D>();
        // salviamo il componente della direzio ne in cui tocchiamo con il nemico
        td = GetComponent<Touching_Directions>();
        animator = GetComponent<Animator>();
        damageable = GetComponent<Damageable>();
        cachedColliders = GetComponentsInChildren<Collider2D>(true);

        if (transform.localScale.x < 0)
        {
            _walkDirection = WalkableDirection.Left;
            walkDVector = Vector2.left;
        }
        else
        {
            _walkDirection = WalkableDirection.Right;
            walkDVector = Vector2.right;
        }
    }

    // metodo che aiuta a capire se il player è vivo o no
    private bool HasAliveTarget(DetenctionZoneNear zone)
    {
        if (zone == null) return false;

        foreach (Collider2D col in zone.detectedColliders)
        {
            if (col == null) continue;

            Damageable targetDamageable = col.GetComponent<Damageable>();
            if (targetDamageable != null && targetDamageable.IsAlive)
            {
                return true;
            }
        }
        return false;
    }

    void Update()
    {
    
        if (damageable != null && !damageable.IsAlive)
        {
            SetIntangible(true);
            return;
        }

        bool isAttacking = IsCurrentlyAttacking();

        // controlla se il player è nel range vicino (solo se la zona contiene un target valido)
        Transform nearTarget = GetValidTargetTransform(attackZoneNear);
        bool nearTargetValid = nearTarget != null;
        HasTarget = nearTargetValid;

        // controlla se il player è nel range a distanza (annullato se sta già attaccando o non è nella direzione corretta)
        Transform rangeTarget = GetValidTargetTransform(attackZoneRange);
        bool hasRangeTarget = !isAttacking && rangeTarget != null && IsPositionInFacingDirection(rangeTarget.position);
        animator.SetBool("hasRangeTarget", hasRangeTarget);

        // se ti vede da vicino o da lontano resta in allerta, altrimenti dopo un breve timer si gira
        if (HasTarget || hasRangeTarget)
        {
            wasAlerted = true;
            searchTimer = searchDuration;
        }
        else if (wasAlerted)
        {
            searchTimer -= Time.deltaTime;
            if (searchTimer <= 0f)
            {
                FlipDirection();
                wasAlerted = false;
            }
        }

        if (AttackCoolDown > 0)
        {
            AttackCoolDown -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        // controllaimo se la direzione del tocco è sul muro e che sia sul terreno  
        if (td.isGround && td.isOnWall)
        {
            // flippo la direzione
            FlipDirection();
        }
        if (!damageable.isHit)
        {
            if (CanMove)
                // settiamo la velocity
                rb.linearVelocity = new Vector2(walkSpeed * walkDVector.x, rb.linearVelocity.y);
            else
                rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, walkStopRate), rb.linearVelocity.y);
        }
    }
    private void SetIntangible(bool intangible)
    {
        if (isIntangible == intangible)
        {
            return;
        }

        isIntangible = intangible;

        if (cachedColliders != null)
        {
            foreach (Collider2D col in cachedColliders)
            {
                if (col != null)
                {
                    col.enabled = !intangible;
                }
            }
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = intangible ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
        }
    }

    private void FlipDirection()
    {
        // controlliamo la direzione 
        if (CurrentWalkDirection == WalkableDirection.Right)
        {
            CurrentWalkDirection = WalkableDirection.Left; // la flippo verso sx
        }
        else if (CurrentWalkDirection == WalkableDirection.Left)
        {
            CurrentWalkDirection = WalkableDirection.Right; // la flippo a dx
        }
        else
        {
            Debug.LogError("Direzione di camminata non settata");
        }
    }

    public void OnHit(int damage, Vector2 knockback)
    {
        rb.linearVelocity = new Vector2(knockback.x, rb.linearVelocity.y + knockback.y);

        // attiva lo stato di allerta quando viene colpito
        wasAlerted = true;
        searchTimer = searchDuration;

        // se viene colpito da dietro, si gira verso il player
        if (knockback.x > 0 && CurrentWalkDirection == WalkableDirection.Right)
        {
            CurrentWalkDirection = WalkableDirection.Left;
        }
        else if (knockback.x < 0 && CurrentWalkDirection == WalkableDirection.Left)
        {
            CurrentWalkDirection = WalkableDirection.Right;
        }
    }

    public void OnCliffDetected()
    {
        if (td.isGround)
        {
            FlipDirection();
        }
    }

    // da chiamare tramite Animation Event nell'animazione sproute_rangeAttack
    public void FireProjectile()
    {
        if (projectilePrefab == null || firePoint == null) return;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projectileScript = proj.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.Initialize(walkDVector);
        }
    }

    private void LockOnTarget(Transform target)
    {
        lockedPlayerTransform = target;
        lastKnownPlayerPos = target.position;
        targetMemoryTimer = targetMemoryDuration;
        hasLockedTarget = true;
    }

    private void ClearTargetLock()
    {
        hasLockedTarget = false;
        lockedPlayerTransform = null;
        targetMemoryTimer = 0f;
    }

    private void FacePosition(Vector3 targetPos)
    {
        float deltaX = targetPos.x - transform.position.x;
        if (Mathf.Abs(deltaX) < 0.15f) return;

        if (deltaX > 0f && CurrentWalkDirection != WalkableDirection.Right)
        {
            CurrentWalkDirection = WalkableDirection.Right;
        }
        else if (deltaX < 0f && CurrentWalkDirection != WalkableDirection.Left)
        {
            CurrentWalkDirection = WalkableDirection.Left;
        }
    }

    private bool IsCurrentlyAttacking()
    {
        if (animator == null) return false;
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.IsTag("Attack") || stateInfo.IsName("sproute_rangeAttack") || stateInfo.IsName("Attack");
    }

    private Transform GetValidTargetTransform(DetenctionZoneNear zone)
    {
        if (zone == null || zone.detectedColliders == null || zone.detectedColliders.Count == 0)
            return null;

        int playerLayer = LayerMask.NameToLayer("Player");
        for (int i = zone.detectedColliders.Count - 1; i >= 0; i--)
        {
            Collider2D col = zone.detectedColliders[i];
            if (col == null || !col.enabled || !col.gameObject.activeInHierarchy)
            {
                zone.detectedColliders.RemoveAt(i);
                continue;
            }

            if (playerLayer != -1 && col.gameObject.layer != playerLayer)
                continue;
            
            Damageable targetDamageable = col.GetComponent<Damageable>();
            if (targetDamageable != null && !targetDamageable.IsAlive)
            {
                continue;
            }

            return col.transform;
        }

        return null;
    }

    private bool IsPositionInFacingDirection(Vector3 pos)
    {
        float deltaX = pos.x - transform.position.x;
        if (Mathf.Abs(deltaX) < 0.05f) return true;
        if (walkDVector.x > 0 && deltaX > 0) return true;
        if (walkDVector.x < 0 && deltaX < 0) return true;
        return false;
    }

    private bool HasValidAttackTargetInDirection()
    {
        Transform near = GetValidTargetTransform(attackZoneNear);
        if (near != null && IsPositionInFacingDirection(near.position)) return true;

        Transform range = GetValidTargetTransform(attackZoneRange);
        if (range != null && IsPositionInFacingDirection(range.position)) return true;

        return false;
    }

    private void CancelAttack()
    {
        HasTarget = false;
        if (animator != null)
        {
            animator.SetBool("hasRangeTarget", false);
            animator.ResetTrigger("attack");
            animator.ResetTrigger("rangedAttack");
        }
    }
}