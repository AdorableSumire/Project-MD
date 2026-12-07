using System.Collections;
using UnityEngine;

// Water you can fish in with the Fishing Rod. Each cast has a chance to catch something
// after a short wait, shown with a ripple on the water.
public class FishingSpot : MonoBehaviour, IToolTarget
{
    [System.Serializable]
    public class Catch
    {
        public ItemData item;
        [Min(0f)] public float weight = 1f;
    }

    [SerializeField] Catch[] catches;
    [Range(0f, 1f)] [SerializeField] float catchChance = 0.75f;
    [SerializeField] Vector2 biteDelay = new Vector2(0.6f, 1.6f);

    bool busy;

    public bool Accepts(ItemData tool) => tool && tool.id == "fishing_rod" && !busy;

    public void OnTool(ItemData tool, ToolUser user)
    {
        if (!Accepts(tool) || !user) return;
        StartCoroutine(Fish(user));
    }

    IEnumerator Fish(ToolUser user)
    {
        busy = true;
        Vector3 bobber = transform.position;
        var col = GetComponentInChildren<Collider>();
        if (col) bobber = col.ClosestPoint(user.transform.position + user.Facing * 1.8f);
        bobber.y = transform.position.y + 0.1f;
        FloatingText.Show("...", bobber + Vector3.up * 0.4f, new Color(0.8f, 0.95f, 1f));

        yield return new WaitForSeconds(Random.Range(biteDelay.x, biteDelay.y));

        var item = Random.value <= catchChance ? Pick() : null;
        if (item)
        {
            ToolUser.Drop(item, 1, user.transform.position + Vector3.up * 0.3f);
            FloatingText.Show($"Caught {item.displayname}!", user.transform.position + Vector3.up * 2.1f, new Color(1f, 0.92f, 0.6f));
        }
        else
        {
            FloatingText.Show("It got away...", user.transform.position + Vector3.up * 2.1f, new Color(0.85f, 0.85f, 0.95f));
        }
        busy = false;
    }

    ItemData Pick()
    {
        float total = 0f;
        foreach (var c in catches) if (c.item) total += c.weight;
        float r = Random.value * total;
        foreach (var c in catches)
        {
            if (!c.item) continue;
            r -= c.weight;
            if (r <= 0f) return c.item;
        }
        return null;
    }
}
