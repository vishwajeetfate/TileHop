using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public MapSpawner spawner;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.SpawnChunk();
        }
    }
}
