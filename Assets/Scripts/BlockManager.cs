using UnityEngine;
using System.Collections.Generic;

public class BlockManager : MonoBehaviour
{
    public static BlockManager instance;

    private List<Block> blocks = new List<Block>();
    private Transform player;
    
    // OPTIMIZATION: Further reduced update frequency since no movement
    private const float UPDATE_INTERVAL = 0.2f; // Update 5 times per second
    private float updateTimer;
    
    private float playerZ;

    private void Awake()
    {
        instance = this;
        player = GameObject.Find("Player").transform;
        updateTimer = 0f;
    }

    public void Register(Block b)
    {
        blocks.Add(b);
    }

    public void Unregister(Block b)
    {
        blocks.Remove(b);
    }

    private void Update()
    {
        // OPTIMIZATION: Skip frames to reduce CPU load
        updateTimer += Time.deltaTime;
        if (updateTimer < UPDATE_INTERVAL)
            return;
            
        updateTimer = 0f;
        
        // Cache player position once
        playerZ = player.position.z;

        // Only check for recycling - no movement processing needed
        for (int i = blocks.Count - 1; i >= 0; i--)
        {
            Block block = blocks[i];
            float blockZ = block.transform.position.z;
            
            // Recycle when behind player
            if (playerZ - blockZ > Block.DESTROY_DISTANCE)
            {
                BlockPool.instance.RecycleBlock(block);
            }
        }
    }
    
    // OPTIMIZATION: Batch clear method
    public void RecycleAllBlocks()
    {
        for (int i = blocks.Count - 1; i >= 0; i--)
        {
            BlockPool.instance.RecycleBlock(blocks[i]);
        }
        blocks.Clear();
    }
}