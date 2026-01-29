using UnityEngine;

/// <summary>
/// Makes a platform move horizontally or vertically between two points
/// Attach this to IceBox or any platform prefab in Level 2
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector3 moveDirection = Vector3.right; // Direction to move (right/left/up/down)
    [SerializeField] private float moveDistance = 4f; // How far to move from starting position
    [SerializeField] private float speed = 2f; // Speed of movement
    [SerializeField] private bool moveHorizontal = true; // True for horizontal, false for vertical

    [Header("Pause Settings")]
    [SerializeField] private float pauseDuration = 0.5f; // Pause time at each end
    
    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 targetPosition;
    private float pauseTimer = 0f;
    private bool isPaused = false;

    private void Start()
    {
        // Store starting position
        startPosition = transform.position;
        
        // Calculate end position based on movement type
        if (moveHorizontal)
        {
            endPosition = startPosition + (Vector3.right * moveDistance);
        }
        else
        {
            endPosition = startPosition + (Vector3.up * moveDistance);
        }
        
        // Start moving towards end position
        targetPosition = endPosition;
    }

    private void Update()
    {
        // Handle pause at endpoints
        if (isPaused)
        {
            pauseTimer -= Time.deltaTime;
            if (pauseTimer <= 0f)
            {
                isPaused = false;
                // Switch direction
                targetPosition = (targetPosition == endPosition) ? startPosition : endPosition;
            }
            return;
        }

        // Move towards target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Check if reached target
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            transform.position = targetPosition; // Snap to exact position
            isPaused = true;
            pauseTimer = pauseDuration;
        }
    }

    // Make the player follow the platform when standing on it
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.activeInHierarchy)
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.activeInHierarchy)
        {
            collision.transform.SetParent(null);
        }
    }

    // Visualize the movement path in the editor
    private void OnDrawGizmos()
    {
        Vector3 start = Application.isPlaying ? startPosition : transform.position;
        Vector3 end;
        
        if (moveHorizontal)
        {
            end = start + (Vector3.right * moveDistance);
        }
        else
        {
            end = start + (Vector3.up * moveDistance);
        }

        // Draw the path
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, end);
        
        // Draw spheres at endpoints
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(start, 0.3f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(end, 0.3f);
    }
}
