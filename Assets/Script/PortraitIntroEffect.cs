using System.Collections;
using UnityEngine;

public class PortraitIntroEffect : MonoBehaviour
{
    [Header("Riferimenti")]
    public RectTransform portraitRect;   // L'immagine pixel art (figlia di GameCanvas)
    public RectTransform targetSlot;     // L'oggetto vuoto PortraitTarget dentro DialoguePanel

    [Header("Impostazioni Animazione")]
    public float startScaleMultiplier = 3.5f;
    public float holdDuration = 0.6f;
    public float moveDuration = 0.7f;
    public Vector2 startOffsetFromCenter = Vector2.zero;

    private Vector3 targetScale;

    private void Awake()
    {
        if (portraitRect == null)
            portraitRect = GetComponent<RectTransform>();

        targetScale = portraitRect.localScale;
        portraitRect.gameObject.SetActive(false);
    }

    public IEnumerator PlayIntroRoutine()
    {
        if (portraitRect == null || targetSlot == null) yield break;

        // 1. Parte grande al centro dello schermo
        Vector3 startPos = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f)
                           + new Vector3(startOffsetFromCenter.x, startOffsetFromCenter.y, 0f);
        Vector3 startScale = targetScale * startScaleMultiplier;

        // 2. Legge al volo la posizione ESATTA della cornice sullo schermo
        Vector3 endPos = targetSlot.position;

        portraitRect.position = startPos;
        portraitRect.localScale = startScale;
        portraitRect.gameObject.SetActive(true);

        yield return new WaitForSeconds(holdDuration);

        float t = 0f;
        while (t < moveDuration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / moveDuration);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);

            portraitRect.position = Vector3.Lerp(startPos, endPos, eased);
            portraitRect.localScale = Vector3.Lerp(startScale, targetScale, eased);
            yield return null;
        }

        portraitRect.position = endPos;
        portraitRect.localScale = targetScale;
    }

    public void HidePortrait()
    {
        if (portraitRect != null)
            portraitRect.gameObject.SetActive(false);
    }
}