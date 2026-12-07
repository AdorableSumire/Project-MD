using UnityEngine;
using UnityEngine.InputSystem;

// Tab = inventory, K = skills (Esc is handled by GameMenu: it closes these first). Pauses the game while a screen is open.
public class UIScreens : MonoBehaviour
{
    [SerializeField] GameObject inventoryScreen;
    [SerializeField] GameObject skillsScreen;

    public static bool AnyOpen { get; private set; }
    public static bool InventoryOpen { get; private set; }

    void Start() => CloseAll();

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || DialogueUI.IsOpen || ChoiceUI.IsOpen || GameMenu.Paused) return;
        if (kb.tabKey.wasPressedThisFrame) Toggle(inventoryScreen);
        if (kb.kKey.wasPressedThisFrame) Toggle(skillsScreen);
    }

    public void Toggle(GameObject screen)
    {
        bool open = !screen.activeSelf;
        CloseAll();
        screen.SetActive(open);
        SetOpen(open);
    }

    // Opens a screen without toggling (used by the tab buttons).
    public void Show(GameObject screen)
    {
        CloseAll();
        screen.SetActive(true);
        SetOpen(true);
    }

    public void CloseAll()
    {
        if (inventoryScreen) inventoryScreen.SetActive(false);
        if (skillsScreen) skillsScreen.SetActive(false);
        SetOpen(false);
    }

    void SetOpen(bool open)
    {
        AnyOpen = open;
        InventoryOpen = open && inventoryScreen && inventoryScreen.activeSelf;
        Time.timeScale = open ? 0f : 1f;
    }

    void OnDisable()
    {
        AnyOpen = false;
        InventoryOpen = false;
        Time.timeScale = 1f;
    }
}
