using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement3D : MonoBehaviour
{
    public float movespeed = 5f;
    private Rigidbody rb;
    private Vector3 movement;

    public static bool InputBlocked => DialogueUI.IsOpen || ChoiceUI.IsOpen || UIScreens.AnyOpen;

    // Set false by PlayerAnimator while a tool animation plays.
    [HideInInspector] public bool canMove = true;

    // Current input direction (x = left/right, z = up/down), read by PlayerAnimator.
    public Vector3 MoveInput => movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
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

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * movespeed * Time.fixedDeltaTime);
    }
}
