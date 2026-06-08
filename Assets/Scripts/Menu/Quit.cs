using UnityEngine;

public class Quit : MonoBehaviour
{
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
