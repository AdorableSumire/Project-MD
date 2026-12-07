using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ChoiceUI : MonoBehaviour
{
    public static ChoiceUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }

    [SerializeField] GameObject box;
    [SerializeField] Button leftButton, rightButton;
    [SerializeField] TMP_Text leftText, rightText;

    void Awake()
    {
        Instance = this;
        box.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instance == this) { Instance = null; IsOpen = false; }
    }

    public void Show(string left, string right, Action<int> onPick)
    {
        leftText.text = left;
        rightText.text = right;
        leftButton.onClick.RemoveAllListeners();
        rightButton.onClick.RemoveAllListeners();
        leftButton.onClick.AddListener(() => Pick(0, onPick));
        rightButton.onClick.AddListener(() => Pick(1, onPick));
        box.SetActive(true);
        IsOpen = true;
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(leftButton.gameObject);
    }

    void Pick(int i, Action<int> onPick)
    {
        box.SetActive(false);
        IsOpen = false;
        onPick?.Invoke(i);
    }
}
