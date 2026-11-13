using UnityEngine;
using UnityEngine.InputSystem;


public class InventoryToggleInput : MonoBehaviour
{
    [SerializeField] InputActionReference toggleAction;
    [SerializeField] InventoryUI ui;
    void OnEnable()
    {
        toggleAction.action.performed += OnToggle; toggleAction.action.Enable();
    }
    void OnDisable()
    {
        toggleAction.action.performed -= OnToggle;
    }

    void OnToggle(InputAction.CallbackContext _) => ui.Toggle();
}
