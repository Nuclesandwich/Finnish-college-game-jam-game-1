using UnityEngine;
using System.Collections;

public class Shooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float bulletSpeed = 10f;

    public bool flameThrower;

    public float waitTime = 0.5f;
    public float bulletLife = 2f;

    public AudioSource ad;
    public AudioClip shootAudio;
    public AudioClip shootFlame;

    private bool canShoot = true;
    void Update()
    {
        if(Input.GetMouseButton(0))
        {
            if (flameThrower == true)
            {
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                rb.linearVelocity = firePoint.up * bulletSpeed;
                ad.PlayOneShot(shootFlame);
                Destroy(bullet, bulletLife);
            }

            else
            {
                if (canShoot)
                {
                    canShoot = false;
                    GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                    Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                    rb.linearVelocity = firePoint.up * bulletSpeed;
                    ad.PlayOneShot(shootAudio);
                    StartCoroutine(BulletCoolDown());
                    Destroy(bullet, bulletLife);
                }

            }
            IEnumerator BulletCoolDown()
            {
                yield return new WaitForSeconds(waitTime);
                canShoot = true;
            }
        }
    }


    public void CollectFlame()
    {
        Debug.Log("CollectFlame() called!");
        flameThrower = true;
        Invoke("TurnOffFlame", 30f);
    }

    public void TurnOffFlame()
    {
        flameThrower = false;
    }
}
