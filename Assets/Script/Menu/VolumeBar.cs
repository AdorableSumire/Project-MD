using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The 10-block volume bar on the Options screen. Click or drag across it to set the level;
// clicking left of the first block sets it to 0.
public class VolumeBar : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] Image[] segments;
    [SerializeField] Color filled = new Color(0.988f, 0.337f, 0.345f);
    [SerializeField] Color empty = new Color(0.941f, 0.647f, 0.584f);

    int value;
    public event Action<int> ValueChanged;

    public int Value
    {
        get => value;
        set
        {
            this.value = Mathf.Clamp(value, 0, segments.Length);
            for (int i = 0; i < segments.Length; i++)
                if (segments[i]) segments[i].color = i < this.value ? filled : empty;
        }
    }

    public void OnPointerDown(PointerEventData e) => SetFromPointer(e);
    public void OnDrag(PointerEventData e) => SetFromPointer(e);

    void SetFromPointer(PointerEventData e)
    {
        if (segments.Length == 0) return;
        int v = 0;
        for (int i = 0; i < segments.Length; i++)
        {
            var rt = segments[i].rectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var p);
            if (p.x >= rt.rect.xMin) v = i + 1;   // pointer is at or past this block's left edge
        }
        if (v == value) return;
        Value = v;
        ValueChanged?.Invoke(v);
    }
}
