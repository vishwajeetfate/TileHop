using UnityEngine;

public class MapSpawner : MonoBehaviour
{
    [Header("Map Settings")]
    public GameObject[] mapPrefabs;

    [Header("Fixed Coordinates")]
    public float fixedX = 0f;   // Always same X
    public float fixedY = 0f;   // Always same Y

    [Header("Chunk Settings")]
    public float chunkDistance = 50f;   // Distance along Z

    private float lastZ = 0f;           // Tracks last spawn Z

    public void SpawnChunk()
    {
        if (mapPrefabs == null || mapPrefabs.Length == 0)
        {
            Debug.LogError("No map prefabs assigned!");
            return;
        }

        // Pick a random chunk
        GameObject prefab = mapPrefabs[Random.Range(0, mapPrefabs.Length)];

        // Compute spawn position
        Vector3 spawnPos = new Vector3(fixedX, fixedY, lastZ + chunkDistance);

        // Spawn it
        Instantiate(prefab, spawnPos, Quaternion.identity);

        // Update last Z value
        lastZ = spawnPos.z;

        Debug.Log($"Spawned {prefab.name} at {spawnPos}");
    }
}
