using UnityEngine;

public class Ladder : MonoBehaviour
{
    [Header("Configuração do Tronco/Escada")]
    public float climbSpeed = 4f;
    public float jumpForce = 7f;

    private bool playerInRange = false;
    private bool isClimbing = false;
    private Rigidbody2D playerRb;
    private Animator playerAnim;
    private float originalGravity;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            playerRb = other.GetComponent<Rigidbody2D>();
            playerAnim = other.GetComponent<Animator>();

            if (playerRb != null)
                originalGravity = playerRb.gravityScale;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            StopClimbing();
        }
    }

    private void Update()
    {
        // Pular em qualquer altura do tronco (subindo, descendo ou parado)
        if (playerInRange && isClimbing && Input.GetButtonDown("Jump"))
        {
            StopClimbing();
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        if (playerInRange && playerRb != null)
        {
            float verticalInput = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(verticalInput) > 0.1f)
            {
                isClimbing = true;
                playerRb.gravityScale = 0f;
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, verticalInput * climbSpeed);

                if (playerAnim != null)
                    playerAnim.SetBool("IsClimbing", true);
            }
            else if (isClimbing)
            {
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0f);
            }
        }
    }

    private void StopClimbing()
    {
        isClimbing = false;

        if (playerRb != null)
            playerRb.gravityScale = originalGravity;

        if (playerAnim != null)
            playerAnim.SetBool("IsClimbing", false);
    }
}