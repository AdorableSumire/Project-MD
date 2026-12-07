using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lives on the Player. When a tool is swung (PlayerAnimator.UseTool) it finds what is in front
// of the player and applies the tool once the swing lands:
//   Axe -> trees, Pickaxe -> rocks / gold ore, Hoe -> tills the ground into a farm tile,
//   Watering Can -> waters a tilled tile, Fishing Rod -> fishes at the pond.
public class ToolUser : MonoBehaviour
{
    [SerializeField] PlayerMovement3D mover;
    [SerializeField] Inventory inventory;
    [Tooltip("Font for the floating \"+1 Wood\" style messages.")]
    [SerializeField] TMPro.TMP_FontAsset popupFont;

    [Header("Reach")]
    [Tooltip("How far in front of the player the tool reaches (world units).")]
    [SerializeField] float reach = 0.9f;
    [SerializeField] float radius = 0.75f;
    [SerializeField] float fishingReach = 1.6f;
    [Tooltip("Seconds after the swing starts before the hit is applied.")]
    [SerializeField] float impactDelay = 0.35f;

    [Header("Farming")]
    [SerializeField] FarmTile farmTilePrefab;
    [Tooltip("Farm tiles snap to a grid of this size.")]
    [SerializeField] float tileSize = 1f;
    [Tooltip("Colliders bigger than this (like the ground) don't block tilling.")]
    [SerializeField] float groundSize = 5f;

    Vector3 facing = Vector3.left;   // the art faces left at start
    readonly Collider[] hits = new Collider[32];

    public Inventory Inventory => inventory;
    public Vector3 Facing => facing;

    void Reset()
    {
        mover = GetComponent<PlayerMovement3D>();
        inventory = GetComponent<Inventory>();
    }

    void Awake()
    {
        if (popupFont) FloatingText.Font = popupFont;
    }

    void Update()
    {
        if (!mover) return;
        var input = mover.MoveInput;
        input.y = 0f;
        if (input.sqrMagnitude > 0.01f) facing = input.normalized;
    }

    // Called by PlayerAnimator when a tool swing starts.
    public void Use(ItemData tool)
    {
        if (tool) StartCoroutine(Swing(tool));
    }

    IEnumerator Swing(ItemData tool)
    {
        yield return new WaitForSeconds(impactDelay);

        // Farming works on the grid cell straight in front of the player.
        if (tool.id == "hoe") { TryTill(); yield break; }
        if (tool.id == "watering_can")
        {
            var tile = TileInFront();
            if (tile) tile.OnTool(tool, this);
            yield break;
        }

        var target = FindTarget(tool);
        if (target != null) target.OnTool(tool, this);
    }

    FarmTile TileInFront()
    {
        if (!CellInFront(out var point, out _)) return null;
        var half = new Vector3(tileSize * 0.3f, 0.3f, tileSize * 0.3f);
        int n = Physics.OverlapBoxNonAlloc(point, half, hits, Quaternion.identity, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < n; i++)
        {
            var t = hits[i].GetComponentInParent<FarmTile>();
            if (t) return t;
        }
        return null;
    }

    IToolTarget FindTarget(ItemData tool)
    {
        bool fishing = tool.id == "fishing_rod";
        Vector3 origin = transform.position;
        Vector3 center = origin + facing * (fishing ? fishingReach : reach);
        int n = Physics.OverlapSphereNonAlloc(center, fishing ? radius * 1.5f : radius, hits,
                                              ~0, QueryTriggerInteraction.Collide);
        IToolTarget best = null;
        float bestDist = float.MaxValue;
        var seen = new HashSet<IToolTarget>();
        for (int i = 0; i < n; i++)
        {
            var t = hits[i].GetComponentInParent<IToolTarget>();
            if (t == null || !seen.Add(t) || !t.Accepts(tool)) continue;
            float d = (hits[i].ClosestPoint(center) - center).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = t; }
        }
        return best;
    }

    // The grid cell in front of the player, as a point on the ground.
    public bool CellInFront(out Vector3 point, out Vector3 normal)
    {
        Vector3 p = transform.position + facing * tileSize;
        p.x = Mathf.Round(p.x / tileSize) * tileSize;
        p.z = Mathf.Round(p.z / tileSize) * tileSize;
        return GroundPoint(p, out point, out normal);
    }

    public bool GroundPoint(Vector3 p, out Vector3 point, out Vector3 normal)
    {
        var ray = new Ray(new Vector3(p.x, p.y + 5f, p.z), Vector3.down);
        foreach (var h in Physics.RaycastAll(ray, 20f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (!IsGround(h.collider)) continue;
            point = h.point; normal = h.normal;
            return true;
        }
        point = new Vector3(p.x, 0f, p.z); normal = Vector3.up;
        return true;
    }

    bool IsGround(Collider c)
    {
        var s = c.bounds.size;
        return s.x > groundSize && s.z > groundSize;
    }

    void TryTill()
    {
        if (!farmTilePrefab || !CellInFront(out var point, out var normal)) return;

        // Blocked by trees, rocks, the pond, people or an existing tile.
        var half = new Vector3(tileSize * 0.45f, 0.4f, tileSize * 0.45f);
        int n = Physics.OverlapBoxNonAlloc(point + Vector3.up * 0.45f, half, hits, Quaternion.identity,
                                           ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < n; i++)
        {
            var c = hits[i];
            if (IsGround(c) || c.transform.IsChildOf(transform)) continue;
            if (c.GetComponentInParent<WorldItem>()) continue;
            return;
        }

        // Lie flat on the ground: the sprite's front (-Z) faces along the ground normal.
        var tile = Instantiate(farmTilePrefab, point + normal * 0.015f,
                               Quaternion.FromToRotation(Vector3.back, normal));
        tile.name = $"FarmTile ({point.x:0},{point.z:0})";
        FloatingText.Show("Tilled", point + Vector3.up * 0.6f, new Color(0.95f, 0.8f, 0.55f));
    }

    // Spawns items as pickups that pop out around `at` and then get collected.
    public static void Drop(ItemData item, int amount, Vector3 at)
    {
        if (!item || amount <= 0) return;
        for (int i = 0; i < amount; i++)
        {
            var offset = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(0.35f, 0.7f);
            WorldItem.Spawn(item, 1, at, at + offset);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + facing * reach, radius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + facing * fishingReach, radius * 1.5f);
    }
}
