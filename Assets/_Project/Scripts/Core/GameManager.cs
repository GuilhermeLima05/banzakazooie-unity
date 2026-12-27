using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configurações")]
    public int startingLives = 3;

    public int Score { get; private set; }
    public int Coins { get; private set; }
    public int Lives { get; private set; }

    public Vector3 CurrentRespawnPoint { get; private set; }
    public bool HasCheckpoint { get; private set; }

    public event Action OnStatsChanged;
    public event Action OnGameOver;
    public event Action OnLevelWin;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Lives = startingLives;
    }

    public void AddScore(int amount)
    {
        Score += amount;
        OnStatsChanged?.Invoke();
    }

    public void AddCoin(int value = 10)
    {
        Coins++;
        Score += value;
        OnStatsChanged?.Invoke();
    }

    public void LoseLife()
    {
        Lives--;
        OnStatsChanged?.Invoke();

        if (Lives <= 0)
        {
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.gameOverClip);
            Time.timeScale = 0f;
            OnGameOver?.Invoke();
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        CurrentRespawnPoint = position;
        HasCheckpoint = true;
        Lives = startingLives; // Reseta as vidas para 3 ao pegar o checkpoint
        OnStatsChanged?.Invoke();
    }

    public void WinLevel(string nextSceneName)
    {
        AudioManager.Instance?.PlaySFX(AudioManager.Instance.levelWinClip);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Time.timeScale = 0f;
            OnLevelWin?.Invoke();
        }
        else
        {
            HasCheckpoint = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Lives = startingLives;
        Score = 0;
        Coins = 0;
        HasCheckpoint = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}