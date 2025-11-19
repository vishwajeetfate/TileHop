using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public MapSpawner spawner;

    private void Awake()
    {
        // Find GameManager and fetch MapSpawner
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
            spawner = gm.GetComponent<MapSpawner>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // If this object is StartTrigger → spawn next chunk
        if (CompareTag("StartTrigger"))
        {
            spawner.SpawnChunk();
        }

        // If this object is EndTrigger → destroy this chunk
        else if (CompareTag("EndTrigger"))
        {
            Destroy(transform.parent.gameObject);
        }
    }
}
