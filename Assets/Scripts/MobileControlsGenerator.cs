using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MobileControlsGenerator : MonoBehaviour
{
    private PlayerController playerController;
    private Canvas canvas;
    
    void Start()
    {
        // Find player and canvas
        playerController = FindAnyObjectByType<PlayerController>();
        canvas = GetComponent<Canvas>();
        
        if (playerController == null)
        {
            Debug.LogError("PlayerController not found!");
            return;
        }
        
        // Create mobile control buttons
        CreateMobileButtons();
    }
    
    void CreateMobileButtons()
    {
        // Create container
        GameObject container = new GameObject("MobileButtons");
        container.transform.SetParent(canvas.transform, false);
        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.sizeDelta = Vector2.zero;
        
        // Create Left Button
        CreateButton(container.transform, "LeftButton", new Vector2(100, 100), "◄", true, -1f);
        
        // Create Right Button
        CreateButton(container.transform, "RightButton", new Vector2(200, 100), "►", true, 1f);
        
        // Create Jump Button
        CreateButton(container.transform, "JumpButton", new Vector2(-100, 100), "▲", false, 0f);
    }
    
    GameObject CreateButton(Transform parent, string name, Vector2 position, string text, bool isMovement, float moveValue)
    {
        // Create button GameObject
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);
        
        // Add RectTransform
        RectTransform rectTransform = buttonObj.AddComponent<RectTransform>();
        
        // Set anchor based on position
        if (position.x > 0)
        {
            rectTransform.anchorMin = new Vector2(0, 0);
            rectTransform.anchorMax = new Vector2(0, 0);
        }
        else
        {
            rectTransform.anchorMin = new Vector2(1, 0);
            rectTransform.anchorMax = new Vector2(1, 0);
        }
        
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = new Vector2(80, 80);
        
        // Add Image component
        Image image = buttonObj.AddComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.5f); // Semi-transparent white
        
        // Add Button component
        Button button = buttonObj.AddComponent<Button>();
        
        // Add EventTrigger for press and hold
        UnityEngine.EventSystems.EventTrigger trigger = buttonObj.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        
        if (isMovement)
        {
            // For movement buttons (Left/Right) - Direct calls to PlayerController
            var pointerDown = new UnityEngine.EventSystems.EventTrigger.Entry();
            pointerDown.eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown;
            pointerDown.callback.AddListener((data) => {
                if (playerController != null)
                    playerController.MobileMove(moveValue);
            });
            trigger.triggers.Add(pointerDown);
            
            var pointerUp = new UnityEngine.EventSystems.EventTrigger.Entry();
            pointerUp.eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp;
            pointerUp.callback.AddListener((data) => {
                if (playerController != null)
                    playerController.MobileMove(0);
            });
            trigger.triggers.Add(pointerUp);
            
            // Add PointerExit to stop movement when finger leaves button
            var pointerExit = new UnityEngine.EventSystems.EventTrigger.Entry();
            pointerExit.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
            pointerExit.callback.AddListener((data) => {
                if (playerController != null)
                    playerController.MobileMove(0);
            });
            trigger.triggers.Add(pointerExit);
        }
        else
        {
            // For jump button
            button.onClick.AddListener(() => {
                if (playerController != null)
                {
                    playerController.MobileJump();
                }
            });
        }
        
        // Create text child
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI textMesh = textObj.AddComponent<TextMeshProUGUI>();
        textMesh.text = text;
        textMesh.fontSize = 40;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.color = Color.white;
        
        return buttonObj;
    }
}


