using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Connects player input to the Animator:
//   Speed (float)      -> Idle / Walk
//   Axe, Hoe, Pickaxe, Water, Fish (triggers) -> tool swing for the tool selected in the tool wheel
// The art faces LEFT, so the sprite is flipped when walking right.
public class PlayerAnimator : MonoBehaviour
{
    static readonly int SpeedId = Animator.StringToHash("Speed");

    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer sprite;
    [Tooltip("Mirrored with a negative X scale to face right. Use a parent of the animated sprite, " +
             "because shader-graph materials (like ShadowLit) ignore SpriteRenderer.flipX.")]
    [SerializeField] Transform flipRoot;
    [SerializeField] PlayerMovement3D mover;
    [SerializeField] ToolWheelUI toolWheel;
    [Tooltip("Applies the tool to whatever is in front of the player when the swing lands.")]
    [SerializeField] ToolUser toolUser;
    [Tooltip("Animator states with this tag lock movement while they play.")]
    [SerializeField] string actionTag = "Action";

    void Reset()
    {
        mover = GetComponent<PlayerMovement3D>();
        toolUser = GetComponent<ToolUser>();
        animator = GetComponentInChildren<Animator>();
        if (animator) sprite = animator.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!animator) return;

        bool busy = IsBusy;
        if (mover) mover.canMove = !busy;

        Vector3 input = mover ? mover.MoveInput : Vector3.zero;
        animator.SetFloat(SpeedId, busy ? 0f : input.magnitude);
        if (Mathf.Abs(input.x) > 0.01f) Face(input.x > 0f);

        if (!busy && !PlayerMovement3D.InputBlocked && UsePressed())
            UseTool();
    }

    // The art faces left; facing right mirrors it.
    public void Face(bool right)
    {
        if (flipRoot)
        {
            var s = flipRoot.localScale;
            s.x = Mathf.Abs(s.x) * (right ? -1f : 1f);
            flipRoot.localScale = s;
        }
        else if (sprite) sprite.flipX = right;
    }

    public bool IsBusy
    {
        get
        {
            var now = animator.GetCurrentAnimatorStateInfo(0);
            if (now.IsTag(actionTag)) return true;
            return animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsTag(actionTag);
        }
    }

    static bool UsePressed()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame) return true;
        var mouse = Mouse.current;
        bool overUI = EventSystem.current && EventSystem.current.IsPointerOverGameObject();
        return mouse != null && mouse.leftButton.wasPressedThisFrame && !overUI;
    }

    public void UseTool()
    {
        var tool = toolWheel ? toolWheel.SelectedTool : null;
        string trigger = tool ? TriggerFor(tool.id) : null;
        if (trigger == null) return;
        animator.SetTrigger(trigger);
        if (toolUser) toolUser.Use(tool);
    }

    static string TriggerFor(string id) => id switch
    {
        "axe" => "Axe",
        "hoe" => "Hoe",
        "pickaxe" => "Pickaxe",
        "watering_can" => "Water",
        "fishing_rod" => "Fish",
        _ => null,
    };
}
