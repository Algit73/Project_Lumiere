using System;
using UnityEngine;

/// <summary>
/// General, player-facing display preferences — font size, dialogue text color, dialogue panel
/// background color — shared across every game, not specific to Find Object. Persisted via
/// PlayerPrefs (unlike FindObjectDifficultyManager, which deliberately resets every launch) since
/// these are genuine accessibility preferences a player would want remembered.
///
/// Applied by SpeechBubbleUI at build time and live via <see cref="OnChanged"/> while a bubble is
/// on screen, so a change made through AccessibilitySettingsUI shows up immediately.
/// </summary>
public static class AccessibilitySettings
{
    private const string FontSizeKey       = "Lumiere_Accessibility_FontSize";
    private const string TextColorKey      = "Lumiere_Accessibility_TextColor";
    private const string BackgroundColorKey = "Lumiere_Accessibility_BackgroundColor";
    private const string OnDeviceVoiceKey  = "Lumiere_Voice_OnDevice"; // older setting, read once to migrate
    private const string VoiceEngineKey    = "Lumiere_Voice_Engine";

    public const float MinFontSize = 12f;
    public const float MaxFontSize = 28f;

    public static float FontSize       { get; private set; } = 16f;
    public static Color TextColor      { get; private set; } = Color.white;
    public static Color BackgroundColor { get; private set; } = new Color(0.08f, 0.08f, 0.14f, 0.93f);
    /// <summary>Name of the selected speech engine (see <see cref="TTSManager.EngineNames"/>). On-device Kitten by default.</summary>
    public static string VoiceEngine { get; private set; } = "kitten";

    /// <summary>Fired whenever any setting changes — SpeechBubbleUI re-applies itself from this.</summary>
    public static event Action OnChanged;

    static AccessibilitySettings() => Load();

    public static void SetFontSize(float size)
    {
        FontSize = Mathf.Clamp(size, MinFontSize, MaxFontSize);
        PlayerPrefs.SetFloat(FontSizeKey, FontSize);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }

    public static void SetTextColor(Color color)
    {
        TextColor = color;
        SaveColor(TextColorKey, color);
        OnChanged?.Invoke();
    }

    public static void SetBackgroundColor(Color color)
    {
        BackgroundColor = color;
        SaveColor(BackgroundColorKey, color);
        OnChanged?.Invoke();
    }

    public static void SetVoiceEngine(string engineName)
    {
        VoiceEngine = engineName;
        PlayerPrefs.SetString(VoiceEngineKey, engineName);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }

    private static void Load()
    {
        if (PlayerPrefs.HasKey(VoiceEngineKey)) VoiceEngine = PlayerPrefs.GetString(VoiceEngineKey);
        else if (PlayerPrefs.HasKey(OnDeviceVoiceKey)) VoiceEngine = PlayerPrefs.GetInt(OnDeviceVoiceKey) == 1 ? "kitten" : "openai";

        if (PlayerPrefs.HasKey(FontSizeKey))
            FontSize = PlayerPrefs.GetFloat(FontSizeKey);

        TextColor       = LoadColor(TextColorKey, TextColor);
        BackgroundColor = LoadColor(BackgroundColorKey, BackgroundColor);
    }

    private static void SaveColor(string key, Color c)
    {
        PlayerPrefs.SetFloat(key + "_r", c.r);
        PlayerPrefs.SetFloat(key + "_g", c.g);
        PlayerPrefs.SetFloat(key + "_b", c.b);
        PlayerPrefs.SetFloat(key + "_a", c.a);
        PlayerPrefs.Save();
    }

    private static Color LoadColor(string key, Color fallback)
    {
        if (!PlayerPrefs.HasKey(key + "_r")) return fallback;
        return new Color(
            PlayerPrefs.GetFloat(key + "_r"),
            PlayerPrefs.GetFloat(key + "_g"),
            PlayerPrefs.GetFloat(key + "_b"),
            PlayerPrefs.GetFloat(key + "_a", 1f));
    }
}
