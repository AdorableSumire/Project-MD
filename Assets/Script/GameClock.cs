using System;
using TMPro;
using UnityEngine;

// In-game calendar shown in the top-right ("Mon. 5" / "11:40 am").
// Uses scaled time, so it stops while menus pause the game.
public class GameClock : MonoBehaviour
{
    static readonly string[] Days = { "Mon.", "Tue.", "Wed.", "Thu.", "Fri.", "Sat.", "Sun." };

    [Range(0, 6)] public int dayOfWeek = 0;
    public int day = 5;
    [Range(0, 23)] public int hour = 11;
    [Range(0, 59)] public int minute = 40;
    [Tooltip("Game minutes that pass per real second.")]
    public float gameMinutesPerSecond = 1f;

    [SerializeField] TMP_Text dateText;
    [SerializeField] TMP_Text timeText;

    public event Action OnMinute;
    float acc;

    void Start() => Refresh();

    void Update()
    {
        acc += Time.deltaTime * gameMinutesPerSecond;
        if (acc < 1f) return;
        while (acc >= 1f) { acc -= 1f; Advance(); }
        Refresh();
        OnMinute?.Invoke();
    }

    void Advance()
    {
        if (++minute < 60) return;
        minute = 0;
        if (++hour < 24) return;
        hour = 0;
        day++;
        dayOfWeek = (dayOfWeek + 1) % 7;
    }

    public string DateString => $"{Days[dayOfWeek]} {day}";

    public string TimeString
    {
        get
        {
            int h12 = hour % 12 == 0 ? 12 : hour % 12;
            return $"{h12}:{minute:00} {(hour < 12 ? "am" : "pm")}";
        }
    }

    void Refresh()
    {
        if (dateText) dateText.text = DateString;
        if (timeText) timeText.text = TimeString;
    }
}
