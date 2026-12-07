using UnityEngine;

// Hides the HUD while a menu, dialogue or choice is on screen (matches the concept screens).
[RequireComponent(typeof(CanvasGroup))]
public class HUDVisibility : MonoBehaviour
{
    [SerializeField] float fadeSpeed = 10f;
    CanvasGroup group;

    void Awake() => group = GetComponent<CanvasGroup>();

    void Update()
    {
        float target = PlayerMovement3D.InputBlocked ? 0f : 1f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, fadeSpeed * Time.unscaledDeltaTime);
        group.blocksRaycasts = group.alpha > 0.5f;
    }
}
