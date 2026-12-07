using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The title menu from the UI design (PLAY / NEW GAME / OPTIONS / QUIT GAME, plus the Options,
// quit confirmation and "generating world" screens).
//   Main Menu mode: shown at start in the MainMenu scene.
//   Pause mode:     hidden in-game; Esc opens it (without PLAY) and pauses the game.
//                   Esc again goes back a screen, or resumes from the main list.
public class GameMenu : MonoBehaviour
{
    public enum Mode { MainMenu, Pause }

    [SerializeField] Mode mode = Mode.MainMenu;
    [SerializeField] string gameScene = "SampleScene";
    [SerializeField] string menuScene = "MainMenu";
    [Tooltip("Shortest time the loading screen stays up (seconds).")]
    [SerializeField] float minLoadingTime = 1.5f;

    [Header("Screens")]
    [SerializeField] GameObject visual;
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject quitPanel;
    [SerializeField] GameObject loadingPanel;
    [SerializeField] TMP_Text loadingText;

    [Header("Main")]
    [SerializeField] Button playButton;
    [SerializeField] Button newGameButton;
    [SerializeField] Button optionsButton;
    [SerializeField] Button quitButton;

    [Header("Options")]
    [SerializeField] Button backButton;
    [SerializeField] VolumeBar musicBar;
    [SerializeField] VolumeBar sfxBar;
    [SerializeField] MenuButton[] graphicsButtons;   // Low, Medium, High

    [Header("Quit")]
    [SerializeField] Button yesButton;
    [SerializeField] Button noButton;

    public static bool Paused { get; private set; }

    GameObject current;
    bool loading;
    UIScreens screens;

    void Awake()
    {
        playButton.onClick.AddListener(() => LoadGame("GENERATING WORLD"));
        newGameButton.onClick.AddListener(() => LoadGame("CREATING WORLD"));
        optionsButton.onClick.AddListener(() => Show(optionsPanel));
        quitButton.onClick.AddListener(() => Show(quitPanel));
        backButton.onClick.AddListener(() => Show(mainPanel));
        noButton.onClick.AddListener(() => Show(mainPanel));
        yesButton.onClick.AddListener(Quit);

        musicBar.ValueChanged += v => GameSettings.Music = v;
        sfxBar.ValueChanged += v => GameSettings.Sfx = v;
        for (int i = 0; i < graphicsButtons.Length; i++)
        {
            int level = i;
            graphicsButtons[i].GetComponent<Button>().onClick.AddListener(() => SetGraphics(level));
        }

        // In-game there is nothing to "continue" into, so PLAY is left out.
        playButton.gameObject.SetActive(mode == Mode.MainMenu);
        screens = FindAnyObjectByType<UIScreens>();
    }

    void Start()
    {
        if (mode == Mode.MainMenu) Open();
        else Close();
    }

    void OnDestroy()
    {
        if (Paused) { Paused = false; Time.timeScale = 1f; }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) HandleEscape();
    }

    public void HandleEscape()
    {
        if (loading) return;
        if (visual.activeSelf)
        {
            if (current != mainPanel) Show(mainPanel);
            else if (mode == Mode.Pause) Close();
            return;
        }

        // In-game: Esc first closes the inventory / skills screen, then opens the pause menu.
        if (DialogueUI.IsOpen || ChoiceUI.IsOpen) return;
        if (UIScreens.AnyOpen) { if (screens) screens.CloseAll(); return; }
        Open();
    }

    public void Open()
    {
        visual.SetActive(true);
        Show(mainPanel);
        if (mode == Mode.Pause) { Paused = true; Time.timeScale = 0f; }
    }

    public void Close()
    {
        visual.SetActive(false);
        current = null;
        if (Paused) { Paused = false; Time.timeScale = 1f; }
    }

    void Show(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        optionsPanel.SetActive(panel == optionsPanel);
        quitPanel.SetActive(panel == quitPanel);
        loadingPanel.SetActive(panel == loadingPanel);
        current = panel;
        if (panel == optionsPanel) RefreshOptions();
    }

    void RefreshOptions()
    {
        musicBar.Value = GameSettings.Music;
        sfxBar.Value = GameSettings.Sfx;
        for (int i = 0; i < graphicsButtons.Length; i++)
            graphicsButtons[i].Selected = i == GameSettings.Graphics;
    }

    void SetGraphics(int level)
    {
        GameSettings.Graphics = level;
        RefreshOptions();
    }

    void LoadGame(string message)
    {
        if (!loading) StartCoroutine(Load(gameScene, message));
    }

    void Quit()
    {
        if (mode == Mode.Pause)
        {
            // Quitting from the pause menu goes back to the title screen.
            if (!loading) StartCoroutine(Load(menuScene, null));
            return;
        }
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    IEnumerator Load(string scene, string message)
    {
        loading = true;
        Paused = false;
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(message))
        {
            SceneManager.LoadScene(scene);
            yield break;
        }

        Show(loadingPanel);
        var op = SceneManager.LoadSceneAsync(scene);
        op.allowSceneActivation = false;
        float start = Time.unscaledTime;
        while (op.progress < 0.9f || Time.unscaledTime - start < minLoadingTime)
        {
            int dots = 1 + (int)((Time.unscaledTime - start) * 3f) % 3;
            if (loadingText) loadingText.text = message + new string('.', dots);
            yield return null;
        }
        op.allowSceneActivation = true;
    }
}
