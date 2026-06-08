using UnityEngine;
using UnityEngine.UI;

public class Scaler : MonoBehaviour
{
    public string tagToCheck;
    public PlayerMovement PlayerScale;
    public float scale = 5f;

    private void Start()
    {
        PlayerScale.GetComponent<Transform>();
    }

    private void OnTriggerStay2D(Collider2D PlayerScale)
    {
        if (PlayerScale.gameObject.tag == tagToCheck)
        {
            PlayerScale.transform.localScale *= scale;
        }
    }
}
