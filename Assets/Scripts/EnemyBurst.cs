using UnityEngine;

public class EnemyBurst : MonoBehaviour
{
    public GameObject bullet;
    public Transform bulletpos;
    public float distance;
    public Transform Player;

    public float timer;
    int i = 0;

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
            for (i = 0; i < 3; i++)
            {
            Instantiate(bullet, bulletpos.position, Quaternion.identity);
            }
        }
    }
}
