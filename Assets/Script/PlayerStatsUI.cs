using System.Globalization;
using TMPro;
using UnityEngine;

// Pushes PlayerStats into the HUD health bar, the inventory info text and the skills screen.
// Every field is optional.
public class PlayerStatsUI : MonoBehaviour
{
    [SerializeField] FillBar healthBar;

    [Header("Inventory screen")]
    [SerializeField] TMP_Text inventoryName;
    [SerializeField] TMP_Text resourcesText;
    [SerializeField] TMP_Text loveText;

    [Header("Skills screen")]
    [SerializeField] TMP_Text skillsName;
    [SerializeField] TMP_Text levelText;
    [SerializeField] SegmentBar farming, mining, fishing, forging, mastery;

    PlayerStats stats;

    void OnEnable()
    {
        stats = PlayerStats.Instance;
        if (stats == null) stats = FindAnyObjectByType<PlayerStats>();
        if (stats == null) return;
        stats.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (stats != null) stats.OnChanged -= Refresh;
    }

    void Refresh()
    {
        if (stats == null) return;
        string name = string.IsNullOrWhiteSpace(stats.playerName) ? "      " : $" {stats.playerName} ";
        string gold = stats.gold.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.');

        if (healthBar) healthBar.Set(stats.health, stats.maxHealth);
        if (inventoryName) inventoryName.text = $"Name: [{name}]";
        if (resourcesText) resourcesText.text = $"Current Resources: {gold}g";
        if (loveText) loveText.text = $"Total love points: {(stats.lovePoints > 0 ? stats.lovePoints.ToString() : "")}";
        if (skillsName) skillsName.text = $"Name: [{name}]";
        if (levelText) levelText.text = $"LEVEL: {stats.level}";
        if (farming) farming.Set(stats.farming);
        if (mining) mining.Set(stats.mining);
        if (fishing) fishing.Set(stats.fishing);
        if (forging) forging.Set(stats.forging);
        if (mastery) mastery.Set(stats.mastery);
    }
}
