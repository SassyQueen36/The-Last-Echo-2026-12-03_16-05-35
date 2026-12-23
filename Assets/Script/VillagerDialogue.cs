using UnityEngine;

public class VillagerDialogue : MonoBehaviour
{
    [Header("Dati Villager")]
    [SerializeField] private string villagerName = "Re Gatto";
    [SerializeField] private Sprite portrait;

    [TextArea(2, 5)]
    [SerializeField] private string[] dialogueLines;

    [Header("Riferimento Manager")]
    [SerializeField] private DialogueManager dialogueManager;

    public void TriggerDialogue()
    {
        if (dialogueManager == null) return;

        if (!dialogueManager.IsDialogueActive)
        {
            dialogueManager.StartDialogue(villagerName, portrait, dialogueLines);
        }
        else
        {
            dialogueManager.DisplayNextSentence();
        }
    }
}