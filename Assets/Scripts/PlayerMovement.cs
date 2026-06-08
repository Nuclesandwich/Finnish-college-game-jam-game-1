using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Jump Settings")]
    public int maxJumps = 2;     // Allow double jump
    private int jumpCount = 0;   // Tracks jumps used

    public Transform playerModel;
    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Get left/right input
        moveInput = Input.GetAxisRaw("Horizontal");

        // Jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log($"Space pressed | isGrounded: {isGrounded} | JumpCount: {jumpCount}");

            // Allow jump if grounded OR still has jumps remaining
            if (isGrounded || jumpCount < maxJumps)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                anim.SetTrigger("jump");

                jumpCount++;
                Debug.Log($"Jump applied! JumpCount now: {jumpCount}");
            }
            else
            {
                Debug.Log("Cannot jump: no jumps left");
            }
        }

        // Movement direction relative to facing direction
        float relativeMove = moveInput * playerModel.localScale.x;

        // Update animation state
        anim.SetFloat("moveX", relativeMove);
        anim.SetBool("isRunning", moveInput != 0);
        anim.SetBool("isGrounded", isGrounded);
    }

    void FixedUpdate()
    {
        float xVelocity = moveInput * moveSpeed;

        if (!isGrounded)
            xVelocity *= 0.7f;

        // Only set horizontal velocity
        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);

        // Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Reset jump count when grounded
        if (isGrounded)
            jumpCount = 0;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    public void KillPlayer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}



