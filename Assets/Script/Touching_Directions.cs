using UnityEngine;

public class Touching_Directions : MonoBehaviour
{
    // creiamo il riferimento al collider 
    CapsuleCollider2D touchingC;

    // bisogna creare un'array che si aggiorna ogni volta
    RaycastHit2D[] groundHits = new RaycastHit2D[5];

    // per controllare che stiamo attivando il collider giusto 
    public ContactFilter2D casttFilter;

    Animator animator;

    public float groundDistance = 0.05f;

    [SerializeField] private bool _isGround;

    public bool isGround
    {
        get
        {
            return _isGround;
        }
        private set
        {
            _isGround = value;
            animator.SetBool(AnimationStrings.isGround, value);
        }
    }

    public void Awake()
    {
        touchingC = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        // se isGround è true significa che sta toccando il terreno
        isGround = touchingC.Cast(Vector2.down, casttFilter, groundHits, groundDistance) > 0;
    }
}