using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;    // Drag your player GameObject here in the inspector
    public float moveSpeed = 3f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            // Direction from enemy to player
            Vector2 direction = (player.position - transform.position).normalized;

            // Move enemy
            rb.linearVelocity = direction * moveSpeed;

            // Rotate enemy to face player
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rb.rotation = angle;  // works for top-down view
        }
    }
}
