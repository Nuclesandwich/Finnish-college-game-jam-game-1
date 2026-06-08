using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 10;
    public float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime); // Prevents leftover bullets
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Health boss = collision.GetComponent<Health>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
