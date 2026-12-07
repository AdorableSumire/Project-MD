using UnityEngine;
using UnityEngine.UI;

// A row of blocks (skill / mastery bars). Set(7) lights the first 7 segments.
public class SegmentBar : MonoBehaviour
{
    [SerializeField] Image[] segments;
    [SerializeField] Color filled = new Color(1f, 0.35f, 0.35f);
    [SerializeField] Color empty = new Color(0.94f, 0.66f, 0.6f);

    public void Set(int value)
    {
        for (int i = 0; i < segments.Length; i++)
            if (segments[i]) segments[i].color = i < value ? filled : empty;
    }
}
