using UnityEngine;

public class MapSpawner : MonoBehaviour
{
    [Header("Map Settings")]
    public GameObject[] mapPrefabs;  // Prefabs to spawn
    public Vector3 spawnPosition;    // Fixed coordinate for spawning (e.g. 0,0,0)

    public void SpawnChunk()
    {
        if (mapPrefabs == null || mapPrefabs.Length == 0)
        {
            Debug.LogError("MapSpawner: No map prefabs assigned!");
            return;
        }

        // Choose a random prefab from the list
        GameObject prefab = mapPrefabs[Random.Range(0, mapPrefabs.Length)];

        // Spawn it at the given coordinate
        Instantiate(prefab, spawnPosition, Quaternion.identity);
        Debug.Log($"Spawned {prefab.name} at {spawnPosition}");
    }
}
