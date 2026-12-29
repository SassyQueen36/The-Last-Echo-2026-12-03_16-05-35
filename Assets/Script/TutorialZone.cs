using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialZone : MonoBehaviour
{
    public CanvasGroup promptCanvasGroup;
    public float fadeDuration = 0.25f;
    public Key[] requiredKeys;
    public bool allowLeftMouseButton = false;
    public bool allowRightMouseButton = false;
    public float freezeDuration = 1f;

    public static bool isTutorialFreezeActive = false;
    private static TutorialZone activeZone;

    private bool isTriggered = false;
    private bool isCompleted = false;
    private bool canCheckKeys = false;
    private Coroutine currentFade;

    private void Start()
    {
        if (promptCanvasGroup != null)
        {
            promptCanvasGroup.alpha = 0f;
            promptCanvasGroup.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (DialogueManager.IsDialogueOpen)
        {
            // se il dialogo è aperto
            if (activeZone == this)
            // e se la zon del tutorial non è completa 
            {
                ForceHide(); // forzo la chiusura per lasciare lo spazio al dialogo
                activeZone = null;
            }
            return;
        }

        if (!canCheckKeys || isCompleted) return;

        if (Keyboard.current != null)
        {
            foreach (Key key in requiredKeys)
            {
                if (key != Key.None && Keyboard.current[key].wasPressedThisFrame)
                {
                    CompleteTutorial();
                    return;
                }
            }
        }

        if (Mouse.current != null)
        {
            if (allowLeftMouseButton && Mouse.current.leftButton.wasPressedThisFrame)
            {
                CompleteTutorial();
                return;
            }

            if (allowRightMouseButton && Mouse.current.rightButton.wasPressedThisFrame)
            {
                CompleteTutorial();
                return;
            }
        }
    }

    private void CompleteTutorial()
    {
        isCompleted = true;
        if (activeZone == this)
        {
            activeZone = null;
        }
        StartFade(0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTriggered || isCompleted || DialogueManager.IsDialogueOpen) return;

        if (collision.CompareTag("Player") && promptCanvasGroup != null)
        {
            if (activeZone != null && activeZone != this)
            {
                activeZone.ForceHide();
            }

            activeZone = this;
            isTriggered = true;
            promptCanvasGroup.gameObject.SetActive(true);
            StartFade(1f);
            StartCoroutine(FreezePlayerRoutine(collision.gameObject));
        }
    }

    public static void HideActiveTutorial()
    {
        if (activeZone != null)
        {
            activeZone.ForceHide();
            activeZone = null;
        }
    }

    private void ForceHide()
    {
        isCompleted = true;
        canCheckKeys = false;
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }
        if (promptCanvasGroup != null)
        {
            promptCanvasGroup.alpha = 0f;
            promptCanvasGroup.gameObject.SetActive(false);
        }
    }

    private IEnumerator FreezePlayerRoutine(GameObject player)
    {
        isTutorialFreezeActive = true;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        PlayerInput playerInput = player.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.DeactivateInput();
        }

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        Animator anim = player.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool(AnimationStrings.isMoving, false);
            anim.SetBool(AnimationStrings.canMove, false);
        }

        yield return new WaitForSeconds(freezeDuration);

        if (anim != null)
        {
            anim.SetBool(AnimationStrings.canMove, true);
        }

        if (controller != null)
        {
            controller.enabled = true;
        }

        if (playerInput != null)
        {
            playerInput.ActivateInput();
        }

        isTutorialFreezeActive = false;
        canCheckKeys = true;
    }

    private void StartFade(float targetAlpha)
    {
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }
        currentFade = StartCoroutine(FadeRoutine(targetAlpha));
    }

    private IEnumerator FadeRoutine(float targetAlpha)
    {
        float startAlpha = promptCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            promptCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        promptCanvasGroup.alpha = targetAlpha;

        if (Mathf.Approximately(targetAlpha, 0f))
        {
            promptCanvasGroup.gameObject.SetActive(false);
        }
    }
}