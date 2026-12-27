using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Configurações")]
    public int points = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.AddScore(points);
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.collectClip);
            Destroy(gameObject);
        }
    }
}