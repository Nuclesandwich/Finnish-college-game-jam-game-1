using UnityEngine;

public class EnemyDie : MonoBehaviour
{
    [Tooltip("The tag that will trigger the enemy destruction")]
    public string tagToCheck = "Bullet";

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(tagToCheck))
        {
            Destroy(gameObject);
        }
    }
}

