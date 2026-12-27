using UnityEngine;

public class KillZone : MonoBehaviour
{
    [Header("Ponto inicial (caso ainda não tenha pego checkpoint)")]
    public Transform fallbackSpawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance == null) return;

            GameManager.Instance.LoseLife();

            // Se ainda tiver vidas, respawna no checkpoint (ou no início da fase)
            if (GameManager.Instance.Lives > 0)
            {
                Vector3 respawnPos = GameManager.Instance.HasCheckpoint
                    ? GameManager.Instance.CurrentRespawnPoint
                    : (fallbackSpawnPoint != null ? fallbackSpawnPoint.position : Vector3.zero);

                other.transform.position = respawnPos;

                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.linearVelocity = Vector2.zero;
            }
        }
    }
}