using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 2f;
    public float patrolDistance = 3f;
    public bool startMovingRight = true; // Marque em um, desmarque no outro

    [Header("Combate")]
    public int damage = 1;
    public int scoreValue = 20;

    private Vector3 startPos;
    private int direction; // 1 = direita, -1 = esquerda
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        startPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();

        direction = startMovingRight ? 1 : -1;
        if (spriteRenderer != null) spriteRenderer.flipX = !startMovingRight;
    }

    private void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        if (transform.position.x >= startPos.x + patrolDistance)
        {
            direction = -1;
            if (spriteRenderer != null) spriteRenderer.flipX = true;
        }
        else if (transform.position.x <= startPos.x - patrolDistance)
        {
            direction = 1;
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Se o Player cair por cima do inimigo, derrota o inimigo
            if (collision.contacts[0].normal.y < -0.5f)
            {
                AudioManager.Instance?.PlaySFX(AudioManager.Instance.enemyDefeatClip);
                GameManager.Instance?.AddScore(scoreValue);
                Destroy(gameObject);
            }
            else
            {
                // Se encostar de lado, dá dano no Player
                collision.gameObject.GetComponent<PlayerHealth>()?.TakeDamage();
            }
        }
    }
}