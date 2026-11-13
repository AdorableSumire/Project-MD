using UnityEditor.SceneManagement;
using UnityEngine;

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
        panel.SetActive(false);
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

    public void Toggle()
    {
        bool open = !panel.activeSelf;
        panel.SetActive(open);
        Time.timeScale = open ? 0f : 1f;
    }    
}
