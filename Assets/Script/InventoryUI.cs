using UnityEngine;

// Builds the inventory grid and keeps it in sync with the Inventory.
// Opening/closing the screen is handled by UIScreens (Tab).
public class InventoryUI : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    [SerializeField] InventorySlotUI slotPrefab;
    [SerializeField] Transform gridParent;
    [SerializeField] GameObject panel;

    InventorySlotUI[] slotUIs;

    void Start()
    {
        slotUIs = new InventorySlotUI[inventory.SlotCount];
        for (int i = 0; i < slotUIs.Length; i++)
            slotUIs[i] = Instantiate(slotPrefab, gridParent);

        inventory.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    void Refresh()
    {
        for (int i = 0; i < slotUIs.Length; i++)
            slotUIs[i].Set(inventory.Get(i));
    }

    // Kept for InventoryToggleInput; routes through UIScreens so pausing stays consistent.
    public void Toggle()
    {
        var screens = FindAnyObjectByType<UIScreens>();
        if (screens && panel) screens.Toggle(panel);
    }
}
