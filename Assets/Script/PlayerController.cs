using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody2D), typeof(Touching_Directions), typeof(Damageable))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 7f;
    public float airWalkSpeed = 3f;
    public float jumpImpulse = 10f;
    public float slideDuration = 0.6f;
    public float slideCooldown = 1.0f;

    [Header("Bow Attack")]
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public float bowCooldown = 0.6f; // secondi di attesa tra una freccia e l'altra
    public int maxArrows = 20;
    public int currentArrows = 10;
    public TMP_Text arrowCountText;
    private float nextBowTime = 0f; // serve per evitare lo spam delle frecce

    private Vector2 savedArrowDir = Vector2.right; // direzione della freccia

    Damageable damageable;
    Touching_Directions touchingD;

    Vector2 moveInput;
    bool canSlide = true;
    private bool isGameOver = false;
    private bool isPointerOverUI = false;
    private int playerLayer;
    private int enemyLayer;
    private float originalGravityScale = 1f;

    // calcola la velocità attuale in base a cosa sta facendo il player
    public float CurrentMoveSpeed
    {
        get
        {
            if (CanMove)
            {
                if (isMoving && !touchingD.isOnWall)
                {
                    if (touchingD.isGround)
                    {
                        if (isRunning)
                        {
                            return runSpeed;
                        }
                        else
                        {
                            return walkSpeed;
                        }
                    }
                    else
                    {
                        return airWalkSpeed;
                    }
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }
    }

    [SerializeField]
    private bool _isMoving = false;
    public bool isMoving
    {
        get { return _isMoving; }
        private set
        {
            _isMoving = value;
            animator.SetBool(AnimationStrings.isMoving, value);
        }
    }

    [SerializeField]
    private bool _isRunning = false;
    public bool isRunning
    {
        get { return _isRunning; }
        private set
        {
            _isRunning = value;
            animator.SetBool(AnimationStrings.isRunning, value);
        }
    }

    [SerializeField]
    private bool _isSliding = false;
    public bool isSliding
    {
        get { return _isSliding; }
        private set
        {
            _isSliding = value;
            animator.SetBool(AnimationStrings.isSliding, value);
        }
    }

    private bool _isFacingRight = true;
    public bool isFacingRight
    {
        get
        {
            return _isFacingRight;
        }
        private set
        {
            // se cambia direzione flippo lo sprite sull'asse X
            if (_isFacingRight != value)
            {
                transform.localScale *= new Vector2(-1, 1);
            }
            _isFacingRight = value;
        }
    }

    public bool IsAlive
    {
        get
        {
            return animator.GetBool(AnimationStrings.isAlive);
        }
    }

    Rigidbody2D rb;
    Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravityScale = rb.gravityScale; // salvo il valore originale della gravità del player
        animator = GetComponent<Animator>();
        touchingD = GetComponent<Touching_Directions>();
        damageable = GetComponent<Damageable>();
        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
        UpdateArrowUI(); // aggiorna subito la scritta delle frecce all'avvio
    }

    private void OnDisable()
    {
        SetSlideInvincibility(false);
    }

    private void Update()
    {   isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (!IsAlive && !isGameOver)
        {
            isGameOver = true;
            StartCoroutine(FreezeGameAfterDeath());
        }
    }

    private IEnumerator FreezeGameAfterDeath()
    {
        // fermo subito il player sull'asse X così i nemici non lo spingono giù
        rb.linearVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

        // aspetta che finisca l'animazione di morte (regola i secondi se serve)
        yield return new WaitForSecondsRealtime(1.0f);

        Time.timeScale = 0f; // blocca tutto il gioco

        // attiva lo schermo grigio, la scritta WASTED e i due pulsanti
        GameOverUI gameOverUI = FindAnyObjectByType<GameOverUI>();
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
    }

    private void FixedUpdate()
    {
        if (!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            isMoving = false;
            isRunning = false;
            animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocityY);
            return;
        }

        // Se sta prendendo danno non sovrascrivo la spinta del knockback
        if (!damageable.isHit)
        {
            float targetX = moveInput.x * CurrentMoveSpeed;
            float targetY = rb.linearVelocity.y;

            // Se è a terra e fermo, spegne la gravità così non scivola giù dalla salita, e spegne la gravità
            if (touchingD.isGround && moveInput.x == 0 && rb.linearVelocity.y <= 0.1f)
            {
                rb.gravityScale = 0f;
                targetY = 0f;
            }
            else
            {
                rb.gravityScale = originalGravityScale; 
            }

            rb.linearVelocity = new Vector2(targetX, targetY);
        }

        animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocityY);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory)
        {
            moveInput = Vector2.zero;
            isMoving = false;
            return;
        }

        moveInput = context.ReadValue<Vector2>();
        if (IsAlive)
        {
            isMoving = moveInput != Vector2.zero;
            SetFacingDirection(moveInput);
        }
        else
        {
            isMoving = false;
        }
    }

    private void SetFacingDirection(Vector2 moveInput)
    {
        if (moveInput.x > 0 && !isFacingRight)
        {
            isFacingRight = true;
        }
        else if (moveInput.x < 0 && isFacingRight)
        {
            isFacingRight = false;
        }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return; // non puo correre

        if (context.started)
        {
            isRunning = true;
        }
        else if (context.canceled)
        {
            isRunning = false;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return; // non si può saltare

        if (context.started && touchingD.isGround && CanMove)
        {
            animator.SetTrigger(AnimationStrings.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
    }

    public void OnSlide(InputAction.CallbackContext context)
    {
        if (!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return; // non si può scivolare

        if (context.started && canSlide && !isSliding && touchingD.isGround && CanMove)
        {
            StartCoroutine(SlideRoutine());
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {   
        if(!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory || isPointerOverUI) return; // se il player è morto o c'è un dialogo aperto non può attaccare
    

        if (context.started && IsAlive)
        {
            animator.SetTrigger(AnimationStrings.AttackTrigger);
            Debug.Log("Attacco premuto");
        }
    }

    // gestisce durata e cooldown della scivolata
    private IEnumerator SlideRoutine()
    {
        canSlide = false;
        isSliding = true;
        SetSlideInvincibility(true);

        yield return new WaitForSeconds(slideDuration);

        isSliding = false;
        SetSlideInvincibility(false);

        yield return new WaitForSeconds(slideCooldown);
        canSlide = true;
    }

    private void SetSlideInvincibility(bool active)
    {
        if (playerLayer != -1 && enemyLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, active);
        }

        if (damageable != null)
        {
            damageable.isSlideInvincible = active;
        }
    }

    public bool CanMove
    {
        get
        {
            return animator.GetBool(AnimationStrings.canMove);
        }
    }

    public void onHit(int damage, Vector2 knockback)
    {
        if (!IsAlive) return;
        rb.linearVelocity = new Vector2(knockback.x, rb.linearVelocity.y + knockback.y);
    }


    // metodo per interagire con entrambi i tipi di villager
    private VillagerInteract currentInteractVillager;
    private VillagerDialogue currentDialogueVillager;

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!IsAlive) return; // se il player è morto non può interagire
        if (context.started)
        {
            if (currentInteractVillager != null)
            {
                Debug.Log("Interact started!");
                currentInteractVillager.Interact();
            }
            else if (currentDialogueVillager != null)
            {
                Debug.Log("Interact started!");
                currentDialogueVillager.TriggerDialogue(); // chiamo il metodo TriggerDialogue() del villager corrente
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out VillagerInteract interactVillager))
        {
            currentInteractVillager = interactVillager;
        }

        if (collision.TryGetComponent(out VillagerDialogue dialogueVillager))
        {
            currentDialogueVillager = dialogueVillager;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out VillagerInteract interactVillager) && interactVillager == currentInteractVillager)
        {
            currentInteractVillager = null;
        }

        if (collision.TryGetComponent(out VillagerDialogue dialogueVillager) && dialogueVillager == currentDialogueVillager)
        {
            currentDialogueVillager = null;
        }
    }

    public void OnRangedAttack(InputAction.CallbackContext context)
    {
        if (!IsAlive || DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return; // se il player è morto o c'è un dialogo aperto non può attaccare
        Debug.Log($"[BOW] phase={context.phase} IsAlive={IsAlive} DialogueOpen={DialogueManager.IsDialogueOpen} CanMove={CanMove} arrows={currentArrows}/{maxArrows} timeOK={Time.time >= nextBowTime}");

        Debug.Log($"[BOW] started={context.started} IsAlive={IsAlive} CanMove={CanMove} arrows={currentArrows}/{maxArrows}");
        // controllo anche il cooldown e se ho almeno una freccia
        if (context.started && IsAlive && CanMove && Time.time >= nextBowTime && currentArrows > 0)
        {
            nextBowTime = Time.time + bowCooldown;
            savedArrowDir = isFacingRight ? Vector2.right : Vector2.left; // salvo la direzione della freccia
            animator.SetTrigger("rangedAttack");
        }
    }

    // chiamato dall'animation event quando parte la freccia
    public void FireProjectile()
    {
        if (projectilePrefab == null || launchPoint == null || currentArrows <= 0)
        {
            return;
        }

        currentArrows--; // scalo la freccia solo quando la spara davvero
        UpdateArrowUI();
        GameObject proj = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
        // Vector2 dir = isFacingRight ? Vector2.right : Vector2.left;

        if (proj.TryGetComponent(out PlayerProjectile projectile))
        {
            projectile.Initialize(savedArrowDir); // passo la direzione salvata al momento dell'attacco
        }
    }

    // aggiunge frecce alla faretra, ritorna false se è già piena
    public bool AddArrows(int amount)
    {
        if (currentArrows >= maxArrows)
        {
            return false;
        }

        currentArrows = Mathf.Min(currentArrows + amount, maxArrows);
        UpdateArrowUI();
        CharacterEvents.arrowsPickedUp?.Invoke(gameObject, amount); // fa partire la scritta verde in UI
        return true;
    }

    private void UpdateArrowUI()
    {
        if (arrowCountText != null)
        {
            arrowCountText.text = $"{currentArrows}/{maxArrows}";
        }
    }
    public void TriggerInstantGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

        Time.timeScale = 0f;

        GameOverUI gameOverUI = FindAnyObjectByType<GameOverUI>();
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
    }

}