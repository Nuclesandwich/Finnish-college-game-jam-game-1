using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetOnTrigger : MonoBehaviour
{
    [SerializeField] private string sceneToLoad; // You can set this in the Inspector
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
