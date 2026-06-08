using UnityEngine;
using UnityEngine.SceneManagement;

public class Start : MonoBehaviour
{
    public int game = 2;
    public void StartGame()
    {
        SceneManager.LoadScene(game);
        Time.timeScale = 1f;
    }
}
