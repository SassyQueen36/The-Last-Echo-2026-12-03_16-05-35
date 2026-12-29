using UnityEngine;


public class SignpostInteractable : MonoBehaviour
{
    [Header("Contenuto del cartello")]
    public string signTitle = "Cartello"; 
    public Sprite signPortrait; 

    [TextArea(2, 5)]
    public string[] lines;

    [Header("UI / Feedback")]
    public GameObject interactIcon; 

    [Header("Riferimenti")]
    public DialogueManager dialogueManager;

    private bool playerInRange = false;

    void Start()
    {
        if (interactIcon != null)
            interactIcon.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (dialogueManager == null) return;

            // Se il dialogo è già aperto, premi E per andare alla frase successiva
            if (dialogueManager.IsDialogueActive)
            {
                dialogueManager.DisplayNextSentence();
            }
            else
            {
                // Altrimenti avvia il dialogo passando i 3 parametri richiesti
                dialogueManager.StartDialogue(signTitle, signPortrait, lines);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (interactIcon != null)
                interactIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactIcon != null)
                interactIcon.SetActive(false);
        }
    }
}