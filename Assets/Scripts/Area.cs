using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using System.Linq;
using System.Collections;
using UnityEngine.VFX;

public class Area : MonoBehaviour
{
    public string tagToCheck;

    public GameObject explosionFX;

    public UnityEvent explosionEvent;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == tagToCheck)
        {
            explosionEvent.Invoke();
            Instantiate(explosionFX,transform.position,Quaternion.identity);
            StartCoroutine(RestartTheScene());
        }
    }

    IEnumerator RestartTheScene()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
