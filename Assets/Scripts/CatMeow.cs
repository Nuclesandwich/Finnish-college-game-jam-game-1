using UnityEngine;

public class CatMeow : MonoBehaviour
{
    public AudioClip[] meowSounds;   // Assign multiple meow clips in Inspector
    public AudioSource audioSource;  // Drag cat’s AudioSource here

    public string playerTag = "Player";  // Player must have this tag

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            PlayRandomMeow();
        }
    }

    void PlayRandomMeow()
    {
        if (meowSounds.Length == 0) return;

        int randomIndex = Random.Range(0, meowSounds.Length);
        audioSource.PlayOneShot(meowSounds[randomIndex]);
    }
}
