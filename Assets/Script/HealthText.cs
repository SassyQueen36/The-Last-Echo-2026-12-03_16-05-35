using System;
using TMPro;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    // pixel al secondo con cui il testo sale verso l'alto
    public Vector3 movespeed = new Vector3(0, 75, 0);

    // il tempo in cui il testo sparisce 
    public float TimeToFade = 1f;


    TextMeshProUGUI textMeshPro;
    private float timeElapsed = 0f;

     RectTransform textTransform;
    private Color startColor;

    public void Awake()
    {
        textTransform = GetComponent<RectTransform>();
        textMeshPro = GetComponent<TextMeshProUGUI>();
        startColor = textMeshPro.color;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textTransform.position += movespeed * Time.deltaTime;
        timeElapsed += Time.deltaTime;

        // se è minore del tempo di scomparsa allora aggiustiamo il colore 

        if (timeElapsed < TimeToFade)
        {
            float fadeAlpha= startColor.a * (1 - timeElapsed / TimeToFade);
            textMeshPro.color = new Color(startColor.r, startColor.g, startColor.b, fadeAlpha);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }
}
