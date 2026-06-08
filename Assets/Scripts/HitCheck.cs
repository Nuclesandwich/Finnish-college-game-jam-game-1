using UnityEngine;
using UnityEngine.UI;

public class HitCheck : MonoBehaviour
{
    public string tagToCheck;
    public PlayerMovement playerMovement;

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == tagToCheck)
        {
            playerMovement.KillPlayer();
        }
    }
}