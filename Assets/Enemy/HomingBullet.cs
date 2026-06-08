using UnityEngine;

public class HomingBullet : MonoBehaviour
{
    public float speed = 5f;
    private Transform target;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            target = playerObj.transform;

        // Ignore collision with shooter
        // Assumes the shooter sets itself as parent or passes a reference
        Collider2D shooterCollider = transform.parent.GetComponent<Collider2D>();
        if (shooterCollider != null)
        {
            Physics2D.IgnoreCollision(shooterCollider, GetComponent<Collider2D>());
        }

        // Optional: destroy bullet after 5 seconds
        Destroy(gameObject, 5f);
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector2 direction = (Vector2)(target.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.rotation = angle;
    }
}


