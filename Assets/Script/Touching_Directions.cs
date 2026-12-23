using UnityEngine;

public class Touching_Directions : MonoBehaviour
{
    // creiamo il riferimento al collider 
    CapsuleCollider2D touchingC;

    // bisogna creare un'array che si aggiorna ogni volta
    RaycastHit2D[] groundHits = new RaycastHit2D[5];
    RaycastHit2D[] wallHits = new RaycastHit2D[5];
    RaycastHit2D[] ceilingHits = new RaycastHit2D[5];

    // per controllare che stiamo attivando il collider giusto 
    public ContactFilter2D casttFilter;

    Animator animator;

    public float groundDistance = 0.05f;
    public float wallDistance = 0.2f;
    public float ceilingDistance = 0.05f;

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

    [SerializeField] private bool _isOnWall;
    public bool isOnWall
    {   // ferma il plyer quando si muove
        get
        {
            return _isOnWall;
        }
        private set
        {
            _isOnWall = value;
            animator.SetBool(AnimationStrings.isOnWall, value);
        }
    }

    [SerializeField] private bool _isOnCeiling;
    private Vector2 wallCheckDirection => gameObject.transform.localScale.x > 0 ? Vector2.right : Vector2.left;

    public bool isOnCeiling
    {
        get
        {
            return _isOnCeiling;
        }
        private set
        {
            _isOnCeiling = value;
            animator.SetBool(AnimationStrings.isOnCeling, value);
        }
    }

    public void Awake()
    {
        touchingC = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }
    private void FixedUpdate()
    {
        // Controllo terreno
        isGround = touchingC.Cast(Vector2.down, casttFilter, groundHits, groundDistance) > 0;

        // Controllo muro: ignora le salite (controlla l'inclinazione della superficie colpita)
        int wallHitCount = touchingC.Cast(wallCheckDirection, casttFilter, wallHits, wallDistance);
        bool hitActualWall = false;
        for (int i = 0; i < wallHitCount; i++)
        {
            // Un muro verticale ha |normal.y| vicino a 0; una salita ha normal.y > 0.35 circa
            if (Mathf.Abs(wallHits[i].normal.y) < 0.35f)
            {
                hitActualWall = true;
                break;
            }
        }
        isOnWall = hitActualWall;

        // Controllo soffitto
        isOnCeiling = touchingC.Cast(Vector2.up, casttFilter, ceilingHits, ceilingDistance) > 0;
    }
}