using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Player options from the Options screen, saved between sessions (PlayerPrefs).
// Music / SFX are 0..10 (the segment bars); Graphics is 0 = Low, 1 = Medium, 2 = High.
public static class GameSettings
{
    public const int MaxVolume = 10;

    const string MusicKey = "settings.music";
    const string SfxKey = "settings.sfx";
    const string GraphicsKey = "settings.graphics";

    public static event Action Changed;

    public static int Music
    {
        get => PlayerPrefs.GetInt(MusicKey, 7);
        set { PlayerPrefs.SetInt(MusicKey, Mathf.Clamp(value, 0, MaxVolume)); Save(); }
    }

    public static int Sfx
    {
        get => PlayerPrefs.GetInt(SfxKey, 7);
        set { PlayerPrefs.SetInt(SfxKey, Mathf.Clamp(value, 0, MaxVolume)); Save(); }
    }

    public static int Graphics
    {
        get => PlayerPrefs.GetInt(GraphicsKey, 1);
        set { PlayerPrefs.SetInt(GraphicsKey, Mathf.Clamp(value, 0, 2)); ApplyGraphics(); Save(); }
    }

    // 0..1, for audio sources to multiply their volume by.
    public static float MusicVolume => Music / (float)MaxVolume;
    public static float SfxVolume => Sfx / (float)MaxVolume;

    // Low:    half-resolution textures, no anti-aliasing, 30 fps cap.
    // Medium: full textures, FXAA, 60 fps cap.
    // High:   full textures, SMAA (high), no frame cap.
    // If the project has more than one quality level, Low also uses the first and the rest the last.
    public static void ApplyGraphics()
    {
        int g = Graphics;
        int levels = QualitySettings.names.Length;
        if (levels > 1) QualitySettings.SetQualityLevel(g == 0 ? 0 : levels - 1, true);
        QualitySettings.globalTextureMipmapLimit = g == 0 ? 1 : 0;
        Application.targetFrameRate = g == 0 ? 30 : g == 1 ? 60 : -1;
        ApplyCamera();
    }

    static void ApplyCamera()
    {
        var cam = Camera.main;
        if (!cam || !cam.TryGetComponent<UniversalAdditionalCameraData>(out var data)) return;
        int g = Graphics;
        data.antialiasing = g == 0 ? AntialiasingMode.None
                          : g == 1 ? AntialiasingMode.FastApproximateAntialiasing
                          : AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = AntialiasingQuality.High;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        ApplyGraphics();
        SceneManager.sceneLoaded += (_, __) => ApplyCamera();
    }

    static void Save()
    {
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}
