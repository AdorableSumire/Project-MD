using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    [SerializeField] InventorySlotUI[] slots;   // place these by hand along the strip

    void Start()
    {
        inventory.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
            slots[i].Set(inventory.Get(i));
    }
}