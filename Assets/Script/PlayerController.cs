using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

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

    Damageable damageable;
    Touching_Directions touchingD;

    Vector2 moveInput;
    bool canSlide = true;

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
        animator = GetComponent<Animator>();
        touchingD = GetComponent<Touching_Directions>();
        damageable = GetComponent<Damageable>();
    }

    private void FixedUpdate()
    {
        if (!damageable.isHit)
        {
            rb.linearVelocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.linearVelocity.y);
        }
        animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocityY);
    }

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
        if (context.started && touchingD.isGround && CanMove)
        {
            animator.SetTrigger(AnimationStrings.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
    }

    public void OnSlide(InputAction.CallbackContext context)
    {
        if (context.started && canSlide && !isSliding && touchingD.isGround && CanMove)
        {
            StartCoroutine(SlideRoutine());
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && IsAlive)
        {
            animator.SetTrigger(AnimationStrings.AttackTrigger);
            Debug.Log("Attacco premuto");
        }
    }

    private IEnumerator SlideRoutine()
    {
        canSlide = false;
        isSliding = true;

        yield return new WaitForSeconds(slideDuration);

        isSliding = false;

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

    
    // metodo per rinteragire con i villager
    private VillagerInteract currentVillager; // è un rifermineto al villager con cui volgiamo avere un interazione

    public void OnInteract(InputAction.CallbackContext context)
    {   if(!IsAlive) return; // se il player è morto non può interagire
        if(context.started && currentVillager != null)
        {
            currentVillager.Interact(); // chiamo il metodo Interact() del villager corrente
        }
    }

    public void OnRangedAttack(InputAction.CallbackContext context)
    {   if(!IsAlive || DialogueManager.IsDialogueOpen) return; // se il player è morto o c'è un dialogo aperto non può attaccare
    
        Debug.Log($"[BOW] started={context.started} IsAlive={IsAlive} CanMove={CanMove}");
        if (context.started && IsAlive && CanMove)
        {
            animator.SetTrigger("rangedAttack");
        }
    }

    public void FireProjectile()
    {
        if (projectilePrefab == null || launchPoint == null)
        {
            return;
        }

        GameObject proj = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
        Vector2 dir = isFacingRight ? Vector2.right : Vector2.left;

        if (proj.TryGetComponent(out PlayerProjectile projectile))
        {
            projectile.Initialize(dir);
        }
    }

}