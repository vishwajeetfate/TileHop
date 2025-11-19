using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float distance = 20f;
    [SerializeField] private float time = 2f;
    [SerializeField] private float xPos = 8f;

    [SerializeField] private float touchSensitivity = 0.15f;
    [SerializeField] private float maxFollowSpeed = 20f;

    // Cached movement values
    private float speed;
    private float baseSpeed;
    private float targetXPosition;

    // Cached references
    private Camera mainCamera;
    private float cameraDistance;

    public bool hasGameStarted = false;

    // Updated by Ball
    private float speedMultiplier = 1f;

    // Local reusable structs (no GC)
    private Vector3 cachedPos;
    private Vector3 tempScreenPoint;

    private void Start()
    {
        // Precompute base speed
        speed = distance / time;
        baseSpeed = speed;

        // Cache camera reference
        mainCamera = Camera.main;

        // Cache initial X
        targetXPosition = transform.position.x;

        // Precalculate distance to camera (never changes in your game)
        if (mainCamera != null)
            cameraDistance = mainCamera.transform.position.y - transform.position.y;
    }

    private void FixedUpdate()
    {
        if (!hasGameStarted)
            return;

        // Refresh speed with multiplier from Ball
        speed = baseSpeed * speedMultiplier;

        bool usingTouch = false;
        float horizontalMove = 0f;

        // ========= TOUCH INPUT (Mobile Smooth Follow) =========
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            tempScreenPoint.x = touch.position.x;
            tempScreenPoint.y = touch.position.y;
            tempScreenPoint.z = cameraDistance;

            targetXPosition = mainCamera.ScreenToWorldPoint(tempScreenPoint).x;
            usingTouch = true;
        }
        // ========= MOUSE INPUT (Editor Only Smooth Follow) =========
        else if (Input.GetMouseButton(0))
        {
            tempScreenPoint.x = Input.mousePosition.x;
            tempScreenPoint.y = Input.mousePosition.y;
            tempScreenPoint.z = cameraDistance;

            targetXPosition = mainCamera.ScreenToWorldPoint(tempScreenPoint).x;
            usingTouch = true;
        }

        // ========= KEYBOARD (fallback) =========
        if (!usingTouch)
        {
            horizontalMove = Input.GetAxisRaw("Horizontal") * speed * 2f * Time.fixedDeltaTime;
        }

        // ========= MOVEMENT =========
        cachedPos = transform.position;

        if (usingTouch)
        {
            float diff = targetXPosition - cachedPos.x;
            float move = diff * touchSensitivity;

            // Clamp to avoid overshoot
            float maxStep = maxFollowSpeed * Time.fixedDeltaTime;
            move = Mathf.Clamp(move, -maxStep, maxStep);

            cachedPos.x += move;
        }
        else
        {
            cachedPos.x += horizontalMove;
        }

        // Always move forward
        cachedPos.z += speed * Time.fixedDeltaTime;

        // Clamp lane boundaries
        cachedPos.x = Mathf.Clamp(cachedPos.x, -xPos, xPos);

        transform.position = cachedPos;
    }

    // Called by Ball script
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }
    public void StartGame()
    {
        hasGameStarted = true;
    }

}
