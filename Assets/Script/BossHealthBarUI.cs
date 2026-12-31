using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : MonoBehaviour
{
    [Header("Riferimenti UI")]
    public CanvasGroup canvasGroup;
    public Slider healthSlider;
    public Image damageDelayFill; // <--- AGGIUNTO: la barra oro sotto il rosso
    public TextMeshProUGUI bossNameText;

    [Header("Impostazioni")]
    public string bossName = "RE GATTO";
    public float fadeDuration = 0.5f;
    public float fillDuration = 1.2f;

    [Header("Feel Elden Ring")]
    public float delayBeforeDrop = 0.45f; // <--- AGGIUNTO: pausa prima che scenda la barra oro
    public float dropSpeed = 0.55f;       // <--- AGGIUNTO: velocità discesa barra oro

    private int maxHealth;
    private float targetFill = 1f;
    private float delayTimer = 0f;
    private int lastKnownHp = -1;
    private bool isFilling = false;

    private void Awake()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (isFilling || damageDelayFill == null) return;

        if (damageDelayFill.fillAmount > targetFill)
        {
            if (delayTimer > 0f)
            {
                delayTimer -= Time.deltaTime;
            }
            else
            {
                damageDelayFill.fillAmount = Mathf.MoveTowards(
                    damageDelayFill.fillAmount,
                    targetFill,
                    dropSpeed * Time.deltaTime
                );
            }
        }
        else
        {
            damageDelayFill.fillAmount = targetFill;
        }
    }

    public IEnumerator ShowAndFillRoutine(int maxHp)
    {
        isFilling = true;
        maxHealth = maxHp;
        lastKnownHp = maxHp;

        if (bossNameText != null)
            bossNameText.text = bossName;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHp;
            healthSlider.value = 0f;
        }

        if (damageDelayFill != null)
            damageDelayFill.fillAmount = 0f;

        if (canvasGroup != null)
        {
            canvasGroup.gameObject.SetActive(true);
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                canvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        float fillTimer = 0f;
        while (fillTimer < fillDuration)
        {
            fillTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(fillTimer / fillDuration);

            if (healthSlider != null)
            {
                healthSlider.value = Mathf.Lerp(0f, maxHp, progress);
            }

            if (damageDelayFill != null)
            {
                damageDelayFill.fillAmount = progress;
            }

            yield return null;
        }

        if (healthSlider != null)
            healthSlider.value = maxHp;

        targetFill = 1f;
        if (damageDelayFill != null)
            damageDelayFill.fillAmount = 1f;

        isFilling = false;
    }

    public void SetHealth(int currentHp)
    {
        int clampedHp = Mathf.Clamp(currentHp, 0, maxHealth);
        targetFill = maxHealth > 0 ? (float)clampedHp / maxHealth : 0f;

        if (lastKnownHp < 0)
        {
            lastKnownHp = clampedHp;
            if (damageDelayFill != null)
                damageDelayFill.fillAmount = targetFill;
        }
        else if (clampedHp < lastKnownHp)
        {
            delayTimer = delayBeforeDrop;
            lastKnownHp = clampedHp;
        }
        else if (clampedHp > lastKnownHp)
        {
            lastKnownHp = clampedHp;
            if (damageDelayFill != null)
                damageDelayFill.fillAmount = targetFill;
        }

        if (healthSlider != null)
        {
            healthSlider.value = clampedHp;
        }
    }

    public void HideBar()
    {
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        if (canvasGroup == null) yield break;

        float t = 0f;
        float startAlpha = canvasGroup.alpha;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(false);
    }
}