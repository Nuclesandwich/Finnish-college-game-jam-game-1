using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public GameObject bullet;
    public Transform bulletpos;
    public float distance;
    public Transform Player;

    public float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        distance = Vector2.Distance(this.transform.position, Player.position);
        timer += Time.deltaTime;

        if (timer > 2)
        {
            timer = 0;
            Shoot();
        }
    }

    void Shoot()
    {
        if (distance < 10)
        {
            // Instantiate the bullet and keep a reference
            GameObject egg = Instantiate(bullet, bulletpos.position, Quaternion.identity);

            // Set the parent to the shooter (so the bullet can ignore its collider if needed)
            egg.transform.parent = this.transform;
        }
    }
}
