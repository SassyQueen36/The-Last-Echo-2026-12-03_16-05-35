using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem; // Aggiunto per il New Input System

public class VillagerInteract : MonoBehaviour
{
    [Header("Impostazioni Interazione")]
    [SerializeField] private Key interactKey = Key.E; // Ora usa Key invece di KeyCode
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

    void Update()
    {
        if (playerInRange && Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            Interact();
        }
    }

    private void Interact()
    {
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