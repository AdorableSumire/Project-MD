using System;
using UnityEngine;

// Player-facing numbers shown by the HUD, inventory and skills screens.
public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    public string playerName = "";
    public int gold = 60000;
    public int lovePoints = 0;
    public int level = 2;

    [Header("Health")]
    public float maxHealth = 100f;
    public float health = 100f;

    [Header("Skills (0-10)")]
    [Range(0, 10)] public int farming = 7;
    [Range(0, 10)] public int mining = 7;
    [Range(0, 10)] public int fishing = 7;
    [Range(0, 10)] public int forging = 7;
    [Range(0, 10)] public int mastery = 7;

    public event Action OnChanged;

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnValidate() => OnChanged?.Invoke();

    public void Notify() => OnChanged?.Invoke();

    public void ChangeHealth(float delta)
    {
        health = Mathf.Clamp(health + delta, 0f, maxHealth);
        Notify();
    }

    public void AddGold(int amount)
    {
        gold = Mathf.Max(0, gold + amount);
        Notify();
    }
}
