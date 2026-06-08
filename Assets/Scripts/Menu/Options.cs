using UnityEngine;
using UnityEngine.SceneManagement;

public class Options : MonoBehaviour
{
    public int options = 1;
    public void StartGame()
    {
        SceneManager.LoadScene(options);
    }
}
