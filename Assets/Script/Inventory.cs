using System;
using UnityEngine;

[Serializable]
public class ItemStack
{
public ItemData item;
public int count;
}
public class Inventory : MonoBehaviour
{
    [SerializeField] int slotCount = 50;
    [SerializeField] ItemData testItem;

    ItemStack[] slots;

    public event System.Action OnChanged;
    public int SlotCount => slotCount;

    [SerializeField] ItemStack[] startingItems;

    void Awake()
    {
        slots = new ItemStack[slotCount];
        if (startingItems != null)
            foreach (var s in startingItems)
                if (s != null && s.item != null && s.count > 0) Add(s.item, s.count);
    }

    public ItemStack Get(int i) => slots[i];

    //0 = everything added
    public int Add(ItemData item, int amount)
    {
        //Fill existing stack
        for (int i = 0; i < slots.Length && amount > 0; i++)
        {
            var s = slots[i];
            if (s != null && s.item == item && s.count < item.maxStack)
            {
                int add = Mathf.Min(item.maxStack - s.count, amount);
                s.count += add;
                amount -= add;
            }    
        }
        //use empty slots
        for (int i = 0; i < slots.Length && amount > 0; i++)
        {
            if (slots[i] == null)
            {
                int add = Mathf.Min(item.maxStack, amount);
                slots[i] = new ItemStack { item = item, count = add };
                amount -= add;
            }    
        }
        OnChanged?.Invoke();
        return amount;
    }
    
    public void Remove(int index, int amount = 1)
    {
        var s = slots[index];
        if (s == null) return;
        s.count -= amount;
        if (s.count <= 0) slots[index] = null;
        OnChanged?.Invoke();
    }

    public void Swap(int a, int b)
    {
        (slots[a], slots[b]) = (slots[b], slots[a]);
        OnChanged?.Invoke();
    }

    // Moves `amount` items from slot `from` onto slot `to` (used by drag and drop).
    // Empty target: the items move. Same item: they stack up to maxStack.
    // Different item: whole stacks swap; a partial (split) drag onto another item does nothing.
    // Returns true if anything changed.
    public bool Move(int from, int to, int amount = int.MaxValue)
    {
        if (from == to || !Valid(from) || !Valid(to)) return false;
        var src = slots[from];
        if (src == null || src.item == null) return false;
        amount = Mathf.Clamp(amount, 1, src.count);
        var dst = slots[to];

        if (dst == null || dst.item == null)
        {
            if (amount == src.count) { slots[to] = src; slots[from] = null; }
            else { slots[to] = new ItemStack { item = src.item, count = amount }; src.count -= amount; }
        }
        else if (dst.item == src.item)
        {
            int add = Mathf.Min(amount, src.item.maxStack - dst.count);
            if (add <= 0) return false;
            dst.count += add;
            src.count -= add;
            if (src.count <= 0) slots[from] = null;
        }
        else if (amount == src.count)
        {
            (slots[from], slots[to]) = (dst, src);
        }
        else return false;

        OnChanged?.Invoke();
        return true;
    }

    bool Valid(int i) => slots != null && i >= 0 && i < slots.Length;

    //right click Add Item
    [ContextMenu("Add Test Item")]
    void AddTestItem()
    {
        if (testItem != null) Add(testItem, 5);
    }    
    
}
