using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.15f;

    private Rigidbody2D rb;
    private Collider2D col;
    private float moveInput;
    private Animator animator;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();

        if (groundCheck == null)
        {
            groundCheck = transform.Find("GroundCheck");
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

        if (rb != null && Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (animator != null)
        {
            animator.SetBool("isJumping", !isGrounded);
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