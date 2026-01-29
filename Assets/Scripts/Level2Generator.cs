using UnityEngine;

/// <summary>
/// Automatic Level 2 Generator
/// Attach this to an empty GameObject in Level 2 scene
/// Click "Generate Level 2" button in Inspector to auto-create the level
/// </summary>
public class Level2Generator : MonoBehaviour
{
    [Header("Prefab References - Drag from Assets/Prefabs")]
    [SerializeField] private GameObject iceBoxPrefab;
    [SerializeField] private GameObject snowManPrefab;
    [SerializeField] private GameObject tree1Prefab;
    [SerializeField] private GameObject tree2Prefab;
    [SerializeField] private GameObject sign2Prefab;
    [SerializeField] private GameObject coinPrefab; // dollar prefab from Pickup folder

    [Header("Platform Prefab (Optional)")]
    [SerializeField] private GameObject platformPrefab; // If you have a platform prefab
    
    [Header("Generation Settings")]
    [SerializeField] private bool clearExistingObjects = false;
    [SerializeField] private float groundLevel = 0f;
    
    [Header("Parent Objects - Auto Created")]
    private GameObject platformsParent;
    private GameObject obstaclesParent;
    private GameObject decorationsParent;
    private GameObject coinsParent;

    // Store created objects for easy cleanup
    private GameObject generatedObjectsParent;

    /// <summary>
    /// Call this from Unity Inspector or another script
    /// </summary>
    [ContextMenu("Generate Level 2")]
    public void GenerateLevel2()
    {
        Debug.Log("Starting Level 2 Generation...");

        // Create parent object for organization
        SetupParentObjects();

        // Clear existing if needed
        if (clearExistingObjects)
        {
            ClearGeneratedObjects();
        }

        // Generate all elements
        GenerateMovingPlatforms();
        GenerateObstacles();
        GenerateDecorations();
        GenerateCoins();

        Debug.Log("Level 2 Generation Complete!");
    }

    private void SetupParentObjects()
    {
        // Main parent
        generatedObjectsParent = GameObject.Find("Level2_Generated");
        if (generatedObjectsParent == null)
        {
            generatedObjectsParent = new GameObject("Level2_Generated");
        }

        // Sub-parents
        platformsParent = CreateOrGetChild(generatedObjectsParent, "MovingPlatforms");
        obstaclesParent = CreateOrGetChild(generatedObjectsParent, "Obstacles");
        decorationsParent = CreateOrGetChild(generatedObjectsParent, "Decorations");
        coinsParent = CreateOrGetChild(generatedObjectsParent, "Coins");
    }

    private GameObject CreateOrGetChild(GameObject parent, string name)
    {
        Transform child = parent.transform.Find(name);
        if (child == null)
        {
            GameObject newChild = new GameObject(name);
            newChild.transform.SetParent(parent.transform);
            return newChild;
        }
        return child.gameObject;
    }

    [ContextMenu("Clear Generated Objects")]
    private void ClearGeneratedObjects()
    {
        GameObject existing = GameObject.Find("Level2_Generated");
        if (existing != null)
        {
            DestroyImmediate(existing);
            Debug.Log("Cleared existing generated objects");
        }
        SetupParentObjects();
    }

    /// <summary>
    /// Create moving platforms at strategic positions
    /// </summary>
    private void GenerateMovingPlatforms()
    {
        if (iceBoxPrefab == null)
        {
            Debug.LogWarning("IceBox prefab not assigned! Skipping moving platforms.");
            return;
        }

        // Moving Platform 1
        CreateMovingPlatform(new Vector3(16, 2, 0), 4f, 2f, 0.5f);

        // Moving Platform 2
        CreateMovingPlatform(new Vector3(30, 2, 0), 5f, 2.5f, 0.5f);

        // Moving Platform 3
        CreateMovingPlatform(new Vector3(42, 2, 0), 3f, 1.5f, 0.3f);

        Debug.Log("Created 3 moving platforms");
    }

    private void CreateMovingPlatform(Vector3 position, float distance, float speed, float pauseDuration)
    {
        GameObject platform = Instantiate(iceBoxPrefab, position, Quaternion.identity, platformsParent.transform);
        platform.name = $"MovingPlatform_{position.x}";

        // Add MovingPlatform script
        MovingPlatform movingScript = platform.GetComponent<MovingPlatform>();
        if (movingScript == null)
        {
            movingScript = platform.AddComponent<MovingPlatform>();
        }

        // Configure movement (using reflection to set private fields if needed)
        // Note: This assumes MovingPlatform has public setters or we set in Start
        // For now, the script will use default values, but you can adjust manually

        // Add collider if missing
        if (platform.GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(2, 0.5f); // Adjust based on sprite
        }

        // Add Rigidbody2D for physics
        if (platform.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = platform.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
        }
    }

    /// <summary>
    /// Place SnowMan obstacles at challenging positions
    /// </summary>
    private void GenerateObstacles()
    {
        if (snowManPrefab == null)
        {
            Debug.LogWarning("SnowMan prefab not assigned! Skipping obstacles.");
            return;
        }

        // Obstacle positions (on platforms or ground)
        Vector3[] obstaclePositions = new Vector3[]
        {
            new Vector3(8, groundLevel + 1, 0),      // Early obstacle
            new Vector3(18, 2.5f, 0),                // Before moving platform
            new Vector3(28, 2.5f, 0),                // Mid-section
            new Vector3(35, 2, 0),                   // Advanced section
            new Vector3(40, 1.5f, 0)                 // Near end
        };

        foreach (Vector3 pos in obstaclePositions)
        {
            CreateObstacle(pos);
        }

        Debug.Log($"Created {obstaclePositions.Length} obstacles");
    }

    private void CreateObstacle(Vector3 position)
    {
        GameObject obstacle = Instantiate(snowManPrefab, position, Quaternion.identity, obstaclesParent.transform);
        obstacle.name = $"SnowMan_{position.x}";

        // Add ObstacleHazard script
        ObstacleHazard hazardScript = obstacle.GetComponent<ObstacleHazard>();
        if (hazardScript == null)
        {
            hazardScript = obstacle.AddComponent<ObstacleHazard>();
        }

        // Ensure it has collider
        if (obstacle.GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = obstacle.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1, 1.5f); // Adjust based on sprite
        }

        // Add Rigidbody2D
        if (obstacle.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = obstacle.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    /// <summary>
    /// Add trees and signs for visual appeal
    /// </summary>
    private void GenerateDecorations()
    {
        // Trees (background)
        if (tree1Prefab != null || tree2Prefab != null)
        {
            CreateDecoration(tree1Prefab, new Vector3(5, groundLevel, 2), "Tree");
            CreateDecoration(tree2Prefab, new Vector3(12, groundLevel, 2), "Tree");
            CreateDecoration(tree1Prefab, new Vector3(20, groundLevel, 2), "Tree");
            CreateDecoration(tree2Prefab, new Vector3(28, groundLevel, 2), "Tree");
            CreateDecoration(tree1Prefab, new Vector3(35, groundLevel, 2), "Tree");
            CreateDecoration(tree2Prefab, new Vector3(42, groundLevel, 2), "Tree");
            
            // Foreground trees
            CreateDecoration(tree1Prefab, new Vector3(8, groundLevel, -1), "Tree_Front");
            CreateDecoration(tree2Prefab, new Vector3(25, groundLevel, -1), "Tree_Front");
            CreateDecoration(tree1Prefab, new Vector3(40, groundLevel, -1), "Tree_Front");
        }

        // Warning Signs
        if (sign2Prefab != null)
        {
            CreateDecoration(sign2Prefab, new Vector3(13, groundLevel + 1, 0), "Sign_Warning");
            CreateDecoration(sign2Prefab, new Vector3(28, groundLevel + 1, 0), "Sign_Warning");
            CreateDecoration(sign2Prefab, new Vector3(41, groundLevel + 1, 0), "Sign_Warning");
        }

        Debug.Log("Created decorations (trees and signs)");
    }

    private void CreateDecoration(GameObject prefab, Vector3 position, string namePrefix)
    {
        if (prefab == null) return;

        GameObject decoration = Instantiate(prefab, position, Quaternion.identity, decorationsParent.transform);
        decoration.name = $"{namePrefix}_{position.x}";
    }

    /// <summary>
    /// Place coins strategically (easy, medium, hard positions)
    /// </summary>
    private void GenerateCoins()
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("Coin prefab not assigned! Skipping coins.");
            return;
        }

        // Easy coins (on ground or easy platforms)
        CreateCoin(new Vector3(5, groundLevel + 0.5f, 0), "Easy");
        CreateCoin(new Vector3(10, groundLevel + 0.5f, 0), "Easy");
        CreateCoin(new Vector3(47, 1.5f, 0), "Easy");

        // Medium coins (on platforms, requires jumping)
        CreateCoin(new Vector3(14, 2.5f, 0), "Medium");
        CreateCoin(new Vector3(24, 3f, 0), "Medium");
        CreateCoin(new Vector3(32, 2.5f, 0), "Medium");
        CreateCoin(new Vector3(39, 2f, 0), "Medium");

        // Hard coins (risky positions, between moving platforms, above obstacles)
        CreateCoin(new Vector3(18, 2.5f, 0), "Hard");  // Between platforms
        CreateCoin(new Vector3(31, 3f, 0), "Hard");    // Above moving platform
        CreateCoin(new Vector3(44, 2.5f, 0), "Hard");  // On moving platform area

        Debug.Log("Created 10 coins (3 easy, 4 medium, 3 hard)");
    }

    private void CreateCoin(Vector3 position, string difficulty)
    {
        GameObject coin = Instantiate(coinPrefab, position, Quaternion.identity, coinsParent.transform);
        coin.name = $"Coin_{difficulty}_{position.x}";

        // Ensure Pickup script is attached
        Pickup pickupScript = coin.GetComponent<Pickup>();
        if (pickupScript == null)
        {
            Debug.LogWarning($"Coin at {position} doesn't have Pickup script!");
        }

        // Ensure it has trigger collider
        Collider2D collider = coin.GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }
    }

    /// <summary>
    /// Optional: Create platforms programmatically
    /// </summary>
    private void GenerateStaticPlatforms()
    {
        if (platformPrefab == null)
        {
            Debug.LogWarning("Platform prefab not assigned! Cannot generate static platforms.");
            return;
        }

        // This is optional - most levels hand-place static platforms
        // But you can add code here to generate them too
    }

#if UNITY_EDITOR
    // Add a custom inspector button
    private void OnValidate()
    {
        // Automatically find prefabs if not assigned
        if (iceBoxPrefab == null)
        {
            iceBoxPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/IceBox.prefab");
        }
        if (snowManPrefab == null)
        {
            snowManPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SnowMan.prefab");
        }
        if (tree1Prefab == null)
        {
            tree1Prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tree_1.prefab");
        }
        if (tree2Prefab == null)
        {
            tree2Prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tree_2.prefab");
        }
        if (sign2Prefab == null)
        {
            sign2Prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Sign_2.prefab");
        }
        if (coinPrefab == null)
        {
            coinPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pickup/dollar.prefab");
        }
    }
#endif
}
