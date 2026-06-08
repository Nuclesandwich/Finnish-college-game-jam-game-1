using UnityEngine;

public class MusicDucker : MonoBehaviour
{
    public AudioSource musicSource;     // Reference to MusicPlayer AudioSource
    public float quietVolume = 0.2f;    // How quiet music becomes
    public float normalVolume = 1f;     // Normal music volume

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            musicSource.volume = quietVolume;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            musicSource.volume = normalVolume;
        }
    }
}
