using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    [Header("Nome exato da próxima cena (ex: Level_02)")]
    [Tooltip("Deixe vazio se for a última fase do jogo.")]
    public string nextSceneName;

    [Header("Painel de Vitória (apenas na última fase)")]
    public GameObject victoryPanel;

    private bool finished = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!finished && other.CompareTag("Player"))
        {
            finished = true;

            if (!string.IsNullOrEmpty(nextSceneName))
            {
                GameManager.Instance?.WinLevel(nextSceneName);
            }
            else if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }
}