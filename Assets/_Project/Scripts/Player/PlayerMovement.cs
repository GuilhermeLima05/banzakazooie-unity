using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;
    public float climbSpeed = 4f;

    [Header("Verificação de Chão")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Escalada")]
    public LayerMask ladderLayer;
    public float ladderSlideGravity = 0.25f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private float horizontalInput;
    private float verticalInput;
    private bool isGrounded;
    private bool isRunning;
    private bool isClimbing;
    private float defaultGravity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        defaultGravity = rb.gravityScale;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // Virar o sprite para o lado que anda
        if (horizontalInput > 0) sr.flipX = false;
        else if (horizontalInput < 0) sr.flipX = true;

        // Verificar se está no chão
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Pulo (permite pular mesmo se estiver no topo/escada)
        if (Input.GetButtonDown("Jump") && (isGrounded || isClimbing))
        {
            isClimbing = false;
            rb.gravityScale = defaultGravity;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.jumpClip);
        }

        // Atualizar parâmetros do Animator (se já existir)
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            anim.SetBool("IsGrounded", isGrounded);
            anim.SetBool("IsRunning", isRunning && Mathf.Abs(horizontalInput) > 0);
            anim.SetBool("IsClimbing", isClimbing);
        }
    }

    private void FixedUpdate()
    {
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Checar se está encostando em uma escada
        bool touchingLadder = Physics2D.OverlapCircle(transform.position, 0.3f, ladderLayer);

        if (touchingLadder && Mathf.Abs(verticalInput) > 0)
        {
            isClimbing = true;
        }
        else if (!touchingLadder || (Mathf.Abs(verticalInput) == 0 && isClimbing))
        {
            isClimbing = false;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(horizontalInput * currentSpeed, verticalInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = touchingLadder ? ladderSlideGravity : defaultGravity;
            rb.linearVelocity = new Vector2(horizontalInput * currentSpeed, rb.linearVelocity.y);
        }
    }
}