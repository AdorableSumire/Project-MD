using UnityEngine;

// Hides the HUD while a menu, dialogue or choice is on screen (matches the concept screens).
[RequireComponent(typeof(CanvasGroup))]
public class HUDVisibility : MonoBehaviour
{
    [SerializeField] float fadeSpeed = 10f;
    [Tooltip("Stay visible while the inventory screen is open (the hotbar, so items can be dragged onto it).")]
    [SerializeField] bool showWithInventory;
    CanvasGroup group;

    void Awake() => group = GetComponent<CanvasGroup>();

    void Update()
    {
        bool hidden = PlayerMovement3D.InputBlocked;
        if (showWithInventory && UIScreens.InventoryOpen && !DialogueUI.IsOpen && !ChoiceUI.IsOpen) hidden = false;
        float target = hidden ? 0f : 1f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, fadeSpeed * Time.unscaledDeltaTime);
        group.blocksRaycasts = group.alpha > 0.5f;
    }
}
