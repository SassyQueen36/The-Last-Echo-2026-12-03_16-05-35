using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PortraitIntroEffect : MonoBehaviour
{
    [Header("Riferimenti")]
    public RectTransform portraitRect;   // L'immagine pixel art (figlia di GameCanvas)
    public RectTransform targetSlot;     // L'oggetto vuoto PortraitTarget dentro DialoguePanel
    public Image brokenGlassImage;       // L'overlay BrokenGlassOverlay
    public RectTransform dialoguePanelRect; // Trascina qui DialoguePanel per il contraccolpo

    [Header("Impostazioni Animazione Ritratto")]
    public float startScaleMultiplier = 3.5f;
    public float holdDuration = 0.6f;
    public float moveDuration = 0.7f;
    public Vector2 startOffsetFromCenter = Vector2.zero;

    [Header("Impostazioni Caduta Vetro")]
    public float glassDropDistance = 120f;
    public float glassZoomScale = 1.15f;

    [Header("Impostazioni Impatto e Scintille")]
    public int sparkCount = 18;
    public float sparkMinSpeed = 180f;
    public float sparkMaxSpeed = 420f;
    public float sparkLifetime = 0.45f;
    public float sparkSize = 8f;
    public float sparkGravity = 600f;
    public Color sparkColor = new Color(0.83f, 0.69f, 0.22f, 1f); // #D4AF37
    public float panelShakeDuration = 0.16f;
    public float panelShakeMagnitude = 12f;

    private Vector3 targetScale;
    private RectTransform glassRect;
    private Vector2 glassStartPos;
    private Vector3 glassStartScale;
    private bool glassStateSaved = false;

    private void Awake()
    {
        if (portraitRect == null)
            portraitRect = GetComponent<RectTransform>();

        targetScale = portraitRect.localScale;
        portraitRect.gameObject.SetActive(false);

        if (brokenGlassImage != null)
        {
            glassRect = brokenGlassImage.rectTransform;
            glassStartPos = glassRect.anchoredPosition;
            glassStartScale = glassRect.localScale;
            glassStateSaved = true;
            brokenGlassImage.gameObject.SetActive(false);
        }
    }

    public IEnumerator PlayIntroRoutine()
    {
        if (portraitRect == null || targetSlot == null) yield break;

        Vector3 startPos = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f)
                           + new Vector3(startOffsetFromCenter.x, startOffsetFromCenter.y, 0f);
        Vector3 startScale = targetScale * startScaleMultiplier;
        Vector3 endPos = targetSlot.position;

        portraitRect.position = startPos;
        portraitRect.localScale = startScale;
        portraitRect.gameObject.SetActive(true);

        if (brokenGlassImage != null && glassRect != null)
        {
            if (!glassStateSaved)
            {
                glassStartPos = glassRect.anchoredPosition;
                glassStartScale = glassRect.localScale;
                glassStateSaved = true;
            }

            glassRect.anchoredPosition = glassStartPos;
            glassRect.localScale = glassStartScale;
            SetGlassAlpha(1f);
            brokenGlassImage.gameObject.SetActive(true);
        }

        // Pausa drammatica al centro
        yield return new WaitForSeconds(holdDuration);

        // Movimento verso la cornice + caduta vetro
        float t = 0f;
        while (t < moveDuration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / moveDuration);

            // Ease-in-out / accelera all'impatto per dare peso
            float eased = progress * progress;
            portraitRect.position = Vector3.Lerp(startPos, endPos, eased);
            portraitRect.localScale = Vector3.Lerp(startScale, targetScale, eased);

            if (brokenGlassImage != null && glassRect != null)
            {
                glassRect.anchoredPosition = glassStartPos + new Vector2(0f, -glassDropDistance * eased);
                glassRect.localScale = Vector3.Lerp(glassStartScale, glassStartScale * glassZoomScale, progress);
                SetGlassAlpha(Mathf.Lerp(1f, 0f, progress));
            }

            yield return null;
        }

        portraitRect.position = endPos;
        portraitRect.localScale = targetScale;

        if (brokenGlassImage != null)
        {
            brokenGlassImage.gameObject.SetActive(false);
        }

        // --- IMPATTO PESANTE ---
        SpawnBorderSparks();
        if (dialoguePanelRect != null)
        {
            StartCoroutine(ShakePanelRoutine());
        }
    }

    private void SpawnBorderSparks()
    {
        Transform parent = portraitRect.parent; // GameCanvas
        Vector3 halfSize = Vector3.Scale(targetSlot.rect.size * 0.5f, targetSlot.lossyScale);

        for (int i = 0; i < sparkCount; i++)
        {
            GameObject sparkObj = new GameObject("UISpark", typeof(RectTransform), typeof(Image));
            sparkObj.transform.SetParent(parent, false);
            sparkObj.transform.SetAsLastSibling();

            RectTransform rt = sparkObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(sparkSize, sparkSize);

            // Posiziona la scintilla lungo il bordo di PortraitTarget
            float side = Random.value;
            Vector3 spawnPos = targetSlot.position;
            Vector2 dir = Vector2.zero;

            if (side < 0.25f) // Sopra
            {
                spawnPos += new Vector3(Random.Range(-halfSize.x, halfSize.x), halfSize.y, 0f);
                dir = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(0.4f, 1f)).normalized;
            }
            else if (side < 0.5f) // Sotto
            {
                spawnPos += new Vector3(Random.Range(-halfSize.x, halfSize.x), -halfSize.y, 0f);
                dir = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(-1f, -0.3f)).normalized;
            }
            else if (side < 0.75f) // Sinistra
            {
                spawnPos += new Vector3(-halfSize.x, Random.Range(-halfSize.y, halfSize.y), 0f);
                dir = new Vector2(Random.Range(-1f, -0.4f), Random.Range(-0.5f, 0.8f)).normalized;
            }
            else // Destra
            {
                spawnPos += new Vector3(halfSize.x, Random.Range(-halfSize.y, halfSize.y), 0f);
                dir = new Vector2(Random.Range(0.4f, 1f), Random.Range(-0.5f, 0.8f)).normalized;
            }

            rt.position = spawnPos;

            Image img = sparkObj.GetComponent<Image>();
            // Alterna tra oro e quasi bianco per un effetto più brillante
            img.color = (i % 3 == 0) ? Color.white : sparkColor;
            img.raycastTarget = false;

            float speed = Random.Range(sparkMinSpeed, sparkMaxSpeed);
            StartCoroutine(AnimateSpark(rt, img, dir * speed));
        }
    }

    private IEnumerator AnimateSpark(RectTransform rt, Image img, Vector2 velocity)
    {
        float t = 0f;
        Color startColor = img.color;

        while (t < sparkLifetime)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / sparkLifetime);

            velocity.y -= sparkGravity * Time.deltaTime;
            rt.position += (Vector3)(velocity * Time.deltaTime);

            // Rimpicciolisce e sfuma
            rt.localScale = Vector3.one * Mathf.Lerp(1f, 0f, progress);
            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, progress);
            img.color = c;

            yield return null;
        }

        Destroy(rt.gameObject);
    }

    private IEnumerator ShakePanelRoutine()
    {
        Vector2 originalPos = dialoguePanelRect.anchoredPosition;
        float t = 0f;

        while (t < panelShakeDuration)
        {
            t += Time.deltaTime;
            float strength = Mathf.Lerp(panelShakeMagnitude, 0f, t / panelShakeDuration);
            Vector2 offset = Random.insideUnitCircle * strength;
            dialoguePanelRect.anchoredPosition = originalPos + offset;
            yield return null;
        }

        dialoguePanelRect.anchoredPosition = originalPos;
    }

    public void HidePortrait()
    {
        if (portraitRect != null)
            portraitRect.gameObject.SetActive(false);

        if (brokenGlassImage != null)
            brokenGlassImage.gameObject.SetActive(false);
    }

    private void SetGlassAlpha(float alpha)
    {
        Color c = brokenGlassImage.color;
        c.a = alpha;
        brokenGlassImage.color = c;
    }
}