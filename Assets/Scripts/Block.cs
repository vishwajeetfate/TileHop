using UnityEngine;

public class Block : MonoBehaviour
{
    // Movement removed for performance
    public Vector3 cachedPos;

    // Constants
    public const float DESTROY_DISTANCE = 30f;

    private void OnEnable()
    {
        BlockManager.instance.Register(this);
        cachedPos = transform.position;
    }

    private void OnDisable()
    {
        BlockManager.instance.Unregister(this);
    }
}