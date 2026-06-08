using UnityEngine;
using UnityEngine.SceneManagement; // Needed to reload the scene

public class RestartOnFall : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Make sure your player has tag "Player"
        {
            // Reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
