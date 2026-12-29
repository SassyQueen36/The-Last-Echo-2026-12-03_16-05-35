using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "GamePlayScene";
    [SerializeField] private GameObject loadingScreenPanel; // pannello nero/grafica di caricamento
    [SerializeField] private float minLoadingTime = 1.5f;   // tempo minimo così si vede un po' l'animazione anche se carica subito

    private bool isLoading = false; // evita che scatti due volte se il player ci ripassa sopra

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isLoading) return;

        if (collision.CompareTag("Player"))
        {
            isLoading = true;
            StartCoroutine(LoadSceneAsync());
        }
    }

    private IEnumerator LoadSceneAsync()
    {
        // chiude subito eventuale prompt tutorial ancora aperto
        TutorialZone.HideActiveTutorial();

        // ferma completamente il tempo di gioco (player, nemici, fisica, proiettili)
        Time.timeScale = 0f;

        // accende la schermata di caricamento se l'abbiamo collegata
        if (loadingScreenPanel != null)
        {
            loadingScreenPanel.SetActive(true);
        }

        // inizia a caricare la scena in background
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false; // aspetta a cambiare scena finché non decidiamo noi

        float timer = 0f;

        // rimane qui finché Unity non ha caricato almeno al 90% e non è passato il tempo minimo
        while (operation.progress < 0.9f || timer < minLoadingTime)
        {
            timer += Time.unscaledDeltaTime; // usa unscaled così funziona anche se timeScale fosse 0
            yield return null;
        }

        // sblocca il tempo prima di entrare nella nuova scena
        Time.timeScale = 1f;

        // via libera, entra nella nuova scena
        operation.allowSceneActivation = true;
    }
}