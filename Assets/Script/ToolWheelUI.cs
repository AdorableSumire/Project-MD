using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Tool wheel (bottom-right). The equipped tool sits in the middle, the rest around it.
// Q or the mouse wheel cycles tools.
public class ToolWheelUI : MonoBehaviour
{
    [SerializeField] ItemData[] tools;
    [SerializeField] Image center;
    [SerializeField] Image top, right, bottom, left;

    int selected;

    public ItemData SelectedTool => tools != null && tools.Length > 0 ? tools[selected] : null;
    public event Action<ItemData> OnToolChanged;

    void Start() => Refresh();

    void Update()
    {
        if (tools == null || tools.Length < 2 || PlayerMovement3D.InputBlocked) return;

        var kb = Keyboard.current;
        if (kb != null && kb.qKey.wasPressedThisFrame) Cycle(1);

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0.01f) Cycle(-1);
            else if (scroll < -0.01f) Cycle(1);
        }
    }

    public void Cycle(int step)
    {
        selected = (selected + step % tools.Length + tools.Length) % tools.Length;
        Refresh();
        OnToolChanged?.Invoke(SelectedTool);
    }

    void Refresh()
    {
        int n = tools?.Length ?? 0;
        SetIcon(center, n > 0 ? tools[selected] : null);
        var ring = new[] { top, right, bottom, left };
        for (int k = 0; k < ring.Length; k++)
            SetIcon(ring[k], k < n - 1 ? tools[(selected + 1 + k) % n] : null);
    }

    static void SetIcon(Image img, ItemData item)
    {
        if (!img) return;
        img.sprite = item ? item.icon : null;
        img.enabled = img.sprite != null;
    }
}
