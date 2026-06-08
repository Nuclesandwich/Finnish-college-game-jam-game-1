using UnityEngine;

public class SpawnOnTrigger : MonoBehaviour
{
    [Header("Prefab to Spawn")]
    public GameObject prefabToSpawn;

    [Header("Optional: Specific Child to Parent Under")]
    public Transform spawnParent;  // Optional child to parent the spawn under

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Example: Only spawn when the player enters
        if (other.CompareTag("Player"))
        {
            SpawnPrefab();
        }
    }

    private void SpawnPrefab()
    {
        // Determine parent
        Transform parent = spawnParent != null ? spawnParent : transform;

        // Spawn prefab at parent's position and rotation
        Instantiate(prefabToSpawn, parent.position, parent.rotation, parent);
    }
}
