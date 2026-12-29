using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("Riferimenti UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button closeButton;
    // effetto machcina da scrivere sul testo
    [SerializeField] private float typingSpeed = 0.03f; 
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string currentSentence = "";

    private Queue<string> sentences = new Queue<string>(); // creo una coda per i messaggi
    public bool IsDialogueActive { get; private set; } = false;
    public static bool IsDialogueOpen { get; private set; } = false;

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false); // se il pannello di dialogo è attivo, lo disattivo all'inizio

        // funzione dei bottoni 
        if (nextButton != null)
            nextButton.onClick.AddListener(DisplayNextSentence);

        if (closeButton != null)
            closeButton.onClick.AddListener(EndDialogue);
    }

    public void StartDialogue(string speakerName, Sprite speakerPortrait, string[] dialogueLines)
    {
        IsDialogueActive = true;
        dialoguePanel.SetActive(true);
        nameText.text = speakerName;
        IsDialogueOpen = true;
        isTyping = false;

        // Time.timeScale = 0f; // serve per metter in pausa il gioco quado apro un dialogo

        if (portraitImage != null)
        {
            if (speakerPortrait != null)
            {   
                // qua aggiungo l'immagine di ch ista parlando
                portraitImage.gameObject.SetActive(true);
                portraitImage.sprite = speakerPortrait;
            }
            else
            {   // se non c'è nessuna immagine, la disattivo
                portraitImage.gameObject.SetActive(false);
            }
        }

        sentences.Clear();
        foreach (string line in dialogueLines)
        {
            sentences.Enqueue(line);
        }

        DisplayNextSentence(); // mostro la prima frase del dialogo
    }

    public void DisplayNextSentence()
    {
        // Se sta ancora scrivendo, completa subito la frase corrente
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }

        // Altrimenti passa alla prossima (o resta fermo sull'ultima)
        if (sentences.Count == 0)
        {
            return;
        }

        string sentence = sentences.Dequeue();

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeSentence(sentence));
    }

    public void EndDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        isTyping = false;
        IsDialogueActive = false;
        dialoguePanel.SetActive(false);
        IsDialogueOpen = false;
        // Time.timeScale = 1f;
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        currentSentence = sentence;
        dialogueText.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
    }
}