using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverPanel;
    public Image fadeOverlay; // l'Image di GameOverPanel
    public float targetAlpha = 0.55f; // quanto diventa grigio/scuro (0 = trasparente, 1 = opaco)
    public float fadeDuration = 1.0f; // secondi per sfumare
    public string mainMenuSceneName = "MainMenu"; // nome esatto della scena del menù

    private void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (fadeOverlay != null)
        {
            Color c = fadeOverlay.color;
            c.a = 0f;
            fadeOverlay.color = c;
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (fadeOverlay != null)
        {
            StartCoroutine(FadeToGray());
        }
    }

    private IEnumerator FadeToGray()
    {
        float t = 0f;
        Color c = fadeOverlay.color;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime; // funziona anche con Time.timeScale = 0
            c.a = Mathf.Lerp(0f, targetAlpha, t / fadeDuration);
            fadeOverlay.color = c;
            yield return null;
        }

        c.a = targetAlpha;
        fadeOverlay.color = c;
    }

    // Pulsante 1: per ora ricarica la scena (poi lo colleghiamo ai checkpoint)
    public void RespawnAtCheckpoint()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Pulsante 2: torna al menù
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}