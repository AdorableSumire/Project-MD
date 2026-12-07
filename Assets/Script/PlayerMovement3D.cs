using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement3D : MonoBehaviour
{
    public float movespeed = 5f;
    private Rigidbody rb;
    private Vector3 movement;
    private RigidbodyConstraints baseConstraints;

    const RigidbodyConstraints LockXZ = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;

    public static bool InputBlocked => DialogueUI.IsOpen || ChoiceUI.IsOpen || UIScreens.AnyOpen || GameMenu.Paused;

    // Set false by PlayerAnimator while a tool animation plays.
    [HideInInspector] public bool canMove = true;

    // Current input direction (x = left/right, z = up/down), read by PlayerAnimator.
    public Vector3 MoveInput => movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        baseConstraints = rb.constraints & ~LockXZ;
    }

    void Update()
    {
        movement = Vector3.zero;
        var kb = Keyboard.current;
        if (kb == null || InputBlocked || !canMove) return;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) movement.x -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) movement.x += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) movement.z -= 1;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) movement.z += 1;
    }

    // The player only ever moves from WASD/arrow input. Velocity is set every physics step,
    // so bumps never leave the player drifting, and with no input X/Z are frozen so
    // nothing (NPCs, rocks, physics push-out) can shove the player around.
    void FixedUpdate()
    {
        bool moving = movement.sqrMagnitude > 0.0001f;
        rb.constraints = moving ? baseConstraints : baseConstraints | LockXZ;

        Vector3 v = moving ? movement.normalized * movespeed : Vector3.zero;
        v.y = rb.linearVelocity.y;
        rb.linearVelocity = v;
        rb.angularVelocity = Vector3.zero;
    }
}
