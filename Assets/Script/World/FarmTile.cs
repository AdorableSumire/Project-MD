using UnityEngine;

// A tilled patch of soil made with the Hoe. The Watering Can darkens it (watered);
// it dries out again after `dryAfterSeconds`.
public class FarmTile : MonoBehaviour, IToolTarget
{
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] Sprite tilled;
    [SerializeField] Sprite watered;
    [SerializeField] float dryAfterSeconds = 120f;

    float wetUntil = -1f;

    public bool IsWatered => wetUntil > Time.time;

    void Awake()
    {
        if (!sprite) sprite = GetComponentInChildren<SpriteRenderer>();
        Refresh();
    }

    void Update()
    {
        if (wetUntil > 0f && Time.time >= wetUntil) { wetUntil = -1f; Refresh(); }
    }

    public bool Accepts(ItemData tool) => tool && tool.id == "watering_can";

    public void OnTool(ItemData tool, ToolUser user)
    {
        if (!Accepts(tool)) return;
        wetUntil = Time.time + dryAfterSeconds;
        Refresh();
        FloatingText.Show("Watered", transform.position + Vector3.up * 0.6f, new Color(0.6f, 0.85f, 1f));
    }

    void Refresh()
    {
        if (sprite) sprite.sprite = IsWatered && watered ? watered : tilled;
    }
}
