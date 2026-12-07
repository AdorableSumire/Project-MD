using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryToggleInput : MonoBehaviour
{
    [SerializeField] InventoryUI ui;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.tabKey.wasPressedThisFrame)
            ui.Toggle();
    }
}