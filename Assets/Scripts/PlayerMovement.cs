using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5.5f;
    public float jumpForce = 8.2f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.18f;
    public float coyoteTime = 0.12f;

    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip jumpSound;
    [Range(0f, 1f)]
    public float jumpVolume = 0.8f;

    private Rigidbody2D rb;
    private Collider2D col;
    private float moveInput;
    private Animator animator;
    private bool isGrounded;
    private float coyoteCounter;
    private bool hasRunningParam;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (groundCheck == null)
        {
            groundCheck = transform.Find("GroundCheck");
        }

        if (animator != null)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "isRunning" && param.type == AnimatorControllerParameterType.Bool)
                {
                    hasRunningParam = true;
                    break;
                }
            }
        }
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        Vector2 checkPosition = GetGroundCheckPosition();
        isGrounded = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (rb != null && Input.GetButtonDown("Jump") && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            coyoteCounter = 0f;
            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound, jumpVolume);
            }
        }

        if (rb != null && Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.55f);
        }

        if (animator != null)
        {
            animator.SetBool("isJumping", !isGrounded);
            if (hasRunningParam)
            {
                animator.SetBool("isRunning", Mathf.Abs(moveInput) > 0.01f);
            }
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    private Vector2 GetGroundCheckPosition()
    {
        if (groundCheck != null) return groundCheck.position;
        if (col != null) return new Vector2(col.bounds.center.x, col.bounds.min.y);
        return transform.position;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Vector2 pos = groundCheck != null
            ? (Vector2)groundCheck.position
            : (col != null ? new Vector2(col.bounds.center.x, col.bounds.min.y) : (Vector2)transform.position);
        Gizmos.DrawWireSphere(pos, groundCheckRadius);
    }
}
