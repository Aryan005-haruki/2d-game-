using UnityEngine;

/// <summary>
/// Universal Level Generator for Levels 3, 4, 5
/// Automatically scales difficulty based on level number
/// Attach to empty GameObject in any level scene
/// </summary>
public class MultiLevelGenerator : MonoBehaviour
{
    [Header("Prefab References - Auto-assigned")]
    [SerializeField] private GameObject iceBoxPrefab;
    [SerializeField] private GameObject snowManPrefab;
    [SerializeField] private GameObject tree1Prefab;
    [SerializeField] private GameObject tree2Prefab;
    [SerializeField] private GameObject sign2Prefab;
    [SerializeField] private GameObject coinPrefab;

    [Header("Level Configuration")]
    [SerializeField] private int levelNumber = 3; // Set this for Level 3, 4, or 5
    [SerializeField] private float groundLevel = 0f;
    [SerializeField] private bool clearExistingObjects = false;

    // Difficulty scaling based on level
    private int movingPlatformCount;
    private int obstacleCount;
    private int coinCount;
    private float platformSpeed;
    private float platformDistance;
    private float obstacleSpacing;

    private GameObject generatedObjectsParent;
    private GameObject platformsParent;
    private GameObject obstaclesParent;
    private GameObject decorationsParent;
    private GameObject coinsParent;

    private void Start()
    {
        // Auto-generate on scene load (optional)
        // Uncomment if you want automatic generation
        // GenerateLevelAuto();
    }

    /// <summary>
    /// Generate level based on levelNumber setting
    /// </summary>
    [ContextMenu("Generate Level")]
    public void GenerateLevelAuto()
    {
        CalculateDifficulty();
        SetupParentObjects();
        
        if (clearExistingObjects)
        {
            ClearGeneratedObjects();
        }

        GenerateMovingPlatforms();
        GenerateObstacles();
        GenerateDecorations();
        GenerateCoins();

        Debug.Log($"Level {levelNumber} Generation Complete! Difficulty scaled.");
    }

    /// <summary>
    /// Calculate difficulty parameters based on level number
    /// </summary>
    private void CalculateDifficulty()
    {
        switch (levelNumber)
        {
            case 3:
                movingPlatformCount = 4;
                obstacleCount = 7;
                coinCount = 12;
                platformSpeed = 2.5f;
                platformDistance = 5f;
                obstacleSpacing = 8f;
                break;
            case 4:
                movingPlatformCount = 5;
                obstacleCount = 9;
                coinCount = 15;
                platformSpeed = 3f;
                platformDistance = 6f;
                obstacleSpacing = 6f;
                break;
            case 5:
                movingPlatformCount = 6;
                obstacleCount = 11;
                coinCount = 18;
                platformSpeed = 3.5f;
                platformDistance = 7f;
                obstacleSpacing = 5f;
                break;
            default:
                // Fallback for custom levels
                movingPlatformCount = 3 + levelNumber;
                obstacleCount = 5 + (levelNumber * 2);
                coinCount = 10 + (levelNumber * 2);
                platformSpeed = 2f + (levelNumber * 0.5f);
                platformDistance = 4f + levelNumber;
                obstacleSpacing = 10f - levelNumber;
                break;
        }

        Debug.Log($"Level {levelNumber} Difficulty: {movingPlatformCount} platforms, {obstacleCount} obstacles, {coinCount} coins");
    }

    private void SetupParentObjects()
    {
        generatedObjectsParent = GameObject.Find($"Level{levelNumber}_Generated");
        if (generatedObjectsParent == null)
        {
            generatedObjectsParent = new GameObject($"Level{levelNumber}_Generated");
        }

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
        GameObject existing = GameObject.Find($"Level{levelNumber}_Generated");
        if (existing != null)
        {
            DestroyImmediate(existing);
            Debug.Log($"Cleared Level {levelNumber} generated objects");
        }
        SetupParentObjects();
    }

    /// <summary>
    /// Generate moving platforms with scaled difficulty
    /// </summary>
    private void GenerateMovingPlatforms()
    {
        if (iceBoxPrefab == null)
        {
            Debug.LogWarning("IceBox prefab not assigned!");
            return;
        }

        float startX = 12f;
        float spacing = 12f;

        for (int i = 0; i < movingPlatformCount; i++)
        {
            float xPos = startX + (i * spacing);
            float yPos = 1.5f + (i % 3); // Vary height
            
            CreateMovingPlatform(
                new Vector3(xPos, yPos, 0),
                platformDistance,
                platformSpeed + (i * 0.2f), // Increase speed with each platform
                0.3f
            );
        }

        Debug.Log($"Created {movingPlatformCount} moving platforms");
    }

    private void CreateMovingPlatform(Vector3 position, float distance, float speed, float pauseDuration)
    {
        GameObject platform = Instantiate(iceBoxPrefab, position, Quaternion.identity, platformsParent.transform);
        platform.name = $"MovingPlatform_{position.x}";

        MovingPlatform movingScript = platform.GetComponent<MovingPlatform>();
        if (movingScript == null)
        {
            movingScript = platform.AddComponent<MovingPlatform>();
        }

        if (platform.GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(2, 0.5f);
        }

        if (platform.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = platform.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
        }
    }

    /// <summary>
    /// Generate obstacles with scaled difficulty
    /// </summary>
    private void GenerateObstacles()
    {
        if (snowManPrefab == null)
        {
            Debug.LogWarning("SnowMan prefab not assigned!");
            return;
        }

        float startX = 8f;

        for (int i = 0; i < obstacleCount; i++)
        {
            float xPos = startX + (i * obstacleSpacing);
            float yPos = groundLevel + 1f + (i % 2) * 1.5f; // Alternate heights
            
            CreateObstacle(new Vector3(xPos, yPos, 0));
        }

        Debug.Log($"Created {obstacleCount} obstacles");
    }

    private void CreateObstacle(Vector3 position)
    {
        GameObject obstacle = Instantiate(snowManPrefab, position, Quaternion.identity, obstaclesParent.transform);
        obstacle.name = $"SnowMan_{position.x}";

        ObstacleHazard hazardScript = obstacle.GetComponent<ObstacleHazard>();
        if (hazardScript == null)
        {
            hazardScript = obstacle.AddComponent<ObstacleHazard>();
        }

        if (obstacle.GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = obstacle.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1, 1.5f);
        }

        if (obstacle.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = obstacle.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    /// <summary>
    /// Generate decoration trees and signs
    /// </summary>
    private void GenerateDecorations()
    {
        // Trees
        int treeCount = 8 + (levelNumber * 2);
        for (int i = 0; i < treeCount; i++)
        {
            float xPos = Random.Range(5f, 60f);
            float zPos = (i % 2 == 0) ? 2f : -1f;
            
            GameObject treePrefab = (i % 2 == 0) ? tree1Prefab : tree2Prefab;
            if (treePrefab != null)
            {
                CreateDecoration(treePrefab, new Vector3(xPos, groundLevel, zPos), "Tree");
            }
        }

        // Warning signs before difficult sections
        if (sign2Prefab != null)
        {
            CreateDecoration(sign2Prefab, new Vector3(10, groundLevel + 1, 0), "Sign_Warning");
            CreateDecoration(sign2Prefab, new Vector3(25, groundLevel + 1, 0), "Sign_Warning");
            CreateDecoration(sign2Prefab, new Vector3(40, groundLevel + 1, 0), "Sign_Warning");
        }

        Debug.Log($"Created decorations for Level {levelNumber}");
    }

    private void CreateDecoration(GameObject prefab, Vector3 position, string namePrefix)
    {
        if (prefab == null) return;

        GameObject decoration = Instantiate(prefab, position, Quaternion.identity, decorationsParent.transform);
        decoration.name = $"{namePrefix}_{position.x}";
    }

    /// <summary>
    /// Generate coins with scaled count
    /// </summary>
    private void GenerateCoins()
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("Coin prefab not assigned!");
            return;
        }

        int easyCoins = Mathf.CeilToInt(coinCount * 0.3f);
        int mediumCoins = Mathf.CeilToInt(coinCount * 0.4f);
        int hardCoins = coinCount - easyCoins - mediumCoins;

        // Easy coins
        for (int i = 0; i < easyCoins; i++)
        {
            float xPos = 5f + (i * 10f);
            CreateCoin(new Vector3(xPos, groundLevel + 0.5f, 0), "Easy");
        }

        // Medium coins
        for (int i = 0; i < mediumCoins; i++)
        {
            float xPos = 12f + (i * 8f);
            float yPos = 2f + (i % 2);
            CreateCoin(new Vector3(xPos, yPos, 0), "Medium");
        }

        // Hard coins (risky positions)
        for (int i = 0; i < hardCoins; i++)
        {
            float xPos = 15f + (i * 12f);
            float yPos = 2.5f + (i % 3) * 0.5f;
            CreateCoin(new Vector3(xPos, yPos, 0), "Hard");
        }

        Debug.Log($"Created {coinCount} coins ({easyCoins} easy, {mediumCoins} medium, {hardCoins} hard)");
    }

    private void CreateCoin(Vector3 position, string difficulty)
    {
        GameObject coin = Instantiate(coinPrefab, position, Quaternion.identity, coinsParent.transform);
        coin.name = $"Coin_{difficulty}_{position.x}";

        Collider2D collider = coin.GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Auto-assign prefabs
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
