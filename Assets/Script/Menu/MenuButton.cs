using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// A text menu entry (PLAY, OPTIONS, YES ...). Turns the accent colour and grows a little
// when hovered or selected; `Selected` keeps it highlighted (used by LOW / MEDIUM / HIGH).
public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] TMP_Text label;
    [SerializeField] Color normal = Color.white;
    [SerializeField] Color highlight = new Color(0.988f, 0.337f, 0.345f);
    [SerializeField] float hoverScale = 1.08f;

    bool hovered;
    bool selected;
    Vector3 baseScale = Vector3.one;

    public bool Selected
    {
        get => selected;
        set { selected = value; Refresh(); }
    }

    void Awake()
    {
        if (!label) label = GetComponentInChildren<TMP_Text>();
        baseScale = transform.localScale;
        Refresh();
    }

    void OnDisable()
    {
        hovered = false;
        Refresh();
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; Refresh(); }
    public void OnPointerExit(PointerEventData e) { hovered = false; Refresh(); }
    public void OnSelect(BaseEventData e) { hovered = true; Refresh(); }
    public void OnDeselect(BaseEventData e) { hovered = false; Refresh(); }

    void Refresh()
    {
        if (label) label.color = hovered || selected ? highlight : normal;
        transform.localScale = hovered ? baseScale * hoverScale : baseScale;
    }
}
