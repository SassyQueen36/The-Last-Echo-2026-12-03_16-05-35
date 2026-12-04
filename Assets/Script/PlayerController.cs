<<<<<<< HEAD
using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
=======
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Touching_Directions))]
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f; // velocità del pg
    public float runSpeed = 7f;
<<<<<<< HEAD
    public float slideDuration = 0.6f; // durata della scivolata in secondi
    public float slideCooldown = 1.0f; // tempo di attesa prima di poter scivolare di nuovo
=======
    public float jumpImpulse = 10f; // forza del salto
    public float slideDuration = 0.6f; // durata della scivolata in secondi
    public float slideCooldown = 1.0f; // tempo di attesa prima di poter scivolare di nuovo
    Touching_Directions touchingD;
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705

    Vector2 moveInput;
    bool canSlide = true;

    // decisione delle velocità in run time
    public float CurrentMoveSpeed
    {
        get
        {
            // se il personaggio si muove
            if (isMoving)
            {
                // e se corre
                if (isRunning)
                {
                    return runSpeed;
<<<<<<< HEAD
                } else
=======
                }
                else
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
                {
                    return walkSpeed;
                }
            }
            else
            {
                return 0; // velocità dell'idle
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
<<<<<<< HEAD
            animator.SetBool("isMoving", value);
=======
            animator.SetBool(AnimationStrings.isMoving, value);
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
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
<<<<<<< HEAD
            animator.SetBool("isRunning", value);
=======
            animator.SetBool(AnimationStrings.isRunning, value);
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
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
<<<<<<< HEAD
            animator.SetBool("isSliding", value);
=======
            animator.SetBool(AnimationStrings.isSliding, value);
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
        }
    }

    private bool _isFacingRight = true;
<<<<<<< HEAD
    public bool isFacingRight {
        get
        {
            return _isFacingRight;
        } private set
        {
            // se il bool non è uguale al value, allora dobbiamo flippare il local scale
            if(_isFacingRight != value)
=======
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
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
            {
                transform.localScale *= new Vector2(-1, 1); // direzione opposta
            }
            _isFacingRight = value;
        }
    }

    Rigidbody2D rb;
    Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
<<<<<<< HEAD
=======
        touchingD = GetComponent<Touching_Directions>();
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
    }

    private void FixedUpdate()
    {
        // setto la velocità
        rb.linearVelocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.linearVelocity.y);
<<<<<<< HEAD
=======
        animator.SetFloat(AnimationStrings.yVelocity, rb.linearVelocityY);
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
    }

    // metodo per azionare un movimento del pg
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        isMoving = moveInput != Vector2.zero;
        SetFacingDirection(moveInput);
    }

    private void SetFacingDirection(Vector2 moveInput)
    {
<<<<<<< HEAD
        if(moveInput.x > 0 && !isFacingRight)
        {
            // ci dobbiamo muovere verso destra
            isFacingRight = true;
        } else if(moveInput.x < 0 && isFacingRight)
=======
        if (moveInput.x > 0 && !isFacingRight)
        {
            // ci dobbiamo muovere verso destra
            isFacingRight = true;
        }
        else if (moveInput.x < 0 && isFacingRight)
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
        {
            // dobbiamo muoverci verso sinistra
            isFacingRight = false;
        }
    }
<<<<<<< HEAD
=======

>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
    // metodo per azionare la corsa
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

<<<<<<< HEAD
    // metodo per azionare la scivolata a tempo
    public void OnSlide(InputAction.CallbackContext context)
    {
        if (context.started && canSlide && !isSliding)
        {
            StartCoroutine(SlideRoutine());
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
=======
    // metodo per azionare il salto
    public void OnJump(InputAction.CallbackContext context)
    {
        // TODO: controllare anche che il personaggio sia vivo
        if (context.started && touchingD.isGround)
        {
            animator.SetTrigger(AnimationStrings.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpImpulse);
        }
    }

    // metodo per azionare la scivolata a tempo
    public void OnSlide(InputAction.CallbackContext context)
    {
        if (context.started && canSlide && !isSliding && touchingD.isGround)
        {
            isSliding = true;
        }
        else if (context.canceled)
        {
            isSliding = false;
        }
>>>>>>> b86b41779d8632855f825fd1a7bbd9deaca37705
    }
}