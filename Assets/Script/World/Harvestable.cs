using System.Collections;
using UnityEngine;

// A tree, rock or ore node. Hit it with the right tool a few times and it breaks, dropping items.
// It grows back after `respawnSeconds` (0 = never).
public class Harvestable : MonoBehaviour, IToolTarget
{
    [System.Serializable]
    public class Drop
    {
        public ItemData item;
        public int min = 1;
        public int max = 1;
        [Range(0f, 1f)] public float chance = 1f;
    }

    [Tooltip("Item id of the tool that works on this (axe, pickaxe ...).")]
    [SerializeField] string toolId = "axe";
    [SerializeField] int hits = 3;
    [SerializeField] Drop[] drops;
    [SerializeField] float respawnSeconds = 90f;

    [Header("Feedback")]
    [SerializeField] Transform visual;
    [SerializeField] float shakeAngle = 6f;
    [SerializeField] Color hitColor = new Color(1f, 0.85f, 0.85f);
    [SerializeField] string hitText;

    int hitsLeft;
    SpriteRenderer sprite;
    SpriteRenderer[] sprites;
    Collider[] colliders;
    Coroutine shake;

    void Awake()
    {
        if (!visual) visual = transform;
        sprite = visual.GetComponentInChildren<SpriteRenderer>();
        sprites = visual.GetComponentsInChildren<SpriteRenderer>();
        colliders = GetComponentsInChildren<Collider>();
        hitsLeft = hits;
    }

    public bool Accepts(ItemData tool) => tool && tool.id == toolId && hitsLeft > 0;

    public void OnTool(ItemData tool, ToolUser user)
    {
        if (!Accepts(tool)) return;
        hitsLeft--;
        if (shake != null) StopCoroutine(shake);
        shake = StartCoroutine(Shake(user ? Mathf.Sign(transform.position.x - user.transform.position.x) : 1f));

        if (hitsLeft > 0)
        {
            if (!string.IsNullOrEmpty(hitText))
                FloatingText.Show(hitText, TopPoint(), Color.white);
            return;
        }

        foreach (var d in drops)
        {
            if (d.item == null || Random.value > d.chance) continue;
            int count = Random.Range(d.min, d.max + 1);
            ToolUser.Drop(d.item, count, transform.position + Vector3.up * 0.3f);
            if (count > 0) FloatingText.Show($"+{count} {d.item.displayname}", TopPoint(), new Color(1f, 0.92f, 0.6f));
        }
        StartCoroutine(BreakAndRespawn());
    }

    Vector3 TopPoint()
    {
        if (!sprite) return transform.position + Vector3.up;
        var b = sprite.bounds;
        foreach (var r in sprites) b.Encapsulate(r.bounds);
        return new Vector3(b.center.x, b.max.y, b.center.z);
    }

    IEnumerator Shake(float side)
    {
        var baseRot = visual.localRotation;
        foreach (var r in sprites) r.color = hitColor;
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            float a = Mathf.Sin(t * 50f) * shakeAngle * (1f - t / 0.3f) * side;
            visual.localRotation = baseRot * Quaternion.Euler(0f, 0f, -a);
            yield return null;
        }
        visual.localRotation = baseRot;
        foreach (var r in sprites) r.color = Color.white;
        shake = null;
    }

    IEnumerator BreakAndRespawn()
    {
        // shrink away
        var baseScale = visual.localScale;
        for (float t = 0f; t < 0.25f; t += Time.deltaTime)
        {
            visual.localScale = baseScale * (1f - t / 0.25f);
            yield return null;
        }
        SetPresent(false);
        visual.localScale = baseScale;
        if (respawnSeconds <= 0f) yield break;

        yield return new WaitForSeconds(respawnSeconds);
        SetPresent(true);
        hitsLeft = hits;
        for (float t = 0f; t < 0.4f; t += Time.deltaTime)
        {
            visual.localScale = baseScale * Mathf.SmoothStep(0f, 1f, t / 0.4f);
            yield return null;
        }
        visual.localScale = baseScale;
    }

    void SetPresent(bool on)
    {
        if (sprite) sprite.enabled = on;
        foreach (var c in colliders) if (c) c.enabled = on;
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = on;
    }
}
