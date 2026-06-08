using UnityEngine;

public class BossMovement : MonoBehaviour
{
    public float speed = 5f;         // Horizontal movement speed
    public float hoverSpeed = 2f;    // How fast it moves up/down
    public float hoverAmount = 0.5f; // How far up/down it goes
    private int direction = 1;       // 1 = right, -1 = left

    private float startY;            // Original Y position

    void Start()
    {
        startY = transform.position.y;
    }

    void Update()
    {
        // Horizontal movement
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        // Vertical hover movement (sine wave)
        float newY = startY + Mathf.Sin(Time.time * hoverSpeed) * hoverAmount;
        transform.position = new Vector2(transform.position.x, newY);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boundary"))
        {
            // Reverse direction
            direction *= -1;

            // Flip the sprite to face the direction of movement (optional)
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
