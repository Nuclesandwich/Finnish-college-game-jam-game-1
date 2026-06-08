using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Death : MonoBehaviour
{

    private bool isDead;

    public GameObject player;

    public gameManagerScript gameManager;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Player") && !isDead)
        {
            isDead = true;
            Time.timeScale = 0f;
            gameManager.gameOver();
        }
    }
}
