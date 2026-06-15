using UnityEngine;

public class Mov_Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private bool enSuelo;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Tooltip("Small tolerance to consider vertical velocity as jump/fall")]
    public float verticalThreshold = 0.1f;
    [Tooltip("Smoothing time for horizontal velocity (smaller = snappier)")]
    public float accelerationTime = 0.08f;

    [Tooltip("Damp time used when updating animator float parameters")]
    public float animationDampTime = 0.12f;

    private float velocityXSmoothing = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");

        // Movimiento horizontal con smoothing para que la física y la animación sean fluidas
        float targetVelocityX = x * speed;
        float newVelocityX = Mathf.SmoothDamp(rb.linearVelocity.x, targetVelocityX, ref velocityXSmoothing, accelerationTime);
        rb.linearVelocity = new Vector2(newVelocityX, rb.linearVelocity.y);

        // Animaciones de movimiento: actualizamos parámetros con damping
        if (animator != null)
        {
            // velocidad (normalizada opcionalmente) — usar valor absoluto para animaciones de correr/idle
            float speedParam = Mathf.Abs(newVelocityX);
            animator.SetFloat("Speed", speedParam, animationDampTime, Time.deltaTime);

            // estado de suelo y velocidad vertical
            animator.SetBool("Grounded", enSuelo);
            float vy = rb.linearVelocity.y;
            animator.SetFloat("VerticalVelocity", vy, animationDampTime, Time.deltaTime);

            // establecer booleans de salto/caída utilizando thresholds
            bool isJump = !enSuelo && vy > verticalThreshold;
            bool isFall = !enSuelo && vy < -verticalThreshold;
            animator.SetBool("Jump", isJump);
            animator.SetBool("Fall", isFall);
        }

        // Voltear sprite según dirección (mejor apariencia al caminar)
        if (spriteRenderer != null)
        {
            if (x < 0f) spriteRenderer.flipX = true;
            else if (x > 0f) spriteRenderer.flipX = false;
        }

        // Salto (usar el Input Manager "Jump" para mayor compatibilidad)
        if (Input.GetButtonDown("Jump") && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // (Los parámetros del animator ya se actualizaron arriba)
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Suelo"))
        {
            enSuelo = true;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Suelo"))
        {
            enSuelo = false;
        }
    }
}
