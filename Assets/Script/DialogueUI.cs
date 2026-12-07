using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }

    [SerializeField] GameObject box;          // the DialogueBox child
    [SerializeField] Image portrait;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] Button continueButton;

    DialogueData current;
    Action onFinished;
    int index;
    int openedFrame;

    void Awake()
    {
        Instance = this;
        continueButton.onClick.AddListener(Next);
        box.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instance == this) { Instance = null; IsOpen = false; }
    }

    public void Play(DialogueData data, Action finished = null)
    {
        if (data == null || data.lines == null || data.lines.Length == 0) { finished?.Invoke(); return; }
        current = data;
        onFinished = finished;
        index = 0;
        bool hasSpeaker = data.speaker != null;
        portrait.sprite = hasSpeaker ? data.speaker.portrait : null;
        portrait.enabled = portrait.sprite != null;
        nameText.text = hasSpeaker ? data.speaker.displayName : "";
        bodyText.text = data.lines[0];
        box.SetActive(true);
        IsOpen = true;
        openedFrame = Time.frameCount;
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }

    void Update()
    {
        // E also advances (Enter/Space/click work through the Continue button).
        var kb = Keyboard.current;
        if (IsOpen && Time.frameCount > openedFrame && kb != null && kb.eKey.wasPressedThisFrame)
            Next();
    }

    void Next()
    {
        if (!IsOpen) return;
        index++;
        if (index < current.lines.Length) { bodyText.text = current.lines[index]; return; }

        box.SetActive(false);
        IsOpen = false;
        var cb = onFinished;
        onFinished = null;
        cb?.Invoke();
    }
}
