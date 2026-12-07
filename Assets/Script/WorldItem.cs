using UnityEngine;

// An item lying in the world. The player picks it up by walking into it.
// Items dropped by tools (Spawn) hop out first and can be collected once they land.
public class WorldItem : MonoBehaviour
{
    [SerializeField] ItemData item;
    [SerializeField] int amount = 1;

    float pickupAt;
    Vector3 hopFrom, hopTo;
    float hopTime = -1f;
    const float HopDuration = 0.35f;

    void OnTriggerEnter(Collider other) => TryPickup(other); //item collide pick up
    void OnTriggerStay(Collider other) => TryPickup(other);

    void TryPickup(Collider other)
    {
        if (Time.time < pickupAt || item == null) return;
        var inv = other.GetComponentInParent<Inventory>();
        if (inv == null) return;
        amount = inv.Add(item, amount);
        if (amount <= 0) Destroy(gameObject);
    }

    void Update()
    {
        if (hopTime < 0f) return;
        hopTime += Time.deltaTime;
        float t = Mathf.Clamp01(hopTime / HopDuration);
        transform.position = Vector3.Lerp(hopFrom, hopTo, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 0.5f);
        if (t >= 1f) hopTime = -1f;
    }

    // Creates a pickup for `item` that hops from `from` to `to`.
    public static WorldItem Spawn(ItemData item, int amount, Vector3 from, Vector3 to)
    {
        var go = new GameObject($"{item.displayname} Pickup");
        go.transform.position = from;
        go.transform.localScale = Vector3.one * 0.15f;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = item.icon;
        sr.spriteSortPoint = SpriteSortPoint.Pivot;
        sr.sortingOrder = 1;
        if (sr.sprite) go.transform.localScale = Vector3.one * (0.6f / Mathf.Max(0.01f, sr.sprite.bounds.size.x));

        var col = go.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.5f * (sr.sprite ? sr.sprite.bounds.size.x : 1f);

        go.AddComponent<SpriteBillboard>();
        var w = go.AddComponent<WorldItem>();
        w.item = item;
        w.amount = amount;
        w.pickupAt = Time.time + HopDuration + 0.2f;
        w.hopFrom = from;
        to.y = from.y;
        w.hopTo = to;
        w.hopTime = 0f;
        return w;
    }
}
