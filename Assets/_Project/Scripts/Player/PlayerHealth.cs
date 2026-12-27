using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configurações")]
    public float invincibilityTime = 1.5f;

    private bool isInvincible;
    private Vector3 startPosition;
    private SpriteRenderer sr;

    private void Start()
    {
        startPosition = transform.position;
        sr = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage()
    {
        if (isInvincible) return;

        AudioManager.Instance?.PlaySFX(AudioManager.Instance.hurtClip);
        GameManager.Instance?.LoseLife();

        if (GameManager.Instance != null && GameManager.Instance.Lives > 0)
        {
            Respawn();
            StartCoroutine(InvincibilityRoutine());
        }
    }

    private void Respawn()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasCheckpoint)
            transform.position = GameManager.Instance.CurrentRespawnPoint;
        else
            transform.position = startPosition;
    }

    private System.Collections.IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        for (float i = 0; i < invincibilityTime; i += 0.15f)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.15f);
        }
        if (sr != null) sr.enabled = true;
        isInvincible = false;
    }
}