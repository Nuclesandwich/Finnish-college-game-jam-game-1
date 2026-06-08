using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour
{
    public int menu = 0;
    public void StartGame()
    {
        SceneManager.LoadScene(menu);
        Time.timeScale = 1f;
    }
}