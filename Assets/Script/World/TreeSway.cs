using UnityEngine;

// Makes a tree's leaf layers sway in the wind. Each layer rocks around its own pivot
// (the canopy around the top of the trunk, each leaf clump around its base) with its own
// speed and timing, and a slow gust makes the whole thing stronger and weaker over time.
public class TreeSway : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public Transform transform;
        [Tooltip("Point the layer rotates around, in the parent's local space.")]
        public Vector2 pivot;
        [Tooltip("Largest tilt in degrees.")]
        public float angle = 1.5f;
        [Tooltip("Small sideways drift in world units, for extra leaf movement.")]
        public float drift = 0.01f;
        public float speed = 1f;
        public float phase;
    }

    [SerializeField] Layer[] layers;
    [SerializeField] float windSpeed = 1.3f;
    [Range(0f, 1f)] [SerializeField] float gustStrength = 0.45f;

    float seed;

    void Awake()
    {
        // Different trees move out of step with each other.
        var p = transform.position;
        seed = Mathf.Abs(p.x * 12.9898f + p.z * 78.233f) % 100f;
    }

    void Update()
    {
        float t = Time.time * windSpeed + seed;
        float gust = 1f - gustStrength + gustStrength * Mathf.PerlinNoise(t * 0.15f, seed);

        foreach (var l in layers)
        {
            if (!l.transform) continue;
            float s = t * l.speed + l.phase;
            float wave = Mathf.Sin(s) * 0.75f + Mathf.Sin(s * 2.3f + 1.7f) * 0.25f;   // uneven, so it looks natural
            float a = l.angle * wave * gust;

            var rot = Quaternion.Euler(0f, 0f, a);
            Vector3 pivot = l.pivot;
            Vector3 drift = Vector3.right * (l.drift * Mathf.Sin(s * 0.8f + 0.5f) * gust);
            l.transform.localRotation = rot;
            l.transform.localPosition = pivot - rot * pivot + drift;
        }
    }

    void OnDisable()
    {
        foreach (var l in layers)
        {
            if (!l.transform) continue;
            l.transform.localRotation = Quaternion.identity;
            l.transform.localPosition = Vector3.zero;
        }
    }
}
