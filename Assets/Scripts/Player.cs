using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float distance, time, xPos;
    [SerializeField]
    private float touchSensitivity = 0.05f; // Lower sensitivity for smoother control
    
    private float speed;
    public bool hasGameStarted;
    
    // Touch control variables
    private float targetXPosition;

    private void Start()
    {
        hasGameStarted = false;
        speed = distance / time;
        targetXPosition = transform.position.x;
    }

    private void FixedUpdate()
    {
        if (!hasGameStarted) return;

        float horizontalMovement = 0f;

        // Check for touch input (mobile)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            // Convert touch position to world position
            Vector3 touchWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, Camera.main.transform.position.y - transform.position.y));
            
            // Move towards touch X position
            targetXPosition = touchWorldPos.x;
        }
        // Mouse input for testing in Unity Editor
        else if (Input.GetMouseButton(0))
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.transform.position.y - transform.position.y));
            targetXPosition = mouseWorldPos.x;
        }
        // Keyboard fallback
        else
        {
            horizontalMovement = Input.GetAxis("Horizontal") * speed * 2f;
        }

        // Apply movement
        Vector3 temp;
        
        if (Input.touchCount > 0 || Input.GetMouseButton(0))
        {
            // Smooth movement towards touch position
            float newX = Mathf.Lerp(transform.position.x, targetXPosition, touchSensitivity);
            temp = new Vector3(newX, transform.position.y, transform.position.z + speed * Time.fixedDeltaTime);
        }
        else
        {
            // Keyboard movement
            temp = new Vector3(transform.position.x + horizontalMovement * Time.fixedDeltaTime, transform.position.y, transform.position.z + speed * Time.fixedDeltaTime);
        }
        
        // Clamp X position to boundaries
        temp.x = Mathf.Clamp(temp.x, -xPos, xPos);
        transform.position = temp;
    }
}
