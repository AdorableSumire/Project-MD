using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text countText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Set(ItemStack stack)
    {
        bool empty = stack == null || stack.item == null;
        icon.enabled = !empty;
        icon.sprite = empty ? null : stack.item.icon;
        countText.text = (empty || stack.count <= 1) ? "" : stack.count.ToString();
    }
}
