using UnityEngine;
using UnityEngine.Events;

public class VillagerInteract : MonoBehaviour
{
    [Header("Impostazioni Interazione")]
    [SerializeField] private string playerTag = "Player";
    
    [Header("UI Opzionale (es. icona 'Premi E')")]
    [SerializeField] private GameObject interactPrompt;

    [Header("Evento da eseguire quando premi E")]
    public UnityEvent onInteract;

    private bool playerInRange = false;

    void Start()
    {
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    // Ora è pubblico così può chiamarlo PlayerController.OnInteract()
    public void Interact()
    {
        if (!playerInRange) return;

        Debug.Log($"Hai interagito con {transform.parent.name}!");
        onInteract?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerInRange = true;
            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerInRange = false;
            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}