using UnityEngine;
using UnityEngine.SceneManagement;  // Needed for scene loading
using System.Collections;
using Kino;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Death Effect")]
    public GameObject blackHolePrefab;   // Assign your black hole prefab
    public string creditsSceneName = "Credits"; // Name of your credits scene
    public float delayBeforeCredits = 5f; // Seconds to wait before loading credits
    public BossMovement Wooble;           // Reference to your BossMovement script
    public AnalogGlitch glitch;

    [Header("Audio")]
    public AudioSource bossAudioSource;   // Assign in Inspector
    public AudioClip damageSound;         // Sound to play every 20 HP lost

    private bool isDead = false;
    private int nextSoundThreshold;       // Keeps track of when to play the next sound

    void Start()
    {
        currentHealth = maxHealth;
        nextSoundThreshold = maxHealth - 20; // First sound at 20 HP lost
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("Boss took " + damage + " damage. Remaining HP: " + currentHealth);

        // ✅ Increase the wobble hoverAmount slightly each hit
        if (Wooble != null)
        {
            Wooble.hoverAmount += 0.05f;
            Wooble.hoverSpeed += 0.05f;
            glitch.verticalJump += 0.0005f;
        }

        // ✅ Play sound every 20 HP lost
        if (currentHealth <= nextSoundThreshold && currentHealth > 0)
        {
            PlayDamageSound();
            nextSoundThreshold -= 20; // Set next threshold (e.g., 80 → 60 → 40 → 20)
            glitch.colorDrift += 0.01f;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void PlayDamageSound()
    {
        if (bossAudioSource != null && damageSound != null)
        {
            bossAudioSource.PlayOneShot(damageSound);
        }
        else
        {
            Debug.LogWarning("Missing AudioSource or damageSound on Boss!");
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Boss defeated!");

        if (Wooble != null)
        {
            Wooble.enabled = false;
        }

        // Spawn black hole
        if (blackHolePrefab != null)
        {
            Instantiate(blackHolePrefab, transform.position, Quaternion.identity);
        }

        // Destroy boss GameObject
        Destroy(gameObject);

        // Wait before loading credits
        StartCoroutine(LoadCreditsAfterDelay());
    }

    IEnumerator LoadCreditsAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeCredits);
        SceneManager.LoadScene(creditsSceneName);
    }
}
