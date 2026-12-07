using UnityEngine;

// The HUD hotbar. Its slots are the first inventory slots (0..slots.Length-1), so items can be
// dragged between it and the bag grid. While the inventory screen is open it stays visible and
// moves into the space below the inventory panel.
public class HotbarUI : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    [SerializeField] InventorySlotUI[] slots;   // place these by hand along the strip

    [Header("While the inventory screen is open")]
    [SerializeField] Vector2 inventoryOffset = new Vector2(0f, -110f);
    [SerializeField] float inventoryScale = 0.85f;
    [Tooltip("Decorations hidden while the inventory is open (they would overlap the panel).")]
    [SerializeField] GameObject[] hideWithInventory;
    [SerializeField] float moveSpeed = 12f;

    RectTransform rect;
    Vector2 homePosition;
    float blend;

    void Awake()
    {
        rect = (RectTransform)transform;
        homePosition = rect.anchoredPosition;
    }

    void Start()
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i]) slots[i].Bind(inventory, i);
        inventory.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    void Update()
    {
        bool docked = UIScreens.InventoryOpen;
        blend = Mathf.MoveTowards(blend, docked ? 1f : 0f, moveSpeed * Time.unscaledDeltaTime);
        rect.anchoredPosition = homePosition + inventoryOffset * blend;
        rect.localScale = Vector3.one * Mathf.Lerp(1f, inventoryScale, blend);
        if (hideWithInventory != null)
            foreach (var go in hideWithInventory)
                if (go && go.activeSelf == docked) go.SetActive(!docked);
    }

    void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i]) slots[i].Set(inventory.Get(i));
    }
}
