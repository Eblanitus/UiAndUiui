using System.Globalization;
using UnityEngine;

namespace UiAndUiui;

public readonly record struct AccentPreset(string Id, string Name, string Hex, Color Color);

public static class UiTheme
{
    public const string DefaultAccentHex = "#E8872C";
    public static readonly Color DefaultAccentColor = new(232f / 255f, 135f / 255f, 44f / 255f, 1f);

    public const string AmityDefaultAccentHex = "#6B78FF";
    public static readonly Color AmityDefaultAccentColor = new(107f / 255f, 120f / 255f, 1f, 1f);

    public static bool IsAmityDefaultActive { get; private set; }
    public static string ActiveDefaultHex => IsAmityDefaultActive ? AmityDefaultAccentHex : DefaultAccentHex;
    public static Color ActiveDefaultColor => IsAmityDefaultActive ? AmityDefaultAccentColor : DefaultAccentColor;

    public static readonly AccentPreset[] Presets =
    {
        new("rim_amber", "Rim Amber", "#E8872C", new Color(232f / 255f, 135f / 255f, 44f / 255f, 1f)),
        new("amity_violet", "Amity Violet", "#6B78FF", new Color(107f / 255f, 120f / 255f, 1f, 1f)),
        new("cobalt_blue", "Cobalt Blue", "#3B82F6", new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f)),
        new("emerald_green", "Emerald Green", "#2EB872", new Color(46f / 255f, 184f / 255f, 114f / 255f, 1f)),
        new("crimson_red", "Crimson Red", "#D94B5A", new Color(217f / 255f, 75f / 255f, 90f / 255f, 1f)),
        new("teal", "Teal", "#26B5B0", new Color(38f / 255f, 181f / 255f, 176f / 255f, 1f)),
        new("monochrome_steel", "Monochrome Steel", "#9AA4B2", new Color(154f / 255f, 164f / 255f, 178f / 255f, 1f))
    };

    public static Color Accent { get; private set; } = DefaultAccentColor;
    public static Color SafeAccent { get; private set; } = DefaultAccentColor;
    public static string CurrentHex { get; private set; } = DefaultAccentHex;

    public static event Action? OnThemeChanged;

    static UiTheme()
    {
        ApplyAccent(DefaultAccentColor, raiseEvent: false);
    }

    public static void EnableAmityDefault()
    {
        IsAmityDefaultActive = true;
    }

    public static void ApplyAccent(Color baseColor) => ApplyAccent(baseColor, raiseEvent: true);

    private static void ApplyAccent(Color baseColor, bool raiseEvent)
    {
        baseColor.a = 1f;
        Accent = baseColor;
        CurrentHex = ToHex(baseColor);

        // Clamp extreme lightness/saturation so white text on primary buttons remains legible.
        Color.RGBToHSV(baseColor, out var h, out var s, out var v);
        var safeV = Mathf.Clamp(v, 0.36f, 0.88f);
        var safeS = Mathf.Clamp(s, 0f, 0.92f);
        var lum = 0.2126f * baseColor.r + 0.7152f * baseColor.g + 0.0722f * baseColor.b;
        if (lum > 0.68f)
        {
            safeV = Mathf.Min(safeV, 0.72f);
        }

        var safe = Color.HSVToRGB(h, safeS, safeV);
        safe.a = 1f;
        SafeAccent = safe;

        var bright = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 0.92f), Mathf.Clamp01(safeV + 0.10f));
        var mid = Color.HSVToRGB(h, safeS, safeV);
        var deep = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.06f), Mathf.Clamp(safeV * 0.86f, 0.20f, 0.82f));
        var hoverTop = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 0.90f), Mathf.Clamp01(safeV + 0.14f));
        var hoverBottom = Color.HSVToRGB(h, safeS, Mathf.Clamp01(safeV * 0.94f));
        var borderDark = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.08f), Mathf.Clamp(safeV * 0.68f, 0.16f, 0.70f));
        var bevelDark = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.10f), Mathf.Clamp(safeV * 0.24f, 0.06f, 0.28f));
        var outlineDark = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.05f), Mathf.Clamp(safeV * 0.18f, 0.04f, 0.22f));
        var fillDark = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.05f), Mathf.Clamp(safeV * 0.45f, 0.14f, 0.48f));
        var fillDarkHover = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.02f), Mathf.Clamp(safeV * 0.56f, 0.18f, 0.58f));
        var softBorderBright = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 0.78f), Mathf.Clamp01(safeV + 0.18f));
        var starCore = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 0.55f), Mathf.Clamp01(Mathf.Max(safeV + 0.16f, 0.88f)));
        var starEdge = Color.HSVToRGB(h, Mathf.Clamp01(safeS * 1.06f), Mathf.Clamp(safeV * 0.76f, 0.22f, 0.80f));

        // Update UiSkin accent palette
        UiSkin.Accent = WithAlpha(mid, 1f);
        UiSkin.AccentHover = WithAlpha(bright, 1f);
        UiSkin.AccentSoft = WithAlpha(mid, 0.24f);
        UiSkin.PrimaryFill = WithAlpha(fillDark, 0.96f);
        UiSkin.PrimaryFillHover = WithAlpha(fillDarkHover, 0.98f);

        UiSkin.PrimaryHTop = WithAlpha(mid, 1f);
        UiSkin.PrimaryHBottom = WithAlpha(deep, 1f);
        UiSkin.PrimaryHHoverTop = WithAlpha(hoverTop, 1f);
        UiSkin.PrimaryHHoverBottom = WithAlpha(hoverBottom, 1f);
        UiSkin.PrimaryHBorder = WithAlpha(borderDark, 1f);
        UiSkin.PrimaryHBottomBevel = WithAlpha(bevelDark, 0.42f);
        UiSkin.PrimaryHBottomBevelPressed = WithAlpha(bevelDark, 0.24f);
        UiSkin.PrimaryHTextOutline = WithAlpha(outlineDark, 0.85f);
        UiSkin.PrimaryHTextOutlineSoft = WithAlpha(outlineDark, 0.45f);

        UiSkin.TabActiveFill = WithAlpha(mid, 0.22f);
        UiSkin.TabActiveBorder = WithAlpha(bright, 1f);
        UiSkin.FloatMenuDot = WithAlpha(bright, 1f);

        UiSkin.ModListBtnFill = WithAlpha(mid, 0.20f);
        UiSkin.ModListBtnBorder = WithAlpha(bright, 0.80f);
        UiSkin.ModListBtnHoverFill = WithAlpha(mid, 0.30f);
        UiSkin.ModListBtnHoverBorder = WithAlpha(softBorderBright, 1f);

        UiSkin.SearchFieldFocusBorder = WithAlpha(bright, 0.70f);
        UiSkin.ModRowSelectedFill = WithAlpha(mid, 0.18f);
        UiSkin.ModRowSelectedBorder = WithAlpha(bright, 0.55f);

        UiSkin.SliderRailFillActive = WithAlpha(mid, 0.72f);
        UiSkin.SliderHandleBorder = WithAlpha(bright, 0.75f);
        UiSkin.SliderHandleBorderHover = WithAlpha(bright, 1f);

        UiSkin.AvatarBadgeFill = WithAlpha(mid, 0.28f);
        UiSkin.AvatarBadgeBorder = WithAlpha(bright, 0.60f);

        UiSkin.LogoStarCore = WithAlpha(starCore, 1f);
        UiSkin.LogoStarMid = WithAlpha(bright, 1f);
        UiSkin.LogoStarEdge = WithAlpha(starEdge, 1f);
        UiSkin.LogoSandboxText = WithAlpha(softBorderBright, 1f);

        UiSkin.SandboxBtnFill = WithAlpha(mid, 0.16f);
        UiSkin.SandboxBtnBorder = WithAlpha(bright, 0.75f);
        UiSkin.SandboxBtnHoverFill = WithAlpha(mid, 0.28f);
        UiSkin.SandboxBtnHoverBorder = WithAlpha(softBorderBright, 1f);

        // Update UiGameSkin accent palette
        UiGameSkin.Accent = WithAlpha(bright, 1f);
        UiGameSkin.PrimaryFill = WithAlpha(mid, 0.24f);
        UiGameSkin.PrimaryHoverFill = WithAlpha(mid, 0.36f);
        UiGameSkin.PrimaryPressedFill = WithAlpha(mid, 0.46f);
        UiGameSkin.PrimaryBorder = WithAlpha(bright, 0.78f);
        UiGameSkin.PrimaryHoverBorder = WithAlpha(bright, 1f);

        UiSkin.InvalidateAccentCaches();

        if (raiseEvent)
        {
            OnThemeChanged?.Invoke();
        }
    }

    public static bool TryParseHex(string? hex, out Color color)
    {
        color = DefaultAccentColor;
        if (string.IsNullOrWhiteSpace(hex))
        {
            return false;
        }

        var trimmed = hex!.Trim();
        if (trimmed.StartsWith('#'))
        {
            trimmed = trimmed.Substring(1);
        }

        if (trimmed.Length != 6)
        {
            return false;
        }

        if (!int.TryParse(trimmed.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) ||
            !int.TryParse(trimmed.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) ||
            !int.TryParse(trimmed.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b))
        {
            return false;
        }

        color = new Color(r / 255f, g / 255f, b / 255f, 1f);
        return true;
    }

    public static string ToHex(Color color)
    {
        var r = Mathf.Clamp(Mathf.RoundToInt(color.r * 255f), 0, 255);
        var g = Mathf.Clamp(Mathf.RoundToInt(color.g * 255f), 0, 255);
        var b = Mathf.Clamp(Mathf.RoundToInt(color.b * 255f), 0, 255);
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    private static Color WithAlpha(Color c, float a) => new(c.r, c.g, c.b, a);
}
