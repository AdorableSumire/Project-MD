using TMPro;
using UnityEngine;

// Small world-space text that floats up and fades ("+2 Wood", "Watered" ...).
public class FloatingText : MonoBehaviour
{
    // Set by ToolUser from its inspector; falls back to the TMP default font.
    public static TMP_FontAsset Font;

    TextMeshPro text;
    float age;
    const float Life = 1.2f;

    public static void Show(string message, Vector3 position, Color color)
    {
        var go = new GameObject("FloatingText");
        go.transform.position = position;
        var cam = Camera.main;
        if (cam) go.transform.rotation = cam.transform.rotation;

        var t = go.AddComponent<TextMeshPro>();
        if (Font) t.font = Font;
        t.text = message;
        t.fontSize = 3f;
        t.alignment = TextAlignmentOptions.Center;
        t.color = color;
        t.rectTransform.sizeDelta = new Vector2(6f, 1f);
        t.sortingOrder = 50;

        go.AddComponent<FloatingText>().text = t;
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * (0.8f * Time.deltaTime);
        var c = text.color;
        c.a = 1f - Mathf.Clamp01((age - Life * 0.5f) / (Life * 0.5f));
        text.color = c;
        if (age >= Life) Destroy(gameObject);
    }
}
