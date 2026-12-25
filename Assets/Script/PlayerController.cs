using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Touching_Directions),typeof(Damageable))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f; // velocità del pg
    public float runSpeed = 7f;
    public float airWalkSpeed = 3f;
    public float jumpImpulse = 10f; // forza del salto
    public float slideDuration = 0.6f; // durata della scivolata in secondi
    public float slideCooldown = 1.0f; // tempo di attesa prima di poter scivolare di nuovo
    private float defaultGravity; 

    private bool jumpRequested = false; 
    
    Damageable damageable;
    Touching_Directions touchingD;


    Vector2 moveInput;
    bool canSlide = true;

    // decisione delle velocità in run time
    public float CurrentMoveSpeed
    {   
        get
        {
            if (CanMove)
            {
                if (InventoryUI.OpenInventory)
                {
                    return 0;
                }
                
                //se posso muovere
                // se il personaggio si muove
                if (isMoving && !touchingD.isOnWall)
                {
                    if (touchingD.isGround)
                    {
                        // e se corre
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
                    {   // Movimento in aria
                        return airWalkSpeed;
                    }
                }
                else
                {
                    return 0; // velocità dell'idle
                }
            }
            else
            {
                return 0; // se non posso muovermi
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
            // se il bool non è uguale al value, allora dobbiamo flippare il local scale
            if (_isFacingRight != value)
            {
                transform.localScale *= new Vector2(-1, 1); // direzione opposta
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
        defaultGravity = rb.gravityScale; // Salva la gravità originale (es. 1 o 3)
        animator = GetComponent<Animator>();
        touchingD = GetComponent<Touching_Directions>();
        damageable = GetComponent<Damageable>();
    }

    

    private bool isJumping = false; // Vero SOLO quando stai davvero saltando

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && touchingD.isGround && CanMove)
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        if (!damageable.isHit)
        {
            if (jumpRequested)
            {
                // Salto vero e proprio
                isJumping = true;
                rb.gravityScale = defaultGravity;
                animator.SetTrigger(AnimationStrings.jump);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
                jumpRequested = false;
            }
            else if (touchingD.isGround && !isMoving && !isJumping)
            {
                // Fermo a terra o sulla rampa e NON stai saltando: inchioda il player
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                // In movimento o in aria
                rb.gravityScale = defaultGravity;
                rb.linearVelocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.linearVelocity.y);

                // Reset del flag solo quando inizi a scendere e tocchi di nuovo terra
                if (isJumping && touchingD.isGround && rb.linearVelocity.y <= 0.01f)
                {
                    isJumping = false;
                }
            }
        }

        animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocityY);

    }

    // metodo per azionare un movimento del pg
    public void OnMove(InputAction.CallbackContext context)
    {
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
        if (DialogueManager.IsDialogueOpen)
        {   // devo azzerare i movimenti del player se il dialogo è on
            moveInput = Vector2.zero;
            isMoving = false;
            return;
        }
        if (moveInput.x > 0 && !isFacingRight)
        {
            // ci dobbiamo muovere verso destra
            isFacingRight = true;
        }
        else if (moveInput.x < 0 && isFacingRight)
        {
            // dobbiamo muoverci verso sinistra
            isFacingRight = false;
        }
    }

    // metodo per azionare la corsa
    public void OnRun(InputAction.CallbackContext context)
    {   
        if(DialogueManager.IsDialogueOpen) return;

        if (context.started)
        {
            isRunning = true;
        }
        else if (context.canceled)
        {
            isRunning = false;
        }
    }

    // metodo per azionare il salto
    public void OnJump(InputAction.CallbackContext context)
    {
        // TODO: controllare anche che il personaggio sia vivo
        if (context.started && touchingD.isGround && CanMove && !InventoryUI.OpenInventory)
        {
            
            animator.SetTrigger(AnimationStrings.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
    }

    // metodo per azionare la scivolata a tempo
    public void OnSlide(InputAction.CallbackContext context)
    {   
        if(DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return;

        if (context.started && canSlide && !isSliding && touchingD.isGround && CanMove)
        {
            StartCoroutine(SlideRoutine());
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {   // controllo che se il player sta interagendo con un villager, blocco l'attacco
        if(DialogueManager.IsDialogueOpen || InventoryUI.OpenInventory) return;

        if (context.started && touchingD.isGround)
        {   // setto il trigger quando il player tocca il pavimento
            animator.SetTrigger(AnimationStrings.AttackTrigger);
            Debug.Log("Attacco premuto");
        }
    }

    private IEnumerator SlideRoutine()
    {
        canSlide = false;
        isSliding = true;

        // attende la durata della scivolata
        yield return new WaitForSeconds(slideDuration);

        // fa rialzare il personaggio
        isSliding = false;

        // attende il cooldown prima di permettere un'altra scivolata
        yield return new WaitForSeconds(slideCooldown);
        canSlide = true;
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
        rb.linearVelocity = new Vector2(knockback.x, rb.linearVelocity.y + knockback.y);
    }

    // metodo pe rinteragire con i villager
    private VillagerInteract currentVillager; // è un rifermineto al villager con cui volgiamo avere un interazione

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.started && currentVillager != null)
        {
            // se è partita l'interazione, richiamo i lmetodo della classe
            currentVillager.Interact();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<VillagerInteract>(out VillagerInteract villager))
        {
            currentVillager = villager; // aggiorno il villager corrente
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.TryGetComponent<VillagerInteract>(out VillagerInteract villager) && villager == currentVillager)
        {
            currentVillager = null; // esco dall'interazione
        }
    }
}