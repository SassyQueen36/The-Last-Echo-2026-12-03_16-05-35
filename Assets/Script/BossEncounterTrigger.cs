using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BossEncounterTrigger : MonoBehaviour
{
    [Header("Riferimenti")]
    public BossController boss;
    public BossHealthBarUI bossHealthBar;
    public GameObject player;

    [Header("Script del Player da bloccare durante il dialogo")]
    public MonoBehaviour[] playerScriptsToDisable;

    [Header("Dialogo")]
    public GameObject dialoguePanel;
    [TextArea(2, 4)]
    public string[] dialogueLines;
    public TMPro.TextMeshProUGUI dialogueText;
    public PortraitIntroEffect portraitIntro;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;
        if (!collision.CompareTag("Player")) return;

        hasTriggered = true;
        if (player == null) player = collision.gameObject;

        StartCoroutine(EncounterSequence());
    }

    private IEnumerator EncounterSequence()
    {
        // 1. Blocca il player in Idle (spegne script + PlayerInput)
        SetPlayerFrozen(true);

        // 2. Dialogo (il boss resta fermo in Idle)
        if (dialogueLines != null && dialogueLines.Length > 0 && dialoguePanel != null && dialogueText != null)
        {
            dialoguePanel.SetActive(true);

            // Fa partire l'animazione del ritratto pixel art
            if (portraitIntro != null)
            {
                yield return StartCoroutine(portraitIntro.PlayIntroRoutine());
            }

            foreach (string line in dialogueLines)
            {
                dialogueText.text = line;
                // Aspetta un frame per non saltare subito la frase
                yield return null;
                yield return new WaitUntil(() => IsAdvancePressed());
            }

            dialoguePanel.SetActive(false);

            // Nasconde il ritratto a fine dialogo
            if (portraitIntro != null)
            {
                portraitIntro.HidePortrait();
            }
        }

        // 3. Appare la barra stile Dark Souls e si carica
        if (bossHealthBar != null && boss != null)
        {
            Damageable bossDmg = boss.GetComponent<Damageable>();
            int maxHp = bossDmg != null ? bossDmg.MaxHealth : 100;
            yield return StartCoroutine(bossHealthBar.ShowAndFillRoutine(maxHp));
        }

        // 4. Restituisce i controlli al player e fa partire il boss
        SetPlayerFrozen(false);

        if (boss != null)
        {
            boss.StartFight();
        }
    }

    private bool IsAdvancePressed()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame ||
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                return true;
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void SetPlayerFrozen(bool frozen)
    {
        if (player == null) return;

        // 1. Spegne/riaccende gli script trascinati nell'Inspector
        foreach (MonoBehaviour script in playerScriptsToDisable)
        {
            if (script != null) script.enabled = !frozen;
        }

        // 2. Spegne/riaccende direttamente il componente PlayerInput (gli eventi)
        PlayerInput pInput = player.GetComponent<PlayerInput>();
        if (pInput != null)
        {
            pInput.enabled = !frozen;
        }

        // 3. Ferma la velocità e l'animazione del Player
        Rigidbody2D pRb = player.GetComponent<Rigidbody2D>();
        if (pRb != null && frozen)
        {
            pRb.linearVelocity = Vector2.zero;
        }

        Animator pAnim = player.GetComponent<Animator>();
        if (pAnim != null && frozen)
        {
            pAnim.SetBool("isMoving", false);
        }
    }
}