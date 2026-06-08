using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Controller : MonoBehaviour
{
    public float speed = 1.0f;
    public float jumpForce = 7f;
    public BoxCollider2D boxCollider2D;

    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");
        float jump = Input.GetAxis("Jump");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        if (Input.GetAxis("Vertical") > 0 && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }
    }

    private bool IsGrounded()
    {
        float extraHighText = 0.01f;
        RaycastHit2D raycastHit = Physics2D.Raycast(boxCollider2D.bounds.center, Vector2.down, boxCollider2D.bounds.extents.y + extraHighText);
        Color raycolor;
        if (raycastHit.collider != null)
        {
            raycolor = Color.white;
        }
        else
        {
            raycolor = Color.red;
        }
        Debug.DrawRay(boxCollider2D.bounds.center, Vector2.down * (boxCollider2D.bounds.extents.y + extraHighText));
        Debug.Log(raycastHit.collider);
        return raycastHit.collider != null;
    }

        public void KillPlayer()
        {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
}
