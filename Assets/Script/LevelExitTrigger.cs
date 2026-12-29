using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExitTrigger : MonoBehaviour
{
    [Header("Destinazione")]
    public string nextSceneName = "NextLevel";

    [Header("Controllo Boss (opzionale)")]
    public GameObject boss;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("TRIGGER TOCCATO da: " + collision.name + " | Tag: " + collision.tag);

        if (!collision.CompareTag("Player"))
        {
            Debug.Log("Bloccato: il tag non è Player");
            return;
        }

        if (boss != null)
        {
            Damageable bossDmg = boss.GetComponent<Damageable>();
            if (bossDmg == null || bossDmg.IsAlive)
            {
                Debug.Log("Bloccato: il boss è ancora vivo o manca Damageable");
                return;
            }
        }

        Debug.Log("Carico la scena: " + nextSceneName);
        SceneManager.LoadScene(nextSceneName);
    }
}