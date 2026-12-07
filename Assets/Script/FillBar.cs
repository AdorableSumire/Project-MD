using UnityEngine;
using UnityEngine.UI;

public class FillBar : MonoBehaviour
{
    [SerializeField] Image fill;

    public void Set(float current, float max)
        => fill.fillAmount = Mathf.Clamp01(current / max);
}