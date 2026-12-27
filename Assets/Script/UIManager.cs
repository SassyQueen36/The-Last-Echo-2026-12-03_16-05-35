using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject damageTextPrefab;
    public GameObject healthTextPrefab;

    public Canvas gameCanvas;
    public GameObject arrowTextPrefab;

    public void Awake()
    {
        if (gameCanvas == null)
        {
            GameObject gc = GameObject.Find("GameCanvas");
            if (gc != null)
            {
                gameCanvas = gc.GetComponent<Canvas>();
            }
        }
    }

    public void CharacterTookDamage(GameObject character, int damageReceive)
    {
        // creare il testo in cui il personaggio prende il danno ( con world to screen point si prende la posizione del player e la si trasfroma 
        // in un punto nello schermo ( in una posizione canvas)
        Vector3 spawnPos = Camera.main.WorldToScreenPoint(character.transform.position);
        // per impostare il testo 
        TMP_Text tmp_text = Instantiate(damageTextPrefab, spawnPos, Quaternion.identity, gameCanvas.transform).GetComponent<TMP_Text>();

        tmp_text.text = damageReceive.ToString();
    }

    private void OnEnable()
    {
        CharacterEvents.characterDamaged += CharacterTookDamage;
        CharacterEvents.characterHealed += CharacterHealed;
        CharacterEvents.arrowsPickedUp += CharacterPickedUpArrows;
    }

    private void OnDisable()
    {
        CharacterEvents.characterDamaged -= CharacterTookDamage;
        CharacterEvents.characterHealed -= CharacterHealed;
        CharacterEvents.arrowsPickedUp -= CharacterPickedUpArrows;
    }

    public void CharacterHealed(GameObject character, int healthRestored)
    {
        // creare il testo in cui il personaggio prende la vita ( con world to screen point si prende la posizione del player e la si trasfroma 
        // in un punto nello schermo ( in una posizione canvas)
        Vector3 spawnPos = Camera.main.WorldToScreenPoint(character.transform.position);
        // per impostare il testo 
        TMP_Text tmp_text = Instantiate(healthTextPrefab, spawnPos, Quaternion.identity, gameCanvas.transform).GetComponent<TMP_Text>();

        tmp_text.text = healthRestored.ToString();
    }

    public void CharacterPickedUpArrows(GameObject character, int arrowsAdded)
    {
        Vector3 spawnPos = Camera.main.WorldToScreenPoint(character.transform.position);
        TMP_Text tmp_text = Instantiate(arrowTextPrefab, spawnPos, Quaternion.identity, gameCanvas.transform).GetComponent<TMP_Text>();

        tmp_text.text = $"+{arrowsAdded}";
    }
}