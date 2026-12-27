using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Textos da UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI levelText;

    [Header("Painel de Game Over (opcional por enquanto)")]
    public GameObject gameOverPanel;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver += ShowGameOver;
        }

        if (levelText != null)
        {
            int currentLevel = SceneManager.GetActiveScene().buildIndex + 1;
            levelText.text = "Fase " + currentLevel;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver -= ShowGameOver;
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            if (scoreText != null)
                scoreText.text = "Pontos: " + GameManager.Instance.Score;

            if (livesText != null)
                livesText.text = "Vidas: " + GameManager.Instance.Lives;
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        GameManager.Instance?.RestartLevel();
    }
}