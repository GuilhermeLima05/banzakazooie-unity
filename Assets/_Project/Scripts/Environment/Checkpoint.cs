using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!activated && other.CompareTag("Player"))
        {
            activated = true;
            GameManager.Instance?.SetCheckpoint(transform.position);
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.checkpointClip);

            // Muda a cor para indicar visualmente que foi ativado (pode remover depois se usar animação/sprite)
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = Color.green;
        }
    }
}