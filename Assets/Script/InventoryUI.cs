using UnityEngine;

// Builds the inventory grid and keeps it in sync with the Inventory.
// Opening/closing the screen is handled by UIScreens (Tab).
public class InventoryUI : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    [SerializeField] InventorySlotUI slotPrefab;
    [SerializeField] Transform gridParent;
    [SerializeField] GameObject panel;
    [Tooltip("Inventory slots before this index belong to the hotbar, so the bag grid starts here.")]
    [SerializeField] int firstSlot = 5;

    InventorySlotUI[] slotUIs;

    void Start()
    {
        slotUIs = new InventorySlotUI[Mathf.Max(0, inventory.SlotCount - firstSlot)];
        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i] = Instantiate(slotPrefab, gridParent);
            slotUIs[i].Bind(inventory, firstSlot + i);
        }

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
            slotUIs[i].Set(inventory.Get(firstSlot + i));
    }

    // Kept for InventoryToggleInput; routes through UIScreens so pausing stays consistent.
    public void Toggle()
    {
        var screens = FindAnyObjectByType<UIScreens>();
        if (screens && panel) screens.Toggle(panel);
    }
}
