using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour

{

    public UnityEvent<int, Vector2> damageableHit;
    Animator animator;

    // vita totale per mostrarla nell'inspector
    [SerializeField]
    private int _maxHealth = 100;
    public int MaxHealth
    {
        get
        {
            return _maxHealth;
        }
        set
        {
            _maxHealth = value;

        }
    }

    [SerializeField]
    private int _health = 100;

    public int Health
    {
        get
        {

            return _health;
        }
        set
        {
            _health = value;
            //se la vita va sotto 0, il player è morto( gg) 
            if (_health <= 0)
            {
                IsAlive = false;
            }
        }
    }
    [SerializeField]
    private bool _isAlive = true;
    [SerializeField]
    private bool isInvicible = false;
    public bool isSlideInvincible = false;
    private float timeSinceHit = 0;
    [SerializeField]
    private float invincibilityTime = 0.25f;
    public bool isHit
    {
        get
        {
            return animator.GetBool(AnimationStrings.isHit);

        }

        private set
        {
            animator.SetBool(AnimationStrings.isHit, value);

        }


    }

    public bool IsAlive
    {
        get
        {
            return _isAlive;
        }
        set
        {
            _isAlive = value;
            animator.SetBool(AnimationStrings.isAlive, value);
            Debug.Log("isAlive set " + value);
        }

    }
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isInvicible)
        {
            if (timeSinceHit > invincibilityTime)
            {
                // se il timer dell'invincibilità è maggiore del limite allora farlo tornare hittable
                isInvicible = false;
                timeSinceHit = 0;
                isHit = false;
            }
            else
            {
                timeSinceHit += Time.deltaTime;
            }
        }
    }

    public bool Hit(int damage, Vector2 knockBack)
    {
        if (IsAlive && !isInvicible && !isSlideInvincible)
        {
            Health -= damage;
            isInvicible = true;
            Debug.Log($"[CHI MI HA COLPITO] {gameObject.name} ha preso {damage} danni!\n{System.Environment.StackTrace}");

            // fai la notify agli altri componenti che è stato colpito e mandalo al contraccolpo
            // il punto interrogativo serve a capire se conosciamo o meno 
            isHit = true;
            damageableHit?.Invoke(damage, knockBack);
            // ricordarsi l'invoke per chiamarlo 
            CharacterEvents.characterDamaged?.Invoke(gameObject, damage);


            return true;
        }
        //impossibile colpire
        return false;
    }

    public bool Heal(int healthRestored)
    {
        if (IsAlive && Health < MaxHealth)
        {
            int maxHeal = Mathf.Max(MaxHealth - Health, 0);
            int actualHeal = Mathf.Min(maxHeal, healthRestored);
            Health += actualHeal;
            // chiamiamo la unity action con l'oggetto , e la vita recuperata
            CharacterEvents.characterHealed?.Invoke(gameObject, actualHeal);
            return true;
        }
        return false;

    }


}