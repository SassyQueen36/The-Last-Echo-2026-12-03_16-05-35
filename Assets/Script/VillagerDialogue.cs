using UnityEngine;

public class VillagerDialogue : MonoBehaviour
{
    [Header("Dati Villager")]
    [SerializeField] private string villagerName = "Re Gatto";
    [SerializeField] private Sprite portrait;
    
    [TextArea(2, 5)]
    [SerializeField] private string[] dialogueLines;

    [Header("Blocco Passaggio")]
    [SerializeField] private bool requiredEnemiesDead = false;
    [SerializeField] private string enemyTag = "Enemy";

    [TextArea(2, 5)]
    [SerializeField] private string[] blockedDialogueLines;
    [SerializeField] private GameObject passaggeBarrier;

    [Header("Riferimento Manager")]
    [SerializeField] private DialogueManager dialogueManager;

    private void Start()
    {
        // se il blocco all'avvio del gioco è attivo, devo assicurarmi che la barriera sia chiusa
        if(requiredEnemiesDead && passaggeBarrier != null)
        {
            passaggeBarrier.SetActive(true);
        }
    }

    public void TriggerDialogue()
    {
        if (dialogueManager == null) return;

        if (!dialogueManager.IsDialogueActive)
        {   
            string[] linesToUse = dialogueLines; // creo un'array di frasi da scegliere 
            if (requiredEnemiesDead)
            {
                // controllo il bool dei nemici e trovo l'oggetto ad esso collegato con il tag proprio
                int enemiesLeft = GameObject.FindGameObjectsWithTag(enemyTag).Length;

                // e controllo quanti nemici ci sono, se sono più di 0, allora il passaggio deve rimanere bloccato
                if(enemiesLeft > 0)
                {
                    linesToUse = blockedDialogueLines;
                    if(passaggeBarrier != null) passaggeBarrier.SetActive(true);
                }
                else
                {
                    // altriemnti vuol dire che tutti i nemici sono stati socnfitti e posso far passare il player
                    if(passaggeBarrier != null) passaggeBarrier.SetActive(false); // disattivo la barriera mostranodi il messaggio adatto
                }
            }
            dialogueManager.StartDialogue(villagerName, portrait, linesToUse);
        }
        else
        {
            dialogueManager.DisplayNextSentence();
        }
    }
}