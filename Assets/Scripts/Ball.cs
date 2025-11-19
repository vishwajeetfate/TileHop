using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float distance, time;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private LayerMask blockLayer;
    
    [Header("Speed Progression")]
    [SerializeField] private float speedIncreasePerBlock = 0.05f;
    [SerializeField] private float maxSpeedMultiplier = 3f;
    [SerializeField] private bool enableSpeedProgression = true;
    
    private float speed, startSpeed, acceleration;
    private float baseTime;
    private float currentSpeedMultiplier = 1f;
    private int blocksHit = 0;
    public bool hasGameStarted;
    
    // Cache for performance
    private RaycastHit hitInfo;
    private const float RAYCAST_DISTANCE = 2f;
    private const float LANDING_CHECK_HEIGHT = 0.05f;
    
    // Cache player reference
    private Player playerScript;
    
    // OPTIMIZATION: Only raycast when near landing
    private bool isDescending;
    private bool hasLanded;
    
    private void Start()
    {
        hasGameStarted = false;
        baseTime = time;
        
        startSpeed = 2 * distance / time;
        acceleration = -0.995f * startSpeed / time;
        speed = startSpeed;
        
        currentSpeedMultiplier = 1f;
        blocksHit = 0;
        
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
            playerScript = playerObj.GetComponent<Player>();
            
        isDescending = false;
        hasLanded = false;
    }
    
    private void FixedUpdate()
    {
        if (!hasGameStarted) return;
        
        // Apply acceleration
        speed += acceleration * Time.fixedDeltaTime;
        
        // Direct position modification
        Vector3 pos = transform.localPosition;
        pos.y += speed * Time.fixedDeltaTime;
        transform.localPosition = pos;
        
        // OPTIMIZATION: Track descent state
        isDescending = speed < 0;
        
        // OPTIMIZATION: Only check landing when descending and near ground
        if (isDescending && pos.y <= LANDING_CHECK_HEIGHT && !hasLanded)
        {
            CheckLanding(pos);
        }
    }
    
    // Separate method to reduce FixedUpdate complexity
    private void CheckLanding(Vector3 pos)
    {
        Vector3 rayStart = transform.position + Vector3.down * 0.4f;

        if (Physics.Raycast(rayStart, Vector3.down, out hitInfo, RAYCAST_DISTANCE, blockLayer))
        {
            hasLanded = true; // Prevent multiple raycasts
            
            // Snap to perfect height
            Vector3 snapPos = transform.localPosition;
            snapPos.y = 0f;
            transform.localPosition = snapPos;

            // Sound
            SoundManager.instance?.PlayBlockHitSound();

            // Score
            GameManager.instance.UpdateScore(hitInfo.transform.gameObject);

            // Speed progression
            if (enableSpeedProgression)
            {
                blocksHit++;
                currentSpeedMultiplier = Mathf.Min(
                    1f + (blocksHit * speedIncreasePerBlock),
                    maxSpeedMultiplier
                );

                if (playerScript != null)
                    playerScript.SetSpeedMultiplier(currentSpeedMultiplier);
            }

            // Recalculate arc
            float adjustedTime = baseTime / currentSpeedMultiplier;
            startSpeed = 2 * distance / adjustedTime;
            acceleration = -0.995f * startSpeed / adjustedTime;
            speed = startSpeed;
            
            hasLanded = false; // Reset for next jump

            // Spawn next block
            GameManager.instance.SpawnBlock();
        }
        else
        {
            // Miss -> Game Over
            GameManager.instance.GameOver();

            if (explosionPrefab != null)
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);

            Destroy(transform.parent.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Diamond"))
        {
            Destroy(other.gameObject);
            GameManager.instance.UpdateDiamond();
            
            SoundManager.instance?.PlayDiamondCollectSound();

            if(explosionPrefab != null)
            {
                GameObject temp = Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
                temp.GetComponent<Explosion>()?.SetAsDiamond();
            }
        }
    }
    
    public float GetSpeedMultiplier() => currentSpeedMultiplier;
    public int GetBlocksHit() => blocksHit;
}