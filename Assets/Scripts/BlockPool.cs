using UnityEngine;
using System.Collections.Generic;

public class BlockPool : MonoBehaviour
{
    public static BlockPool instance;

    [SerializeField] private Block blockPrefab;
    [SerializeField] private int initialSize = 100;

    private Queue<Block> pool = new Queue<Block>();

    private void Awake()
    {
        instance = this;

        // Pre-spawn blocks
        for (int i = 0; i < initialSize; i++)
        {
            Block block = Instantiate(blockPrefab, transform);
            block.gameObject.SetActive(false);
            pool.Enqueue(block);
        }
    }

    public Block GetBlock(Vector3 position)
    {
        Block b = pool.Count > 0 ? pool.Dequeue() : Instantiate(blockPrefab);

        b.transform.position = position;
        b.cachedPos = position;
        b.gameObject.SetActive(true);

        return b;
    }

    public void RecycleBlock(Block block)
    {
        block.gameObject.SetActive(false);
        pool.Enqueue(block);
    }
}