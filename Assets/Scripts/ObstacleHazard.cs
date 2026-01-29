using UnityEngine;

/// <summary>
/// Attach to obstacles like SnowMan to make them hazardous
/// Can cause damage or push player back when touched
/// </summary>
public class ObstacleHazard : MonoBehaviour
{
    [Header("Hazard Settings")]
    [SerializeField] private bool causesKnockback = true;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private bool causesDamage = false;
    
    [Header("Visual Feedback")]
    [SerializeField] private float flashDuration = 0.1f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            
            if (player != null)
            {
                // Instant death when touching obstacle
                if (GameManager.instance != null)
                {
                    GameManager.instance.Death();
                }

                // Visual feedback
                if (spriteRenderer != null)
                {
                    StartCoroutine(FlashRed());
                }
            }
        }
    }

    private System.Collections.IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    // Visualize hazard radius in editor
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f); // Semi-transparent red
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
