using UnityEngine;
using TMPro;

/// <summary>
/// Shows level number when level starts
/// Attach to Canvas in each level
/// </summary>
public class LevelUI : MonoBehaviour
{
    [Header("Level Display")]
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private float displayDuration = 3f;
    
    private void Start()
    {
        ShowLevelNumber();
    }

    private void ShowLevelNumber()
    {
        if (levelNumberText == null)
        {
            Debug.LogWarning("Level Number Text not assigned!");
            return;
        }

        // Get current scene name
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        
        // Extract level number from scene name
        string levelDisplay = "";
        
        if (sceneName.Contains("Level 1") || sceneName == "Level 1")
        {
            levelDisplay = "LEVEL 1";
        }
        else if (sceneName.Contains("level 2") || sceneName == "Level 2")
        {
            levelDisplay = "LEVEL 2";
        }
        else if (sceneName.Contains("Level 3"))
        {
            levelDisplay = "LEVEL 3";
        }
        else if (sceneName.Contains("Level 4"))
        {
            levelDisplay = "LEVEL 4";
        }
        else if (sceneName.Contains("Level 5"))
        {
            levelDisplay = "LEVEL 5";
        }
        else
        {
            levelDisplay = sceneName.ToUpper();
        }

        levelNumberText.text = levelDisplay;
        levelNumberText.gameObject.SetActive(true);

        // Hide after duration
        Invoke(nameof(HideLevelNumber), displayDuration);
    }

    private void HideLevelNumber()
    {
        if (levelNumberText != null)
        {
            levelNumberText.gameObject.SetActive(false);
        }
    }
}
