using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : MonoBehaviour
{
    [Header("Riferimenti UI")]
    public CanvasGroup canvasGroup;
    public Slider healthSlider;
    public TextMeshProUGUI bossNameText;

    [Header("Impostazioni")]
    public string bossName = "RE GATTO";
    public float fadeDuration = 0.5f;
    public float fillDuration = 1.2f;

    private int maxHealth;

    private void Awake()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(false);
        }
    }

    public IEnumerator ShowAndFillRoutine(int maxHp)
    {
        maxHealth = maxHp;

        if (bossNameText != null)
            bossNameText.text = bossName;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHp;
            healthSlider.value = 0f;
        }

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
            if (healthSlider != null)
            {
                healthSlider.value = Mathf.Lerp(0f, maxHp, fillTimer / fillDuration);
            }
            yield return null;
        }

        if (healthSlider != null)
            healthSlider.value = maxHp;
    }

    public void SetHealth(int currentHp)
    {
        if (healthSlider != null)
        {
            healthSlider.value = Mathf.Clamp(currentHp, 0, maxHealth);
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