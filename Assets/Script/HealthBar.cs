using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Riferimenti UI")]
    public Image fillImage;       // l'oggetto Fill
    public TMP_Text healthText;   //  Text (TMP)

    [Header("Target")]
    public Damageable playerDamageable; // il Player

    private void Awake()
    {
        
        if (playerDamageable == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerDamageable = player.GetComponent<Damageable>();
            }
        }
    }

    private void OnEnable()
    {
        
        CharacterEvents.characterDamaged += OnHealthChanged;
        CharacterEvents.characterHealed += OnHealthChanged;
    }

    private void OnDisable()
    {
        // Si disiscrive per evitare errori quando l'oggetto viene distrutto
        CharacterEvents.characterDamaged -= OnHealthChanged;
        CharacterEvents.characterHealed -= OnHealthChanged;
    }

    private void Start()
    {
        // Inizializzazione della  barra all'avvio del gioco
        if (playerDamageable != null)
        {
            UpdateHealthBar(playerDamageable.Health, playerDamageable.MaxHealth);
        }
    }

    private void OnHealthChanged(GameObject target, int amount)
    {
        // Aggiorna la barra quando il player danno/cura
        if (playerDamageable != null && target == playerDamageable.gameObject)
        {
            UpdateHealthBar(playerDamageable.Health, playerDamageable.MaxHealth);
        }
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        // Evita di mostrare valori negativi nel testo 
        int clampedHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (fillImage != null)
        {
            fillImage.fillAmount = maxHealth > 0 ? (float)clampedHealth / maxHealth : 0f;
        }

        if (healthText != null)
        {
            healthText.text = $"{clampedHealth} / {maxHealth}";
        }
    }
}