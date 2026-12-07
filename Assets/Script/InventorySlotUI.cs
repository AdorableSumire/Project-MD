using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// One inventory or hotbar slot. Shows an ItemStack and supports drag and drop:
//   left-drag  = move the whole stack
//   right-drag = move half the stack (split)
// Dropping on another slot stacks, swaps or moves (see Inventory.Move).
// Hotbar and bag slots share one Inventory, so items can go between them freely.
public class InventorySlotUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text countText;
    [SerializeField] Color hoverTint = new Color(1f, 1f, 1f, 0.35f);

    Inventory inventory;
    int index = -1;
    Image background;
    Color baseColor;

    // The drag in progress (only one at a time).
    static InventorySlotUI dragSource;
    static int dragAmount;
    static Image ghost;
    static TMP_Text ghostCount;

    public int Index => index;

    void Awake()
    {
        // Slots need a raycast target to receive pointer events; hotbar slots have none, so add a clear one.
        if (!TryGetComponent(out background))
        {
            background = gameObject.AddComponent<Image>();
            background.color = Color.clear;
        }
        background.raycastTarget = true;
        baseColor = background.color;
        if (icon) icon.raycastTarget = false;
        if (countText) countText.raycastTarget = false;
    }

    public void Bind(Inventory inv, int slotIndex)
    {
        inventory = inv;
        index = slotIndex;
    }

    public void Set(ItemStack stack)
    {
        bool empty = stack == null || stack.item == null;
        icon.enabled = !empty;
        icon.sprite = empty ? null : stack.item.icon;
        countText.text = (empty || stack.count <= 1) ? "" : stack.count.ToString();
        // Keep the source looking "lifted" if it still holds items while dragging.
        if (dragSource == this) icon.color = new Color(1f, 1f, 1f, 0.35f);
    }

    ItemStack Stack => inventory != null && index >= 0 ? inventory.Get(index) : null;

    // ---------- hover ----------

    public void OnPointerEnter(PointerEventData e) => Highlight(true);
    public void OnPointerExit(PointerEventData e) => Highlight(false);

    void Highlight(bool on)
    {
        if (!background) return;
        if (!on) { background.color = baseColor; return; }
        var c = Color.Lerp(baseColor, new Color(hoverTint.r, hoverTint.g, hoverTint.b, baseColor.a), hoverTint.a);
        c.a = Mathf.Max(baseColor.a, hoverTint.a);
        background.color = c;
    }

    void OnDisable()
    {
        Highlight(false);
        if (dragSource == this) EndDrag();
    }

    // ---------- drag ----------

    public void OnBeginDrag(PointerEventData e)
    {
        var s = Stack;
        if (s == null || s.item == null || dragSource != null) return;
        if (e.button == PointerEventData.InputButton.Middle) return;

        dragSource = this;
        dragAmount = e.button == PointerEventData.InputButton.Right ? Mathf.CeilToInt(s.count / 2f) : s.count;

        CreateGhost();
        ghost.sprite = s.item.icon;
        ghost.enabled = true;
        ghostCount.text = dragAmount > 1 ? dragAmount.ToString() : "";
        ghost.transform.position = e.position;
        icon.color = new Color(1f, 1f, 1f, 0.35f);
    }

    public void OnDrag(PointerEventData e)
    {
        if (dragSource == this && ghost) ghost.transform.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (dragSource == this) EndDrag();   // dropped on nothing: items stay where they were
    }

    public void OnDrop(PointerEventData e)
    {
        var src = dragSource;
        if (src == null || src == this || inventory == null) return;
        int amount = dragAmount;
        src.EndDrag();
        if (src.inventory == inventory)
            inventory.Move(src.index, index, amount);
    }

    void EndDrag()
    {
        dragSource = null;
        if (ghost) ghost.enabled = false;
        if (ghostCount) ghostCount.text = "";
        if (icon) icon.color = Color.white;
    }

    // A floating icon on the root canvas that follows the pointer, drawn above everything.
    void CreateGhost()
    {
        if (ghost) return;
        var root = GetComponentInParent<Canvas>().rootCanvas;

        var go = new GameObject("DragGhost", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
        go.transform.SetParent(root.transform, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = 1000;
        var group = go.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        group.ignoreParentGroups = true;

        var size = ((RectTransform)icon.transform).rect.size;
        ((RectTransform)go.transform).sizeDelta = size.sqrMagnitude > 1f ? size : new Vector2(64f, 64f);
        ghost = go.AddComponent<Image>();
        ghost.raycastTarget = false;
        ghost.preserveAspect = true;

        var countGo = Instantiate(countText.gameObject, go.transform, false);
        ghostCount = countGo.GetComponent<TMP_Text>();
        ghostCount.raycastTarget = false;
    }
}
