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

    [Header("Random Patrol Speed")]
    public bool isDummy = false;
    public float minWalkSpeed = 1.2f;
    public float maxWalkSpeed = 4.2f;
    public float minSpeedChangeTime = 0.8f;
    public float maxSpeedChangeTime = 2.5f;
    private float currentPatrolSpeed;
    private float speedChangeTimer = 0f;

    [Header("Range Attack")]
    public DetenctionZoneNear attackZoneRange;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Fatigue Settings")]
    public int attacksBeforeTired = 2; // dopo quanti attacchi si stanca
    public float tiredDuration = 2.0f; // secondi in cui resta fermo/stanco
    private int attackCount = 0;
    private float tiredTimer = 0f;
    private bool wasAttackingLastFrame = false;

    [Header("Alert Settings")]
    public float searchDuration = 1.5f; // quanto tempo resta in allerta prima di girarsi
    private float searchTimer = 0f;
    private bool wasAlerted = false;

    [Header("Target Lock Bubble")]
    public float targetLockRadius = 8f; // bolla intorno al nemico entro cui mantiene il target
    public float targetMemoryDuration = 3f; // secondi di memoria dopo l'uscita dalle zone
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

    private bool _hasRangeTarget = false;
    public bool HasRangeTarget
    {
        get
        {
            return _hasRangeTarget;
        }
        private set
        {
            _hasRangeTarget = value;
            animator.SetBool(AnimationStrings.hasRangeTarget, value);
        }
    }

    private bool _isTired = false;
    public bool IsTired
    {
        get
        {
            return _isTired;
        }
        private set
        {
            _isTired = value;
            animator.SetBool(AnimationStrings.isTired, value);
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
        // salviamo il componente della direzione in cui tocchiamo con il nemico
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

        PickNewPatrolSpeed();
    }

    void Update()
    {
        if (damageable != null && !damageable.IsAlive)
        {
            SetIntangible(true);
            return;
        }
        // se c'è un dialogo aperto o l'inventario aperto, il nemico non può attaccare
        if(DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            HasTarget = false;
            HasRangeTarget = false;
            return;
        }

        if (isDummy)
        {
            HasTarget = false;
            HasRangeTarget = false;
            return;
        }

        bool isAttacking = IsCurrentlyAttacking();

        // Quando termina un attacco (passa da attacking = true a false), incrementa il contatore
        if (wasAttackingLastFrame && !isAttacking)
        {
            attackCount++;
            if (attackCount >= attacksBeforeTired)
            {
                IsTired = true;
                tiredTimer = tiredDuration;
                attackCount = 0;
            }
        }
        wasAttackingLastFrame = isAttacking;

        // Gestisce la durata della stanchezza
        if (IsTired)
        {
            tiredTimer -= Time.deltaTime;
            if (tiredTimer <= 0f)
            {
                IsTired = false;
            }
        }

        // controlla se il player è nel range vicino (solo se la zona contiene un target valido)
        Transform nearTarget = GetValidTargetTransform(attackZoneNear);
        bool nearTargetValid = !IsTired && nearTarget != null;
        HasTarget = nearTargetValid;

        // controlla se il player è nel range a distanza (annullato se sta già attaccando o non è nella direzione corretta)
        Transform rangeTarget = GetValidTargetTransform(attackZoneRange);
        bool hasRangeTarget = !IsTired && !isAttacking && rangeTarget != null && IsPositionInFacingDirection(rangeTarget.position);
        HasRangeTarget = hasRangeTarget;

        // aggiorna la bolla di target se il player è in una zona o dentro targetLockRadius
        Transform visibleTarget = nearTarget != null ? nearTarget : rangeTarget;
        if (visibleTarget != null)
        {
            LockOnTarget(visibleTarget);
        }
        else if (hasLockedTarget)
        {
            if (lockedPlayerTransform != null &&
                lockedPlayerTransform.gameObject.activeInHierarchy &&
                Vector2.Distance(transform.position, lockedPlayerTransform.position) <= targetLockRadius)
            {
                lastKnownPlayerPos = lockedPlayerTransform.position;
                targetMemoryTimer = targetMemoryDuration;
            }
            else
            {
                targetMemoryTimer -= Time.deltaTime;
                if (targetMemoryTimer <= 0f)
                {
                    ClearTargetLock();
                }
            }
        }

        // orienta il nemico verso l'ultima posizione nota finché ha memoria attiva (senza girarlo durante l'attacco)
        if (hasLockedTarget && !isAttacking && !damageable.isHit && td.isGround)
        {
            FacePosition(lastKnownPlayerPos);
        }

        // mantiene solo il flag di allerta senza forzare flip casuali durante la pattuglia
        if (nearTargetValid || hasRangeTarget || hasLockedTarget)
        {
            wasAlerted = true;
            searchTimer = searchDuration;
        }
        else if (wasAlerted)
        {
            searchTimer -= Time.deltaTime;
            if (searchTimer <= 0f)
            {
                wasAlerted = false;
            }
        }

        // se non ci vede, varia la velocità di pattuglia a intervalli casuali
        if (!hasLockedTarget && !nearTargetValid && !hasRangeTarget)
        {
            speedChangeTimer -= Time.deltaTime;
            if (speedChangeTimer <= 0f)
            {
                PickNewPatrolSpeed();
            }
        }

        if (AttackCoolDown > 0)
        {
            AttackCoolDown -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (isIntangible)
        {
            return;
        }
        // ferma la fisic del nemico se c'è un dialogo aperto o l'inventario aperto
        if(DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (isDummy)
        {
            if (!damageable.isHit)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            return;
        }

        bool hasCliffAhead = cliffDetectionZone != null && cliffDetectionZone.detectedColliders.Count == 0;

        // controlliamo se la direzione del tocco è sul muro e che sia sul terreno  
        if (!IsCurrentlyAttacking() && td.isGround && (td.isOnWall || hasCliffAhead))
        {
            if ((hasCliffAhead || td.isOnWall) && hasLockedTarget)
            {
                ClearTargetLock();
                CancelAttack();
                wasAlerted = false;
                searchTimer = 0f;
            }

            // flippo la direzione
            FlipDirection();
        }
        if (!damageable.isHit)
        {
            if (CanMove && !IsTired && !(td.isGround && hasCliffAhead))
            {
                float activeSpeed = hasLockedTarget ? walkSpeed : currentPatrolSpeed;
                // settiamo la velocity
                rb.linearVelocity = new Vector2(activeSpeed * walkDVector.x, rb.linearVelocity.y);
            }
            else
                rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, walkStopRate), rb.linearVelocity.y);
        }
    }

    private void PickNewPatrolSpeed()
    {
        currentPatrolSpeed = UnityEngine.Random.Range(minWalkSpeed, maxWalkSpeed);
        speedChangeTimer = UnityEngine.Random.Range(minSpeedChangeTime, maxSpeedChangeTime);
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

        WalkableDirection previousDirection = CurrentWalkDirection;

        // se viene colpito da dietro, si gira verso il player
        if (knockback.x > 0 && CurrentWalkDirection == WalkableDirection.Right)
        {
            CurrentWalkDirection = WalkableDirection.Left;
        }
        else if (knockback.x < 0 && CurrentWalkDirection == WalkableDirection.Left)
        {
            CurrentWalkDirection = WalkableDirection.Right;
        }

        if (isDummy) return;

        // attiva lo stato di allerta quando viene colpito
        wasAlerted = true;
        searchTimer = searchDuration;

        // se viene colpito, aggancia la bolla di target anche se era fuori dalle zone di detection
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            LockOnTarget(playerObj.transform);
        }
        else
        {
            hasLockedTarget = true;
            targetMemoryTimer = targetMemoryDuration;
            lastKnownPlayerPos = transform.position + new Vector3(-knockback.x, 0f, 0f);
        }

        // se cambia direzione o non ha un bersaglio valido davanti, annulla l'attacco in corso
        if (CurrentWalkDirection != previousDirection || !HasValidAttackTargetInDirection())
        {
            CancelAttack();
        }
    }

    public void OnCliffDetected()
    {
        if (isDummy) return;

        if (td.isGround && !IsCurrentlyAttacking())
        {
            if (hasLockedTarget)
            {
                ClearTargetLock();
                CancelAttack();
                wasAlerted = false;
                searchTimer = 0f;
            }

            FlipDirection();
        }
    }

    // da chiamare tramite Animation Event nell'animazione sproute_rangeAttack
    public void FireProjectile()
    {   if(DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return; // se c'è un dialogo aperto o l'inventario aperto, il nemico non può attaccare
        if (isDummy || isIntangible || projectilePrefab == null || firePoint == null) return;

        // se non ha più un bersaglio a distanza nella direzione in cui guarda, annulla lo sparo
        Transform rangeTarget = GetValidTargetTransform(attackZoneRange);
        if (rangeTarget == null || !IsPositionInFacingDirection(rangeTarget.position))
        {
            CancelAttack();
            return;
        }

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
        HasRangeTarget = false;
    }
}