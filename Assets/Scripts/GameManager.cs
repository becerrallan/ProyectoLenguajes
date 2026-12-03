using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public GameObject winPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winScoreText;

    private int score = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntaje: " + score;
        }
    }

    public void GameOver()
    {
        if (winPanel != null && winPanel.activeSelf) return;

        Time.timeScale = 0f; // pausa el juego
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void WinGame()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (winScoreText != null)
        {
            winScoreText.text = "¡Llegaste a la meta! Puntaje final: " + score;
        }

        Time.timeScale = 0f; // termina el juego al ganar
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Restartgame()
    {
        RestartGame();
    }
}
