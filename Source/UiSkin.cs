using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace UiAndUiui;

/// <summary>
/// Shared UI drawing primitives for UI and UIUI: dark-glass rounded design language,
/// SDF 9-slice surfaces, dynamic accent colors driven by UiTheme, and crisp supersampled controls.
/// </summary>
public static class UiSkin
{
    public static readonly Color PanelColor = new(0.05490196f, 0.0627451f, 0.07450981f, 0.94f);
    public static readonly Color CardFill = new(1f, 1f, 1f, 0.045f);
    public static readonly Color CardBorder = new(1f, 1f, 1f, 0.09f);
    public static readonly Color FieldFill = new(1f, 1f, 1f, 0.06f);
    public static readonly Color FieldBorder = new(1f, 1f, 1f, 0.12f);
    public static readonly Color GhostBorder = new(1f, 1f, 1f, 0.14f);
    public static readonly Color GhostHover = new(1f, 1f, 1f, 0.10f);

    // Dynamic accent colors updated by UiTheme.ApplyAccent(...)
    public static Color Accent = new(0.34509805f, 0.39607844f, 0.9490196f, 1f);
    public static Color AccentHover = new(0.41960785f, 0.46666667f, 0.9607843f, 1f);
    public static Color AccentSoft = new(0.34509805f, 0.39607844f, 0.9490196f, 0.24f);
    public static Color PrimaryFill = new(0.15f, 0.18f, 0.42f, 0.96f);
    public static Color PrimaryFillHover = new(0.20f, 0.24f, 0.54f, 0.98f);

    public static readonly Color Success = new(0.24f, 0.76f, 0.45f, 1f);
    public static readonly Color SuccessSoft = new(0.24f, 0.76f, 0.45f, 0.18f);

    public static readonly Color Danger = new(0.86f, 0.26f, 0.28f, 0.92f);
    public static readonly Color DangerHover = new(0.95f, 0.31f, 0.31f, 1f);
    public static readonly Color DangerFill = new(0.38f, 0.11f, 0.13f, 0.96f);
    public static readonly Color DangerFillHover = new(0.49f, 0.15f, 0.17f, 0.98f);
    public static readonly Color DangerText = new(0.9411765f, 0.2784314f, 0.2784314f, 1f);

    public static readonly Color TextColor = new(1f, 1f, 1f, 0.92f);
    public static readonly Color TextMuted = new(1f, 1f, 1f, 0.56f);

    // Category 1 (Main Menu & System Dialogs) dynamic accent palette
    public static Color PrimaryHTop = new(96f / 255f, 111f / 255f, 245f / 255f, 1f);
    public static Color PrimaryHBottom = new(78f / 255f, 92f / 255f, 217f / 255f, 1f);
    public static Color PrimaryHHoverTop = new(108f / 255f, 122f / 255f, 1f, 1f);
    public static Color PrimaryHHoverBottom = new(88f / 255f, 102f / 255f, 232f / 255f, 1f);
    public static Color PrimaryHBorder = new(60f / 255f, 71f / 255f, 176f / 255f, 1f);
    public static readonly Color PrimaryHHighlight = new(1f, 1f, 1f, 0.30f);
    public static Color PrimaryHBottomBevel = new(14f / 255f, 18f / 255f, 56f / 255f, 0.42f);
    public static Color PrimaryHBottomBevelPressed = new(14f / 255f, 18f / 255f, 56f / 255f, 0.24f);
    public static Color PrimaryHTextOutline = new(10f / 255f, 14f / 255f, 42f / 255f, 0.85f);
    public static Color PrimaryHTextOutlineSoft = new(10f / 255f, 14f / 255f, 42f / 255f, 0.45f);

    public static readonly Color FlatFill = new(1f, 1f, 1f, 0.035f);
    public static readonly Color FlatFillHover = new(1f, 1f, 1f, 0.085f);
    public static readonly Color FlatBorder = new(1f, 1f, 1f, 0.14f);
    public static readonly Color FlatBorderHover = new(1f, 1f, 1f, 0.24f);
    public static readonly Color VanillaMenuFill = new(22f / 255f, 26f / 255f, 30f / 255f, 0.92f);
    public static readonly Color VanillaMenuFillHover = new(34f / 255f, 40f / 255f, 47f / 255f, 0.96f);
    public static readonly Color VanillaMenuBorder = new(1f, 1f, 1f, 0.16f);
    public static readonly Color VanillaMenuBorderHover = new(1f, 1f, 1f, 0.28f);
    public static readonly Color Variant5Text = new(1f, 1f, 1f, 0.88f);
    public static readonly Color Variant5Shadow = new(0f, 0f, 0f, 0.60f);

    public static readonly Color OptionsPanelFill = new(22f / 255f, 26f / 255f, 29f / 255f, 1f);
    public static readonly Color OptionsPanelBorder = new(1f, 1f, 1f, 0.12f);
    public static Color TabActiveFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.22f);
    public static Color TabActiveBorder = new(107f / 255f, 120f / 255f, 1f, 1f);

    public static readonly Color ExitHoverFill = new(0.88f, 0.24f, 0.26f, 0.12f);
    public static readonly Color ExitHoverBorder = new(0.92f, 0.34f, 0.34f, 0.55f);
    public static readonly Color ExitHoverIcon = new(0.96f, 0.42f, 0.42f, 1f);

    // Dialog_Options Close X (contour & soft shimmer)
    public static readonly Color CloseInnerGray = new(154f / 255f, 159f / 255f, 166f / 255f, 1f);
    public static readonly Color CloseInnerHoverGray = new(216f / 255f, 220f / 255f, 224f / 255f, 1f);
    public static readonly Color CloseBurgundyDark = new(66f / 255f, 22f / 255f, 29f / 255f, 1f);
    public static readonly Color CloseBurgundyLightA = new(201f / 255f, 80f / 255f, 98f / 255f, 1f);
    public static readonly Color CloseBurgundyLightB = new(184f / 255f, 66f / 255f, 84f / 255f, 1f);

    // Checkbox Variant 4 (44x44 supersampled textures)
    public static readonly Color CheckOffFill = new(168f / 255f, 52f / 255f, 66f / 255f, 0.20f);
    public static readonly Color CheckOffBorder = new(196f / 255f, 74f / 255f, 88f / 255f, 0.65f);
    public static readonly Color CheckOffMark = new(226f / 255f, 125f / 255f, 138f / 255f, 1f);
    public static readonly Color CheckOnFill = new(46f / 255f, 160f / 255f, 95f / 255f, 0.24f);
    public static readonly Color CheckOnBorder = new(76f / 255f, 201f / 255f, 123f / 255f, 0.72f);
    public static readonly Color CheckOnMark = new(121f / 255f, 230f / 255f, 160f / 255f, 1f);

    // Category 1 FloatMenu Variant 1
    public static readonly Color FloatMenuFill = new(20f / 255f, 24f / 255f, 28f / 255f, 0.98f);
    public static readonly Color FloatMenuBorder = new(1f, 1f, 1f, 0.15f);
    public static readonly Color FloatMenuItemText = new(1f, 1f, 1f, 0.84f);
    public static readonly Color FloatMenuItemHover = new(1f, 1f, 1f, 0.09f);
    public static readonly Color FloatMenuItemDisabled = new(1f, 1f, 1f, 0.36f);
    public static Color FloatMenuDot = new(107f / 255f, 120f / 255f, 1f, 1f);

    // Soft accent button
    public static Color ModListBtnFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.20f);
    public static Color ModListBtnBorder = new(107f / 255f, 120f / 255f, 1f, 0.80f);
    public static Color ModListBtnHoverFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.30f);
    public static Color ModListBtnHoverBorder = new(132f / 255f, 144f / 255f, 1f, 1f);

    // Page_ModsConfig search field, mod list rows & preview banner
    public static readonly Color SearchFieldFill = new(1f, 1f, 1f, 0.04f);
    public static readonly Color SearchFieldBorder = new(1f, 1f, 1f, 0.14f);
    public static Color SearchFieldFocusBorder = new(107f / 255f, 120f / 255f, 1f, 0.70f);
    public static Color ModRowSelectedFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.18f);
    public static Color ModRowSelectedBorder = new(107f / 255f, 120f / 255f, 1f, 0.55f);
    public static readonly Color ModRowHoverFill = new(1f, 1f, 1f, 0.06f);
    public static readonly Color ModRowDraggedFill = new(1f, 1f, 1f, 0.045f);
    public static readonly Color PreviewBannerBorder = new(1f, 1f, 1f, 0.10f);

    // Category 1 Destructive confirmation button
    public static readonly Color DestructiveBtnFill = new(168f / 255f, 52f / 255f, 66f / 255f, 0.16f);
    public static readonly Color DestructiveBtnBorder = new(196f / 255f, 74f / 255f, 88f / 255f, 0.55f);
    public static readonly Color DestructiveBtnHoverFill = new(215f / 255f, 75f / 255f, 90f / 255f, 0.30f);
    public static readonly Color DestructiveBtnHoverBorder = new(226f / 255f, 96f / 255f, 110f / 255f, 0.85f);
    public static readonly Color DestructiveBtnText = new(1f, 220f / 255f, 224f / 255f, 0.96f);

    // Category 1 HorizontalSlider
    public static readonly Color SliderRailFill = new(37f / 255f, 42f / 255f, 47f / 255f, 1f);
    public static readonly Color SliderRailBorder = new(1f, 1f, 1f, 0.14f);
    public static Color SliderRailFillActive = new(96f / 255f, 111f / 255f, 245f / 255f, 0.72f);
    public static Color SliderHandleBorder = new(107f / 255f, 120f / 255f, 1f, 0.75f);
    public static Color SliderHandleBorderHover = new(107f / 255f, 120f / 255f, 1f, 1f);

    // Card / Menu palette (shared with addons)
    public static readonly Color LoginCardFill = new(22f / 255f, 26f / 255f, 29f / 255f, 0.94f);
    public static readonly Color LoginCardBorder = new(1f, 1f, 1f, 0.11f);
    public static readonly Color AccountBarFill = new(1f, 1f, 1f, 0.03f);
    public static readonly Color AccountBarBorder = new(1f, 1f, 1f, 0.10f);
    public static Color AvatarBadgeFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.28f);
    public static Color AvatarBadgeBorder = new(107f / 255f, 120f / 255f, 1f, 0.60f);
    public static readonly Color CompactLogoutFill = new(1f, 1f, 1f, 0.04f);
    public static readonly Color CompactLogoutHoverFill = new(1f, 1f, 1f, 0.10f);
    public static readonly Color CompactLogoutBorder = new(1f, 1f, 1f, 0.10f);
    public static readonly Color CompactLogoutHoverBorder = new(1f, 1f, 1f, 0.22f);
    public static readonly Color PrimaryHDisabledFill = new(1f, 1f, 1f, 0.06f);
    public static readonly Color PrimaryHDisabledBorder = new(1f, 1f, 1f, 0.10f);
    public static readonly Color PrimaryHDisabledText = new(1f, 1f, 1f, 0.38f);
    public static readonly Color VersionBannerFill = new(185f / 255f, 52f / 255f, 66f / 255f, 0.16f);
    public static readonly Color VersionBannerBorder = new(215f / 255f, 78f / 255f, 92f / 255f, 0.42f);
    public static readonly Color VersionBannerText = new(242f / 255f, 141f / 255f, 152f / 255f, 1f);
    public static readonly Color MenuExitHoverFill = new(185f / 255f, 55f / 255f, 70f / 255f, 0.22f);
    public static readonly Color MenuExitHoverBorder = new(215f / 255f, 80f / 255f, 95f / 255f, 0.55f);
    public static readonly Color MenuExitHoverText = new(1f, 213f / 255f, 218f / 255f, 1f);

    // Shared accent derivatives for addons
    public static Color LogoStarCore = new(166f / 255f, 176f / 255f, 1f, 1f);
    public static Color LogoStarMid = new(110f / 255f, 123f / 255f, 1f, 1f);
    public static Color LogoStarEdge = new(73f / 255f, 86f / 255f, 200f / 255f, 1f);
    public static Color LogoSandboxText = new(154f / 255f, 165f / 255f, 1f, 1f);
    public static readonly Color LogoSandboxShadow = new(0f, 0f, 0f, 0.90f);

    public static Color SandboxBtnFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.16f);
    public static Color SandboxBtnBorder = new(107f / 255f, 120f / 255f, 1f, 0.75f);
    public static readonly Color SandboxBtnText = new(1f, 1f, 1f, 0.90f);
    public static Color SandboxBtnHoverFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.28f);
    public static Color SandboxBtnHoverBorder = new(132f / 255f, 144f / 255f, 1f, 1f);

    public const int CornerRadius = 8;
    private const int Variant5CompactSmallSize = 13;
    private const int Variant5CompactTinySize = 11;

    private static readonly Dictionary<int, Texture2D> RoundedCache = new();
    private static readonly Dictionary<FlatSurfaceKey, Texture2D> FlatSurfaceCache = new();
    private static readonly Dictionary<GradientSurfaceKey, Texture2D> GradientSurfaceCache = new();
    private static readonly Dictionary<TextStyleKey, GUIStyle> TextStyleCache = new();
    private static readonly Dictionary<InputStyleKey, GUIStyle> InputStyleCache = new();
    private static readonly Texture2D?[] CheckboxTexCache = new Texture2D?[4];
    private static readonly Texture2D?[] RadioTexCache = new Texture2D?[4];
    private static GUIStyle? _fieldStyle;
    private static GUIStyle? _variant5FieldStyle;
    private static GUIStyle? _searchFieldStyle;
    private static Texture2D? _gearIcon;
    private static Texture2D? _exitDoorIcon;
    private static Texture2D? _powerExitIcon;
    private static Texture2D? _refreshIcon;
    private static Texture2D? _closeCrossInnerTex;
    private static Texture2D? _closeOutlineBaseTex;
    private static Texture2D? _closeOutlineWaveATex;
    private static Texture2D? _closeOutlineWaveBTex;
    private static Texture2D? _dotIcon;
    private static GUIStyle? _trackedLabelStyle;
    private static int _trackedLabelFontSize;
    private static FontStyle _trackedLabelFontStyle;

    private readonly record struct FlatSurfaceKey(int Radius, uint FillRgba, uint BorderRgba);
    private readonly record struct GradientSurfaceKey(int Height, int Radius, int State);
    private readonly record struct TextStyleKey(GameFont Font, int FontSize, FontStyle FontStyle, TextAnchor Anchor, bool WordWrap);
    private readonly record struct InputStyleKey(GameFont Font, bool Multiline, bool ReadOnly);

    public static Texture2D GearIcon => _gearIcon ??= BuildGearIconTexture();
    public static Texture2D ExitDoorIcon => _exitDoorIcon ??= BuildExitDoorIconTexture();
    public static Texture2D PowerExitIcon => _powerExitIcon ??= BuildPowerExitIconTexture();
    public static Texture2D RefreshIcon => _refreshIcon ??= BuildRefreshIconTexture();
    public static Texture2D DotIcon => _dotIcon ??= BuildDotIconTexture();

    public static void InvalidateAccentCaches()
    {
        foreach (var tex in GradientSurfaceCache.Values)
        {
            if (tex != null)
            {
                UnityEngine.Object.Destroy(tex);
            }
        }
        GradientSurfaceCache.Clear();

        for (var i = 0; i < RadioTexCache.Length; i++)
        {
            if (RadioTexCache[i] != null)
            {
                UnityEngine.Object.Destroy(RadioTexCache[i]);
                RadioTexCache[i] = null;
            }
        }

        InputStyleCache.Clear();

        // Cap FlatSurfaceCache growth when dragging color sliders live.
        if (FlatSurfaceCache.Count > 180)
        {
            foreach (var tex in FlatSurfaceCache.Values)
            {
                if (tex != null)
                {
                    UnityEngine.Object.Destroy(tex);
                }
            }
            FlatSurfaceCache.Clear();
        }
    }

    public static void DrawPanel(Rect rect, int radius = CornerRadius)
    {
        DrawRounded(rect, radius, GhostBorder);
        DrawRounded(GenUI.ContractedBy(rect, 1f), Mathf.Max(1, radius - 1), PanelColor);
    }

    public static void DrawCard(Rect rect, int radius = CornerRadius)
    {
        DrawRounded(rect, radius, CardBorder);
        DrawRounded(GenUI.ContractedBy(rect, 1f), Mathf.Max(1, radius - 1), CardFill);
    }

    public static void DrawFieldBox(Rect rect, bool focused, bool enabled = true)
    {
        var border = !enabled ? new Color(1f, 1f, 1f, 0.06f) : (focused ? Accent : FieldBorder);
        DrawRounded(rect, CornerRadius, border);
        DrawRounded(GenUI.ContractedBy(rect, focused ? 2f : 1f), CornerRadius - 1, FieldFill);
    }

    public static bool PrimaryButton(Rect rect, string label, bool enabled = true, GameFont font = GameFont.Small)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.10f)
            : (hover ? AccentHover : Accent);
        var fill = !enabled
            ? new Color(1f, 1f, 1f, 0.06f)
            : (hover ? PrimaryFillHover : PrimaryFill);

        DrawRounded(rect, CornerRadius, border);
        DrawRounded(GenUI.ContractedBy(rect, 1f), CornerRadius - 1, fill);
        DrawLabelWithShadow(rect, label, TextAnchor.MiddleCenter, enabled ? Color.white : TextMuted, font);
        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool DangerButton(Rect rect, string label, bool enabled = true, GameFont font = GameFont.Small)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.10f)
            : (hover ? DangerHover : Danger);
        var fill = !enabled
            ? new Color(1f, 1f, 1f, 0.06f)
            : (hover ? DangerFillHover : DangerFill);

        DrawRounded(rect, CornerRadius, border);
        DrawRounded(GenUI.ContractedBy(rect, 1f), CornerRadius - 1, fill);
        DrawLabelWithShadow(rect, label, TextAnchor.MiddleCenter, enabled ? Color.white : TextMuted, font);
        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool GhostButton(Rect rect, string label, bool active = false, bool enabled = true, Color? borderOverride = null, GameFont font = GameFont.Small)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var border = borderOverride ?? (active ? Accent : GhostBorder);
        var fill = active
            ? (hover ? new Color(Accent.r, Accent.g, Accent.b, 0.30f) : AccentSoft)
            : (hover ? GhostHover : new Color(0.055f, 0.063f, 0.075f, 0.72f));

        DrawRounded(rect, CornerRadius, border);
        DrawRounded(GenUI.ContractedBy(rect, 1f), CornerRadius - 1, fill);
        DrawLabel(rect, label, TextAnchor.MiddleCenter, enabled ? (active ? Color.white : TextColor) : TextMuted, font);
        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool CloseButton(Rect rect)
    {
        var hover = Mouse.IsOver(rect);
        DrawRounded(rect, 6, hover ? new Color(1f, 1f, 1f, 0.14f) : CardBorder);
        DrawRounded(GenUI.ContractedBy(rect, 1f), 5, hover ? new Color(0.90f, 0.28f, 0.28f, 0.75f) : new Color(1f, 1f, 1f, 0.04f));
        DrawLabel(rect, "×", TextAnchor.MiddleCenter, hover ? Color.white : TextMuted, GameFont.Medium);
        return Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static string TextField(Rect rect, string value, string placeholder, string controlName, bool enabled = true)
    {
        var focused = enabled && string.Equals(GUI.GetNameOfFocusedControl(), controlName, StringComparison.Ordinal);
        DrawFieldBox(rect, focused, enabled);

        var style = GetFieldStyle();
        var color = enabled ? TextColor : TextMuted;
        style.normal.textColor = color;
        style.focused.textColor = color;
        style.hover.textColor = color;
        style.active.textColor = color;

        var inner = new Rect(rect.x + 2f, rect.y + 1f, Mathf.Max(0f, rect.width - 4f), Mathf.Max(0f, rect.height - 2f));
        var prevEnabled = GUI.enabled;
        GUI.enabled = enabled;
        GUI.SetNextControlName(controlName);
        var next = GUI.TextField(inner, value ?? string.Empty, style) ?? string.Empty;
        GUI.enabled = prevEnabled;

        if (string.IsNullOrEmpty(next) && !focused && !string.IsNullOrEmpty(placeholder))
        {
            DrawLabel(new Rect(rect.x + 12f, rect.y, Mathf.Max(0f, rect.width - 24f), rect.height), placeholder, TextAnchor.MiddleLeft, TextMuted, GameFont.Small);
        }

        return next;
    }

    public static void Checkbox(Rect rect, string label, ref bool value, string? tooltip = null)
    {
        var boxSize = 18f;
        var boxRect = new Rect(rect.x, rect.y + Mathf.Round((rect.height - boxSize) * 0.5f), boxSize, boxSize);
        var hover = Mouse.IsOver(rect);

        DrawRounded(boxRect, 5, value ? Accent : (hover ? TextMuted : GhostBorder));
        if (!value)
        {
            DrawRounded(GenUI.ContractedBy(boxRect, 1f), 4, FieldFill);
        }
        else
        {
            DrawRounded(GenUI.ContractedBy(boxRect, 4f), 2, Color.white);
        }

        var textRect = new Rect(boxRect.xMax + 10f, rect.y, Mathf.Max(0f, rect.width - boxSize - 10f), rect.height);
        DrawLabel(textRect, label, TextAnchor.MiddleLeft, hover ? Color.white : TextColor, GameFont.Small);

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        if (Widgets.ButtonInvisible(rect, doMouseoverSound: true))
        {
            value = !value;
        }
    }

    public static string Category1TextField(
        Rect rect,
        string value,
        string placeholder,
        string controlName,
        bool enabled = true,
        int maxLength = -1)
    {
        var focused = enabled && string.Equals(GUI.GetNameOfFocusedControl(), controlName, StringComparison.Ordinal);
        DrawFlatFieldBox(rect, focused, enabled);

        if (!enabled)
        {
            DrawLabelVariant5(
                new Rect(rect.x + 12f, rect.y, Mathf.Max(0f, rect.width - 24f), rect.height),
                value ?? string.Empty,
                TextAnchor.MiddleLeft,
                TextMuted,
                GameFont.Small);
            return value ?? string.Empty;
        }

        var style = GetVariant5FieldStyle();
        style.normal.textColor = Variant5Text;
        style.focused.textColor = Variant5Text;
        style.hover.textColor = Variant5Text;
        style.active.textColor = Variant5Text;

        var inner = new Rect(rect.x + 2f, rect.y + 1f, Mathf.Max(0f, rect.width - 4f), Mathf.Max(0f, rect.height - 2f));
        GUI.SetNextControlName(controlName);
        var next = maxLength > 0
            ? (GUI.TextField(inner, value ?? string.Empty, maxLength, style) ?? string.Empty)
            : (GUI.TextField(inner, value ?? string.Empty, style) ?? string.Empty);

        if (string.IsNullOrEmpty(next) && !focused && !string.IsNullOrEmpty(placeholder))
        {
            DrawLabelVariant5(
                new Rect(rect.x + 12f, rect.y, Mathf.Max(0f, rect.width - 24f), rect.height),
                placeholder,
                TextAnchor.MiddleLeft,
                TextMuted,
                GameFont.Small);
        }

        return next;
    }

    public static void Category1Checkbox(
        Rect rect,
        string label,
        ref bool value,
        string? tooltip = null,
        bool disabled = false)
    {
        var hover = !disabled && Mouse.IsOver(rect);
        CheckboxVariant4(rect.x, rect.y + (rect.height - 24f) * 0.5f, value, disabled, 24f, hover);

        var textRect = new Rect(rect.x + 30f, rect.y, Mathf.Max(0f, rect.width - 30f), rect.height);
        DrawLabelVariant5(
            textRect,
            label,
            TextAnchor.MiddleLeft,
            disabled ? TextMuted : (hover ? Color.white : Variant5Text),
            GameFont.Small);

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        if (!disabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true))
        {
            value = !value;
            if (value)
            {
                SoundDefOf.Checkbox_TurnedOn.PlayOneShotOnCamera();
            }
            else
            {
                SoundDefOf.Checkbox_TurnedOff.PlayOneShotOnCamera();
            }
        }
    }

    public static void DrawBadge(Rect rect, string text, Color fill, Color textColor, GameFont font = GameFont.Tiny)
    {
        DrawRounded(rect, 6, fill);
        DrawLabel(rect, text, TextAnchor.MiddleCenter, textColor, font);
    }

    public static void DrawLabelWithShadow(Rect rect, string text, TextAnchor anchor, Color color, GameFont font = GameFont.Small)
    {
        var shadowRect = new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height);
        DrawLabel(shadowRect, text, anchor, new Color(0f, 0f, 0f, 0.75f), font);
        DrawLabel(rect, text, anchor, color, font);
    }

    public static void DrawLabel(Rect rect, string text, TextAnchor anchor, Color color, GameFont font = GameFont.Small)
    {
        var prevFont = Text.Font;
        var prevAnchor = Text.Anchor;
        var prevWrap = Text.WordWrap;
        var prevColor = GUI.color;

        Text.Font = font;
        Text.Anchor = anchor;
        Text.WordWrap = false;
        GUI.color = color;
        Widgets.Label(rect, text ?? string.Empty);

        GUI.color = prevColor;
        Text.Font = prevFont;
        Text.Anchor = prevAnchor;
        Text.WordWrap = prevWrap;
    }

    public static void DrawLabelEllipses(Rect rect, string text, TextAnchor anchor, Color color, GameFont font = GameFont.Small)
    {
        var prevFont = Text.Font;
        var prevAnchor = Text.Anchor;
        var prevWrap = Text.WordWrap;
        var prevColor = GUI.color;

        Text.Font = font;
        Text.Anchor = anchor;
        Text.WordWrap = false;
        GUI.color = color;
        Widgets.LabelEllipses(rect, text ?? string.Empty);

        GUI.color = prevColor;
        Text.Font = prevFont;
        Text.Anchor = prevAnchor;
        Text.WordWrap = prevWrap;
    }

    public static void DrawLabelWrapped(Rect rect, string text, TextAnchor anchor, Color color, GameFont font = GameFont.Tiny)
    {
        var prevFont = Text.Font;
        var prevAnchor = Text.Anchor;
        var prevWrap = Text.WordWrap;
        var prevColor = GUI.color;

        Text.Font = font;
        Text.Anchor = anchor;
        Text.WordWrap = true;
        GUI.color = color;
        Widgets.Label(rect, text ?? string.Empty);

        GUI.color = prevColor;
        Text.Font = prevFont;
        Text.Anchor = prevAnchor;
        Text.WordWrap = prevWrap;
    }

    public static void DrawRounded(Rect rect, int radius, Color color)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;

        var tex = GetRoundedTexture(radius);
        var prev = GUI.color;
        GUI.color = color;
        DrawNineSlice(rect, tex, radius);
        GUI.color = prev;
    }

    private static Texture2D GetRoundedTexture(int radius)
    {
        var r = Mathf.Clamp(radius, 1, 16);
        if (RoundedCache.TryGetValue(r, out var cached) && cached != null)
        {
            return cached;
        }

        var tex = new Texture2D(32, 32, TextureFormat.ARGB32, false)
        {
            name = "UiAndUiuiRounded" + r,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[32 * 32];
        const float center = 16f;
        var inner = center - r;

        for (var y = 0; y < 32; y++)
        {
            for (var x = 0; x < 32; x++)
            {
                var dx = Mathf.Abs(x + 0.5f - center) - inner;
                var dy = Mathf.Abs(y + 0.5f - center) - inner;
                var dist = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
                           + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
                var alpha = Mathf.Clamp01(0.5f - dist);
                pixels[y * 32 + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        RoundedCache[r] = tex;
        return tex;
    }

    private static GUIStyle GetFieldStyle()
    {
        if (_fieldStyle != null) return _fieldStyle;

        var prevFont = Text.Font;
        Text.Font = GameFont.Small;
        _fieldStyle = new GUIStyle(Text.CurFontStyle)
        {
            padding = new RectOffset(10, 10, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = TextAnchor.MiddleLeft,
            clipping = TextClipping.Clip,
            wordWrap = false,
            richText = false,
            border = new RectOffset(0, 0, 0, 0)
        };
        ClearGuiStyleBackgrounds(_fieldStyle);
        Text.Font = prevFont;
        return _fieldStyle;
    }

    public static GUIStyle GetVariant5FieldStyle()
    {
        if (_variant5FieldStyle != null) return _variant5FieldStyle;

        var prevFont = Text.Font;
        Text.Font = GameFont.Small;
        _variant5FieldStyle = new GUIStyle(Text.CurFontStyle)
        {
            fontStyle = FontStyle.Bold,
            fontSize = Variant5CompactSmallSize,
            padding = new RectOffset(10, 10, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = TextAnchor.MiddleLeft,
            clipping = TextClipping.Clip,
            wordWrap = false,
            richText = false,
            border = new RectOffset(0, 0, 0, 0)
        };
        ClearGuiStyleBackgrounds(_variant5FieldStyle);
        Text.Font = prevFont;
        return _variant5FieldStyle;
    }

    public static GUIStyle GetSearchFieldStyle()
    {
        if (_searchFieldStyle != null) return _searchFieldStyle;

        var prevFont = Text.Font;
        Text.Font = GameFont.Small;
        _searchFieldStyle = new GUIStyle(Text.CurFontStyle)
        {
            fontStyle = FontStyle.Normal,
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = TextAnchor.MiddleLeft,
            clipping = TextClipping.Clip,
            wordWrap = false,
            richText = false,
            border = new RectOffset(0, 0, 0, 0)
        };
        ClearGuiStyleBackgrounds(_searchFieldStyle);
        Text.Font = prevFont;
        return _searchFieldStyle;
    }

    public static GUIStyle GetCategory1InputStyle(GameFont font, bool multiline, bool readOnly)
    {
        var key = new InputStyleKey(font, multiline, readOnly);
        if (InputStyleCache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var prevFont = Text.Font;
        Text.Font = font;
        var normalTex = GetFlatSurfaceTexture(6, SearchFieldFill, SearchFieldBorder);
        var hoverTex = GetFlatSurfaceTexture(6, new Color(1f, 1f, 1f, 0.055f), FlatBorderHover);
        var focusTex = GetFlatSurfaceTexture(6, SearchFieldFill, SearchFieldFocusBorder);
        var textColor = readOnly ? TextMuted : Variant5Text;

        var style = new GUIStyle(Text.CurFontStyle)
        {
            fontStyle = FontStyle.Normal,
            padding = multiline ? new RectOffset(8, 8, 6, 6) : new RectOffset(8, 8, 2, 2),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = multiline ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft,
            clipping = TextClipping.Clip,
            wordWrap = multiline,
            richText = false,
            border = new RectOffset(8, 8, 8, 8)
        };
        style.normal = new GUIStyleState { background = normalTex, textColor = textColor };
        style.hover = new GUIStyleState { background = readOnly ? normalTex : hoverTex, textColor = textColor };
        style.focused = new GUIStyleState { background = readOnly ? normalTex : focusTex, textColor = textColor };
        style.active = new GUIStyleState { background = readOnly ? normalTex : focusTex, textColor = textColor };
        style.onNormal = new GUIStyleState { background = normalTex, textColor = textColor };
        style.onHover = new GUIStyleState { background = readOnly ? normalTex : hoverTex, textColor = textColor };
        style.onFocused = new GUIStyleState { background = readOnly ? normalTex : focusTex, textColor = textColor };
        style.onActive = new GUIStyleState { background = readOnly ? normalTex : focusTex, textColor = textColor };

        Text.Font = prevFont;
        InputStyleCache[key] = style;
        return style;
    }

    private static void ClearGuiStyleBackgrounds(GUIStyle style)
    {
        style.normal = new GUIStyleState();
        style.hover = new GUIStyleState();
        style.active = new GUIStyleState();
        style.focused = new GUIStyleState();
        style.onNormal = new GUIStyleState();
        style.onHover = new GUIStyleState();
        style.onActive = new GUIStyleState();
        style.onFocused = new GUIStyleState();
    }

    public static bool PrimaryButtonH(
        Rect rect,
        string label,
        bool enabled = true,
        bool doMouseoverSound = true,
        TextAnchor anchor = TextAnchor.MiddleCenter) =>
        PrimaryButtonH(rect, label, null, enabled, doMouseoverSound, anchor);

    public static bool PrimaryButtonH(
        Rect rect,
        string label,
        string? subtitle,
        bool enabled = true,
        bool doMouseoverSound = true,
        TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var pressed = hover && Input.GetMouseButton(0);

        if (!enabled)
        {
            DrawFlatSurface(rect, PrimaryHDisabledFill, PrimaryHDisabledBorder, CornerRadius);
        }
        else
        {
            DrawPrimaryHSurface(rect, hover, pressed, CornerRadius);
        }

        if (!string.IsNullOrEmpty(subtitle))
        {
            var topH = Mathf.Round(rect.height * 0.50f);
            var subH = 16f;
            var totalH = topH + subH - 4f;
            var startY = Mathf.Round(rect.y + (rect.height - totalH) * 0.5f) - 1f;

            DrawLabelPrimaryH(
                new Rect(rect.x + 8f, startY, Mathf.Max(0f, rect.width - 16f), topH),
                label,
                TextAnchor.MiddleCenter,
                enabled);

            var subRect = new Rect(rect.x + 8f, startY + topH - 4f, Mathf.Max(0f, rect.width - 16f), subH);
            var subColor = enabled ? new Color(1f, 1f, 1f, 0.78f) : new Color(1f, 1f, 1f, 0.28f);
            DrawText(
                subRect,
                subtitle!,
                11,
                FontStyle.Normal,
                TextAnchor.MiddleCenter,
                subColor,
                wordWrap: false,
                ellipsize: true,
                shadow: enabled);
        }
        else
        {
            DrawLabelPrimaryH(
                new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
                label,
                anchor,
                enabled);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound);
    }

    public static bool SecondaryButtonFlat(
        Rect rect,
        string label,
        bool enabled = true,
        bool doMouseoverSound = true,
        TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(1f, 1f, 1f, 0.02f)
            : (hover ? FlatFillHover : FlatFill);
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.08f)
            : (hover ? FlatBorderHover : FlatBorder);

        DrawFlatSurface(rect, fill, border, CornerRadius);
        DrawLabelVariant5Fit(
            new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
            label,
            anchor,
            enabled ? (hover ? Color.white : Variant5Text) : TextMuted);

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound);
    }

    public static bool SecondaryButtonSolidDark(
        Rect rect,
        string label,
        bool enabled = true,
        bool doMouseoverSound = true,
        TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(22f / 255f, 26f / 255f, 30f / 255f, 0.55f)
            : (hover ? VanillaMenuFillHover : VanillaMenuFill);
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.08f)
            : (hover ? VanillaMenuBorderHover : VanillaMenuBorder);

        DrawFlatSurface(rect, fill, border, CornerRadius);
        DrawLabelVariant5Fit(
            new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
            label,
            anchor,
            enabled ? (hover ? Color.white : Variant5Text) : TextMuted);

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound);
    }

    public static bool AccentSoftButton(
        Rect rect,
        string label,
        bool enabled = true,
        bool doMouseoverSound = true,
        TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(1f, 1f, 1f, 0.03f)
            : (hover ? ModListBtnHoverFill : ModListBtnFill);
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.10f)
            : (hover ? ModListBtnHoverBorder : ModListBtnBorder);

        DrawFlatSurface(rect, fill, border, CornerRadius);
        DrawLabelVariant5Fit(
            new Rect(rect.x + 8f, rect.y, Mathf.Max(0f, rect.width - 16f), rect.height),
            label,
            anchor,
            enabled ? Color.white : TextMuted);

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound);
    }

    public static bool DestructiveDarkButton(
        Rect rect,
        string label,
        bool enabled = true,
        bool doMouseoverSound = true,
        TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(168f / 255f, 52f / 255f, 66f / 255f, 0.08f)
            : (hover ? DestructiveBtnHoverFill : DestructiveBtnFill);
        var border = !enabled
            ? new Color(196f / 255f, 74f / 255f, 88f / 255f, 0.28f)
            : (hover ? DestructiveBtnHoverBorder : DestructiveBtnBorder);

        var prevColor = GUI.color;
        GUI.color = Color.white;
        DrawFlatSurface(rect, fill, border, CornerRadius);
        DrawLabelVariant5Fit(
            new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
            label,
            anchor,
            enabled ? (hover ? Color.white : DestructiveBtnText) : TextMuted);
        GUI.color = prevColor;

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound);
    }

    public static void DrawSliderTrack(Rect railRect, float handleCenterX)
    {
        if (railRect.width <= 1f || railRect.height <= 1f) return;

        var prev = GUI.color;
        var innerX = railRect.x + 1f;
        var innerY = railRect.y + 1f;
        var innerW = Mathf.Max(0f, railRect.width - 2f);
        var innerH = Mathf.Max(0f, railRect.height - 2f);

        GUI.color = SliderRailFill;
        GUI.DrawTexture(new Rect(innerX, innerY, innerW, innerH), BaseContent.WhiteTex);

        var fillRight = Mathf.Clamp(handleCenterX, innerX, innerX + innerW);
        var fillW = fillRight - innerX;
        if (fillW > 0.5f)
        {
            GUI.color = SliderRailFillActive;
            GUI.DrawTexture(new Rect(innerX, innerY, fillW, innerH), BaseContent.WhiteTex);
        }

        DrawOnePixelBorder(railRect, SliderRailBorder);
        GUI.color = prev;
    }

    public static void DrawSliderHandle(Rect handleRect, Texture vanillaHandleTex, bool activeOrHover)
    {
        if (handleRect.width <= 0f || handleRect.height <= 0f) return;

        var prev = GUI.color;
        GUI.color = Color.white;
        GUI.DrawTexture(handleRect, vanillaHandleTex);
        DrawOnePixelBorder(handleRect, activeOrHover ? SliderHandleBorderHover : SliderHandleBorder);
        GUI.color = prev;
    }

    public static void DrawSearchFieldBox(Rect rect, bool focused)
    {
        var border = focused ? SearchFieldFocusBorder : SearchFieldBorder;
        DrawFlatSurface(rect, SearchFieldFill, border, radius: 6);
    }

    public static void DrawOnePixelBorder(Rect rect, Color color)
    {
        if (rect.width <= 1f || rect.height <= 1f || color.a <= 0f) return;

        var prev = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 1f), BaseContent.WhiteTex);
        GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), BaseContent.WhiteTex);
        if (rect.height > 2f)
        {
            GUI.DrawTexture(new Rect(rect.x, rect.y + 1f, 1f, rect.height - 2f), BaseContent.WhiteTex);
            GUI.DrawTexture(new Rect(rect.xMax - 1f, rect.y + 1f, 1f, rect.height - 2f), BaseContent.WhiteTex);
        }
        GUI.color = prev;
    }

    public static void DrawFlatFieldBox(Rect rect, bool focused, bool enabled = true)
    {
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.08f)
            : (focused ? Accent : FlatBorder);
        DrawFlatSurface(rect, FlatFill, border, CornerRadius);
    }

    public static void DrawFlatSurface(Rect rect, Color fill, Color border, int radius = CornerRadius)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;

        var tex = GetFlatSurfaceTexture(radius, fill, border);
        var prev = GUI.color;
        GUI.color = Color.white;
        DrawNineSlice(rect, tex, radius);
        GUI.color = prev;
    }

    public static void DrawPrimaryHSurface(Rect rect, bool hover, bool pressed, int radius = CornerRadius)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;

        var x0 = SnapToPixel(rect.x);
        var y0 = SnapToPixel(rect.y);
        var x3 = SnapToPixel(rect.xMax);
        var y3 = SnapToPixel(rect.yMax);
        var w = x3 - x0;
        var drawH = y3 - y0;
        if (w <= 0f || drawH <= 0f) return;

        var h = Mathf.Clamp(Mathf.RoundToInt(drawH), 12, 128);
        var state = pressed ? 2 : (hover ? 1 : 0);
        var tex = GetGradientSurfaceTexture(h, radius, state);
        var prev = GUI.color;
        GUI.color = Color.white;

        var r = Mathf.Min(radius, Mathf.FloorToInt(Mathf.Min(w, drawH) * 0.5f));
        if (r <= 0 || w <= r * 2f)
        {
            GUI.DrawTexture(new Rect(x0, y0, w, drawH), tex);
        }
        else
        {
            var x1 = SnapToPixel(x0 + r);
            var x2 = SnapToPixel(x3 - r);
            var wL = x1 - x0;
            var wC = x2 - x1;
            var wR = x3 - x2;
            var u = r / 32f;
            var uIn = Mathf.Min(0.45f, (r + 1.5f) / 32f);
            var cIn = 1f - uIn * 2f;

            if (wL > 0f)
            {
                GUI.DrawTextureWithTexCoords(new Rect(x0, y0, wL, drawH), tex, new Rect(0f, 0f, u, 1f));
            }
            if (wC > 0f)
            {
                GUI.DrawTextureWithTexCoords(new Rect(x1, y0, wC, drawH), tex, new Rect(uIn, 0f, cIn, 1f));
            }
            if (wR > 0f)
            {
                GUI.DrawTextureWithTexCoords(new Rect(x2, y0, wR, drawH), tex, new Rect(1f - u, 0f, u, 1f));
            }
        }

        GUI.color = prev;
    }

    public static void DrawLabelPrimaryH(Rect rect, string text, TextAnchor anchor = TextAnchor.MiddleCenter, bool enabled = true)
    {
        var raw = text ?? string.Empty;
        var style = GetBoldStyle(GameFont.Small, 0, anchor, wordWrap: false);
        if (style.CalcSize(new GUIContent(raw)).x > rect.width + 0.5f)
        {
            var compactStyle = GetBoldStyle(GameFont.Small, Variant5CompactSmallSize, anchor, wordWrap: false);
            style = compactStyle.CalcSize(new GUIContent(raw)).x <= rect.width + 0.5f
                ? compactStyle
                : GetBoldStyle(GameFont.Small, Variant5CompactTinySize + 1, anchor, wordWrap: false);
        }
        var display = ClampText(style, raw, rect.width);

        var prevColor = GUI.color;
        if (enabled)
        {
            GUI.color = PrimaryHTextOutlineSoft;
            GUI.Label(new Rect(rect.x - 1f, rect.y, rect.width, rect.height), display, style);
            GUI.Label(new Rect(rect.x + 1f, rect.y, rect.width, rect.height), display, style);
            GUI.Label(new Rect(rect.x, rect.y - 1f, rect.width, rect.height), display, style);

            GUI.color = PrimaryHTextOutline;
            GUI.Label(new Rect(rect.x, rect.y + 1f, rect.width, rect.height), display, style);

            GUI.color = Color.white;
        }
        else
        {
            GUI.color = new Color(0f, 0f, 0f, 0.30f);
            GUI.Label(new Rect(rect.x, rect.y + 1f, rect.width, rect.height), display, style);
            GUI.color = PrimaryHDisabledText;
        }

        GUI.Label(rect, display, style);
        GUI.color = prevColor;
    }

    public static void DrawText(
        Rect rect,
        string text,
        int fontSize,
        FontStyle fontStyle,
        TextAnchor anchor,
        Color color,
        bool wordWrap = false,
        bool ellipsize = false,
        bool shadow = false)
    {
        var style = GetTextStyle(GameFont.Small, fontSize, fontStyle, anchor, wordWrap);
        var raw = text ?? string.Empty;
        var display = ellipsize && !wordWrap ? ClampText(style, raw, rect.width) : raw;

        var prevColor = GUI.color;
        if (shadow)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.55f * color.a);
            GUI.Label(new Rect(rect.x, rect.y + 1f, rect.width, rect.height), display, style);
        }

        GUI.color = color;
        GUI.Label(rect, display, style);
        GUI.color = prevColor;
    }

    public static float MeasureTextWidth(string text, int fontSize, FontStyle fontStyle = FontStyle.Normal)
    {
        var style = GetTextStyle(GameFont.Small, fontSize, fontStyle, TextAnchor.MiddleLeft, wordWrap: false);
        return style.CalcSize(new GUIContent(text ?? string.Empty)).x;
    }

    public static float CalcCustomWrappedHeight(string text, float width, int fontSize, FontStyle fontStyle = FontStyle.Normal)
    {
        if (string.IsNullOrEmpty(text) || width <= 4f) return 0f;
        var style = GetTextStyle(GameFont.Small, fontSize, fontStyle, TextAnchor.UpperLeft, wordWrap: true);
        return style.CalcHeight(new GUIContent(text), width);
    }

    public static void DrawLabelVariant5(
        Rect rect,
        string text,
        TextAnchor anchor = TextAnchor.MiddleCenter,
        Color? colorOverride = null,
        GameFont font = GameFont.Small,
        bool ellipsize = true)
    {
        var fontSize = font switch
        {
            GameFont.Tiny => Variant5CompactTinySize,
            GameFont.Small => Variant5CompactSmallSize,
            GameFont.Medium => 19,
            _ => Variant5CompactSmallSize
        };
        var style = GetBoldStyle(font, fontSize, anchor, wordWrap: false);
        var raw = text ?? string.Empty;
        var display = ellipsize ? ClampText(style, raw, rect.width) : raw;

        var prevColor = GUI.color;
        GUI.color = Variant5Shadow;
        GUI.Label(new Rect(rect.x, rect.y + 1f, rect.width, rect.height), display, style);

        GUI.color = colorOverride ?? Variant5Text;
        GUI.Label(rect, display, style);
        GUI.color = prevColor;
    }

    public static void DrawLabelVariant5Fit(
        Rect rect,
        string text,
        TextAnchor anchor = TextAnchor.MiddleCenter,
        Color? colorOverride = null)
    {
        var raw = text ?? string.Empty;
        var smallStyle = GetBoldStyle(GameFont.Small, Variant5CompactSmallSize, anchor, wordWrap: false);
        var width = smallStyle.CalcSize(new GUIContent(raw)).x;
        var font = width <= rect.width + 0.5f ? GameFont.Small : GameFont.Tiny;
        DrawLabelVariant5(rect, raw, anchor, colorOverride, font, ellipsize: true);
    }

    public static void DrawLabelMenuItem(
        Rect rect,
        string text,
        Color color,
        bool bold,
        GameFont font = GameFont.Small)
    {
        var style = GetTextStyle(font, 0, bold ? FontStyle.Bold : FontStyle.Normal, TextAnchor.MiddleLeft, wordWrap: false);
        var display = ClampText(style, text ?? string.Empty, rect.width);

        var prevColor = GUI.color;
        GUI.color = color;
        GUI.Label(rect, display, style);
        GUI.color = prevColor;
    }

    public static bool OptionsCloseButton(Rect windowRect)
    {
        const float hitSize = 18f;
        const float margin = 4f;
        var hitRect = new Rect(windowRect.xMax - hitSize - margin, windowRect.y + margin, hitSize, hitSize);
        var hover = Mouse.IsOver(hitRect);

        var visualSize = hover ? 24f * 1.08f : 24f;
        var visualRect = new Rect(
            hitRect.center.x - visualSize * 0.5f,
            hitRect.center.y - visualSize * 0.5f,
            visualSize,
            visualSize);

        EnsureCloseCrossTextures();

        var phase = Time.realtimeSinceStartup * (2f * Mathf.PI / 7.5f);
        var sA = 0.5f + 0.5f * Mathf.Sin(phase);
        var sB = 0.5f + 0.5f * Mathf.Sin(phase + 2.15f);

        var prev = GUI.color;

        var baseCol = CloseBurgundyDark;
        baseCol.a = hover ? 0.96f : 0.82f;
        GUI.color = baseCol;
        GUI.DrawTexture(visualRect, _closeOutlineBaseTex, ScaleMode.StretchToFill, alphaBlend: true);

        var waveACol = Color.Lerp(CloseBurgundyDark, CloseBurgundyLightA, sA);
        waveACol.a = (hover ? 0.96f : 0.78f) * (0.40f + 0.60f * sA);
        GUI.color = waveACol;
        GUI.DrawTexture(visualRect, _closeOutlineWaveATex, ScaleMode.StretchToFill, alphaBlend: true);

        var waveBCol = Color.Lerp(CloseBurgundyDark, CloseBurgundyLightB, sB);
        waveBCol.a = (hover ? 0.96f : 0.78f) * (0.40f + 0.60f * sB);
        GUI.color = waveBCol;
        GUI.DrawTexture(visualRect, _closeOutlineWaveBTex, ScaleMode.StretchToFill, alphaBlend: true);

        GUI.color = hover ? CloseInnerHoverGray : CloseInnerGray;
        GUI.DrawTexture(visualRect, _closeCrossInnerTex, ScaleMode.StretchToFill, alphaBlend: true);

        GUI.color = prev;
        return Widgets.ButtonInvisible(hitRect, doMouseoverSound: true);
    }

    public static void CheckboxVariant4(float x, float y, bool active, bool disabled, float slotSize, bool rowHover)
    {
        const float boxSize = 22f;
        var offset = (slotSize - boxSize) * 0.5f;
        var boxRect = new Rect(Mathf.Round(x + offset), Mathf.Round(y + offset), boxSize, boxSize);
        var hover = !disabled && (rowHover || Mouse.IsOver(boxRect));
        var tex = GetCheckboxTexture(active, hover);

        var prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, disabled ? 0.45f : 1f);
        GUI.DrawTexture(boxRect, tex, ScaleMode.StretchToFill, alphaBlend: true);
        GUI.color = prev;
    }

    public static void RadioButtonVariant1(float x, float y, bool chosen, bool disabled, bool rowHover)
    {
        const float slotSize = 24f;
        const float circleSize = 20f;
        var offset = (slotSize - circleSize) * 0.5f;
        var circleRect = new Rect(Mathf.Round(x + offset), Mathf.Round(y + offset), circleSize, circleSize);
        var hover = !disabled && (rowHover || Mouse.IsOver(circleRect));
        var tex = GetRadioTexture(chosen, hover);

        var prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, disabled ? 0.45f : 1f);
        GUI.DrawTexture(circleRect, tex, ScaleMode.StretchToFill, alphaBlend: true);
        GUI.color = prev;
    }

    public static void DrawCategory1Tab(Rect rect, string label, bool selected, bool hover, Color? labelColor = null)
    {
        if (rect.width <= 2f || rect.height <= 2f) return;

        var surfaceRect = new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f);
        var fill = selected
            ? TabActiveFill
            : (hover ? FlatFillHover : FlatFill);
        var border = selected
            ? TabActiveBorder
            : (hover ? FlatBorderHover : FlatBorder);

        DrawFlatSurface(surfaceRect, fill, border, radius: 6);
        DrawLabelVariant5Fit(
            new Rect(surfaceRect.x + 6f, surfaceRect.y, Mathf.Max(0f, surfaceRect.width - 12f), surfaceRect.height),
            label ?? string.Empty,
            TextAnchor.MiddleCenter,
            labelColor ?? (selected || hover ? Color.white : Variant5Text));
    }

    public static void DrawTitleBanner(Rect rect)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;
        DrawFlatSurface(rect, AccountBarFill, AccountBarBorder, radius: 6);
    }

    public static void DrawAltRowBackground(Rect rect)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;
        Widgets.DrawBoxSolid(rect, new Color(1f, 1f, 1f, 0.03f));
    }

    public static void DrawCategory1ProgressBar(Rect rect, float fraction)
    {
        if (rect.width <= 1f || rect.height <= 1f) return;

        var prev = GUI.color;
        var innerX = rect.x + 1f;
        var innerY = rect.y + 1f;
        var innerW = Mathf.Max(0f, rect.width - 2f);
        var innerH = Mathf.Max(0f, rect.height - 2f);

        GUI.color = SliderRailFill;
        GUI.DrawTexture(new Rect(innerX, innerY, innerW, innerH), BaseContent.WhiteTex);

        var clamped = Mathf.Clamp01(fraction);
        if (clamped > 0.001f && innerW > 0.5f)
        {
            GUI.color = SliderRailFillActive;
            GUI.DrawTexture(new Rect(innerX, innerY, innerW * clamped, innerH), BaseContent.WhiteTex);
        }

        DrawOnePixelBorder(rect, SliderRailBorder);
        GUI.color = prev;
    }

    public static void DrawSoftWindowShadow(Rect rect, int radius = CornerRadius, float alpha = 1f)
    {
        if (alpha <= 0.01f || rect.width <= 0f || rect.height <= 0f) return;

        DrawRounded(new Rect(rect.x - 5f, rect.y - 2f, rect.width + 10f, rect.height + 12f), radius + 4, new Color(0f, 0f, 0f, 0.14f * alpha));
        DrawRounded(new Rect(rect.x - 3f, rect.y - 1f, rect.width + 6f, rect.height + 8f), radius + 2, new Color(0f, 0f, 0f, 0.22f * alpha));
        DrawRounded(new Rect(rect.x - 1f, rect.y + 1f, rect.width + 2f, rect.height + 4f), radius + 1, new Color(0f, 0f, 0f, 0.28f * alpha));
    }

    public static void DrawTrackedTextRightAligned(
        Rect rect,
        string text,
        int fontSize,
        FontStyle fontStyle,
        float letterSpacing,
        Color color,
        Color shadowColor)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var style = GetTrackedStyle(fontSize, fontStyle);
        var widths = new float[text.Length];
        var totalWidth = 0f;
        var content = new GUIContent();
        for (var i = 0; i < text.Length; i++)
        {
            content.text = text[i].ToString();
            var w = style.CalcSize(content).x;
            widths[i] = w;
            totalWidth += w;
            if (i > 0)
            {
                totalWidth += letterSpacing;
            }
        }

        var prevColor = GUI.color;
        var startX = rect.xMax - totalWidth;

        GUI.color = shadowColor;
        var cx = startX;
        for (var i = 0; i < text.Length; i++)
        {
            var chStr = text[i].ToString();
            GUI.Label(new Rect(cx, rect.y + 1f, widths[i] + 4f, rect.height), chStr, style);
            cx += widths[i] + letterSpacing;
        }

        GUI.color = color;
        cx = startX;
        for (var i = 0; i < text.Length; i++)
        {
            var chStr = text[i].ToString();
            GUI.Label(new Rect(cx, rect.y, widths[i] + 4f, rect.height), chStr, style);
            cx += widths[i] + letterSpacing;
        }

        GUI.color = prevColor;
    }

    private static GUIStyle GetTrackedStyle(int fontSize, FontStyle fontStyle)
    {
        if (_trackedLabelStyle != null && _trackedLabelFontSize == fontSize && _trackedLabelFontStyle == fontStyle)
        {
            return _trackedLabelStyle;
        }

        var baseStyle = GetTextStyle(GameFont.Small, fontSize, fontStyle, TextAnchor.MiddleLeft, wordWrap: false);
        var style = new GUIStyle(baseStyle)
        {
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            clipping = TextClipping.Overflow
        };
        _trackedLabelStyle = style;
        _trackedLabelFontSize = fontSize;
        _trackedLabelFontStyle = fontStyle;
        return style;
    }

    private static GUIStyle GetBoldStyle(GameFont font, int fontSize, TextAnchor anchor, bool wordWrap) =>
        GetTextStyle(font, fontSize, FontStyle.Bold, anchor, wordWrap);

    private static GUIStyle GetTextStyle(GameFont font, int fontSize, FontStyle fontStyle, TextAnchor anchor, bool wordWrap)
    {
        var key = new TextStyleKey(font, fontSize, fontStyle, anchor, wordWrap);
        if (TextStyleCache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var prevFont = Text.Font;
        Text.Font = font;
        var style = new GUIStyle(Text.CurFontStyle)
        {
            fontStyle = fontStyle,
            alignment = anchor,
            wordWrap = wordWrap,
            richText = false,
            clipping = TextClipping.Clip
        };
        if (fontSize > 0)
        {
            style.fontSize = fontSize;
        }
        style.normal.textColor = Color.white;
        style.hover.textColor = Color.white;
        style.active.textColor = Color.white;
        style.focused.textColor = Color.white;
        Text.Font = prevFont;

        TextStyleCache[key] = style;
        return style;
    }

    private static string ClampText(GUIStyle style, string text, float maxWidth)
    {
        if (string.IsNullOrEmpty(text) || maxWidth <= 8f) return text;
        if (style.CalcSize(new GUIContent(text)).x <= maxWidth) return text;

        const string ellipsis = "...";
        var lo = 0;
        var hi = text.Length;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) / 2;
            var candidate = text.Substring(0, mid) + ellipsis;
            if (style.CalcSize(new GUIContent(candidate)).x <= maxWidth)
            {
                lo = mid;
            }
            else
            {
                hi = mid - 1;
            }
        }

        return lo <= 0 ? ellipsis : text.Substring(0, lo) + ellipsis;
    }

    private static float SnapToPixel(float v)
    {
        var scale = Prefs.UIScale;
        if (scale <= 0.01f) scale = 1f;
        return Mathf.Round(v * scale) / scale;
    }

    private static void DrawNineSlice(Rect rect, Texture2D tex, int radius)
    {
        var x0 = SnapToPixel(rect.x);
        var y0 = SnapToPixel(rect.y);
        var x3 = SnapToPixel(rect.xMax);
        var y3 = SnapToPixel(rect.yMax);
        var w = x3 - x0;
        var h = y3 - y0;
        if (w <= 0f || h <= 0f) return;

        var r = Mathf.Min(radius, Mathf.FloorToInt(Mathf.Min(w, h) * 0.5f));
        if (r <= 0 || w <= r * 2f || h <= r * 2f)
        {
            GUI.DrawTexture(new Rect(x0, y0, w, h), tex);
            return;
        }

        var x1 = SnapToPixel(x0 + r);
        var x2 = SnapToPixel(x3 - r);
        var y1 = SnapToPixel(y0 + r);
        var y2 = SnapToPixel(y3 - r);
        var wL = x1 - x0;
        var wC = x2 - x1;
        var wR = x3 - x2;
        var hT = y1 - y0;
        var hC = y2 - y1;
        var hB = y3 - y2;

        var u = r / 32f;
        var v = u;
        var uIn = Mathf.Min(0.45f, (r + 1.5f) / 32f);
        var cIn = 1f - uIn * 2f;

        if (wL > 0f && hT > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x0, y0, wL, hT), tex, new Rect(0f, 1f - v, u, v));
        if (wR > 0f && hT > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x2, y0, wR, hT), tex, new Rect(1f - u, 1f - v, u, v));
        if (wL > 0f && hB > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x0, y2, wL, hB), tex, new Rect(0f, 0f, u, v));
        if (wR > 0f && hB > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x2, y2, wR, hB), tex, new Rect(1f - u, 0f, u, v));

        if (wC > 0f && hT > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x1, y0, wC, hT), tex, new Rect(uIn, 1f - v, cIn, v));
        if (wC > 0f && hB > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x1, y2, wC, hB), tex, new Rect(uIn, 0f, cIn, v));
        if (wL > 0f && hC > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x0, y1, wL, hC), tex, new Rect(0f, uIn, u, cIn));
        if (wR > 0f && hC > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x2, y1, wR, hC), tex, new Rect(1f - u, uIn, u, cIn));
        if (wC > 0f && hC > 0f)
            GUI.DrawTextureWithTexCoords(new Rect(x1, y1, wC, hC), tex, new Rect(uIn, uIn, cIn, cIn));
    }

    private static uint PackColor(Color c)
    {
        Color32 c32 = c;
        return ((uint)c32.r << 24) | ((uint)c32.g << 16) | ((uint)c32.b << 8) | c32.a;
    }

    private static Texture2D GetFlatSurfaceTexture(int radius, Color fill, Color border)
    {
        var r = Mathf.Clamp(radius, 1, 15);
        var key = new FlatSurfaceKey(r, PackColor(fill), PackColor(border));
        if (FlatSurfaceCache.TryGetValue(key, out var cached) && cached != null)
        {
            return cached;
        }

        var tex = new Texture2D(32, 32, TextureFormat.ARGB32, false)
        {
            name = $"UiAndUiuiFlatSurface_{r}",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[32 * 32];
        const float center = 16f;
        var inner = center - r;

        for (var y = 0; y < 32; y++)
        {
            for (var x = 0; x < 32; x++)
            {
                var dx = Mathf.Abs(x + 0.5f - center) - inner;
                var dy = Mathf.Abs(y + 0.5f - center) - inner;
                var sd = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
                         + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
                var d = -sd;
                var outerAlpha = Mathf.Clamp01(d + 0.5f);
                if (outerAlpha <= 0f)
                {
                    pixels[y * 32 + x] = new Color32(0, 0, 0, 0);
                    continue;
                }

                var borderFactor = Mathf.Clamp01(1.5f - d);
                var c = Color.Lerp(fill, border, borderFactor);
                c.a *= outerAlpha;
                pixels[y * 32 + x] = c;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        FlatSurfaceCache[key] = tex;
        return tex;
    }

    private static Texture2D GetGradientSurfaceTexture(int height, int radius, int state)
    {
        var r = Mathf.Clamp(radius, 1, 15);
        var key = new GradientSurfaceKey(height, r, state);
        if (GradientSurfaceCache.TryGetValue(key, out var cached) && cached != null)
        {
            return cached;
        }

        var tex = new Texture2D(32, height, TextureFormat.ARGB32, false)
        {
            name = $"UiAndUiuiPrimaryH_{height}_{state}",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pressed = state == 2;
        var hover = state == 1;
        var topColor = pressed
            ? Color.Lerp(PrimaryHHoverTop, PrimaryHHoverBottom, 0.35f)
            : (hover ? PrimaryHHoverTop : PrimaryHTop);
        var bottomColor = pressed ? PrimaryHHoverBottom : (hover ? PrimaryHHoverBottom : PrimaryHBottom);
        var highlightAlpha = pressed ? 0.16f : PrimaryHHighlight.a;
        var bevelColor = pressed ? PrimaryHBottomBevelPressed : PrimaryHBottomBevel;
        var bevelLimit = pressed ? 2.5f : 3.5f;

        var pixels = new Color32[32 * height];
        const float halfW = 16f;
        var halfH = height * 0.5f;
        var effR = Mathf.Min(r, Mathf.FloorToInt(Mathf.Min(32, height) * 0.5f));
        var innerX = halfW - effR;
        var innerY = halfH - effR;

        for (var y = 0; y < height; y++)
        {
            var py = y + 0.5f;
            var t = Mathf.Clamp01((height - 1 - y) / (float)Mathf.Max(1, height - 1));
            var baseFill = Color.Lerp(topColor, bottomColor, t);
            var topArc = Mathf.Clamp01((py - (height - effR)) / Mathf.Max(1f, effR * 0.5f));
            var bottomArc = Mathf.Clamp01((effR - py) / Mathf.Max(1f, effR * 0.5f));

            for (var x = 0; x < 32; x++)
            {
                var px = x + 0.5f;
                var dx = Mathf.Abs(px - halfW) - innerX;
                var dy = Mathf.Abs(py - halfH) - innerY;
                var sd = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
                         + Mathf.Min(Mathf.Max(dx, dy), 0f) - effR;
                var d = -sd;
                var outerAlpha = Mathf.Clamp01(d + 0.5f);
                if (outerAlpha <= 0f)
                {
                    pixels[y * 32 + x] = new Color32(0, 0, 0, 0);
                    continue;
                }

                var inner = baseFill;
                var topRim = Mathf.Clamp01(d - 0.5f) * Mathf.Clamp01(2.5f - d) * topArc;
                if (topRim > 0f)
                {
                    inner = Color.Lerp(inner, Color.white, highlightAlpha * topRim);
                }

                var bottomRim = Mathf.Clamp01(d - 0.5f) * Mathf.Clamp01(bevelLimit - d) * bottomArc;
                if (bottomRim > 0f)
                {
                    inner = Color.Lerp(inner, new Color(bevelColor.r, bevelColor.g, bevelColor.b, 1f), bevelColor.a * bottomRim);
                }

                var borderFactor = Mathf.Clamp01(1.5f - d);
                var finalColor = Color.Lerp(inner, PrimaryHBorder, borderFactor);
                finalColor.a = outerAlpha;
                pixels[y * 32 + x] = finalColor;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        GradientSurfaceCache[key] = tex;
        return tex;
    }

    private static Texture2D BuildGearIconTexture()
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = "UiAndUiuiGearIcon",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        const float half = size * 0.5f;
        const float sector = Mathf.PI / 4f;

        for (var y = 0; y < size; y++)
        {
            var ny = (y + 0.5f) / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var nx = (x + 0.5f) / half - 1f;
                var r = Mathf.Sqrt(nx * nx + ny * ny);
                var theta = Mathf.Atan2(ny, nx);
                var localTheta = theta - sector * Mathf.Round(theta / sector);
                var qx = r * Mathf.Cos(localTheta);
                var qy = Mathf.Abs(r * Mathf.Sin(localTheta));

                var ringDist = Mathf.Max(r - 0.57f, 0.23f - r);

                var bx = Mathf.Abs(qx - 0.60f) - 0.16f;
                var by = qy - 0.115f;
                var toothDist = Mathf.Sqrt(Mathf.Max(bx, 0f) * Mathf.Max(bx, 0f) + Mathf.Max(by, 0f) * Mathf.Max(by, 0f))
                                + Mathf.Min(Mathf.Max(bx, by), 0f) - 0.03f;

                var d = Mathf.Min(ringDist, toothDist);
                var alpha = Mathf.Clamp01(0.5f - d * half);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D BuildExitDoorIconTexture()
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = "UiAndUiuiExitDoorIcon",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        const float half = size * 0.5f;
        const float stroke = 0.082f;

        for (var y = 0; y < size; y++)
        {
            var py = (y + 0.5f) / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var px = (x + 0.5f) / half - 1f;
                var p = new Vector2(px, py);

                var d = SdSegment(p, new Vector2(-0.60f, -0.60f), new Vector2(-0.60f, 0.60f));
                d = Mathf.Min(d, SdSegment(p, new Vector2(-0.60f, 0.60f), new Vector2(-0.12f, 0.60f)));
                d = Mathf.Min(d, SdSegment(p, new Vector2(-0.60f, -0.60f), new Vector2(-0.12f, -0.60f)));

                d = Mathf.Min(d, SdSegment(p, new Vector2(-0.22f, 0f), new Vector2(0.64f, 0f)));
                d = Mathf.Min(d, SdSegment(p, new Vector2(0.64f, 0f), new Vector2(0.30f, 0.34f)));
                d = Mathf.Min(d, SdSegment(p, new Vector2(0.64f, 0f), new Vector2(0.30f, -0.34f)));

                var alpha = Mathf.Clamp01(0.5f - (d - stroke) * half);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D BuildPowerExitIconTexture()
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = "UiAndUiuiPowerExitIcon",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        const float half = size * 0.5f;
        const float radius = 0.54f;
        const float stroke = 0.095f;
        const float gapAngle = 0.64f;
        var capLeft = new Vector2(-radius * Mathf.Sin(gapAngle), radius * Mathf.Cos(gapAngle));
        var capRight = new Vector2(radius * Mathf.Sin(gapAngle), radius * Mathf.Cos(gapAngle));
        var stemA = new Vector2(0f, 0.08f);
        var stemB = new Vector2(0f, 0.72f);

        for (var y = 0; y < size; y++)
        {
            var ny = (y + 0.5f) / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var nx = (x + 0.5f) / half - 1f;
                var p = new Vector2(nx, ny);

                var d = SdSegment(p, stemA, stemB);

                var angleFromTop = Mathf.Atan2(Mathf.Abs(nx), ny);
                float arcDist;
                if (angleFromTop >= gapAngle)
                {
                    arcDist = Mathf.Abs(p.magnitude - radius);
                }
                else
                {
                    arcDist = Mathf.Min((p - capLeft).magnitude, (p - capRight).magnitude);
                }

                d = Mathf.Min(d, arcDist);
                var alpha = Mathf.Clamp01(0.5f - (d - stroke) * half);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D BuildRefreshIconTexture()
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = "UiAndUiuiRefreshIcon",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        const float half = size * 0.5f;
        const float radius = 0.52f;
        const float stroke = 0.095f;

        const float tailAngle = 1.88f;
        const float tipAngle = 0.72f;
        var tailCap = new Vector2(radius * Mathf.Sin(tailAngle), radius * Mathf.Cos(tailAngle));
        var tipPoint = new Vector2(radius * Mathf.Sin(tipAngle), radius * Mathf.Cos(tipAngle));
        var tangent = new Vector2(Mathf.Cos(tipAngle), -Mathf.Sin(tipAngle));
        var radial = new Vector2(Mathf.Sin(tipAngle), Mathf.Cos(tipAngle));
        var arrowTip = tipPoint + tangent * 0.05f;
        var arrowBack = tipPoint - tangent * 0.21f;
        var wingOut = arrowBack + radial * 0.22f;
        var wingIn = arrowBack - radial * 0.22f;

        for (var y = 0; y < size; y++)
        {
            var ny = (y + 0.5f) / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var nx = (x + 0.5f) / half - 1f;
                var p = new Vector2(nx, ny);

                var ang = Mathf.Atan2(nx, ny);
                if (ang < 0f) ang += 2f * Mathf.PI;

                float arcDist;
                if (ang > tipAngle && ang < tailAngle)
                {
                    arcDist = Mathf.Min((p - tipPoint).magnitude, (p - tailCap).magnitude);
                }
                else
                {
                    arcDist = Mathf.Abs(p.magnitude - radius);
                }

                var d = Mathf.Min(arcDist, SdSegment(p, arrowTip, wingOut));
                d = Mathf.Min(d, SdSegment(p, arrowTip, wingIn));

                var alpha = Mathf.Clamp01(0.5f - (d - stroke) * half);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }

    private static float SdSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var pa = p - a;
        var ba = b - a;
        var denom = Vector2.Dot(ba, ba);
        var h = denom > 1e-6f ? Mathf.Clamp01(Vector2.Dot(pa, ba) / denom) : 0f;
        return (pa - ba * h).magnitude;
    }

    private static Texture2D GetCheckboxTexture(bool active, bool hover)
    {
        var idx = (active ? 2 : 0) | (hover ? 1 : 0);
        var cached = CheckboxTexCache[idx];
        if (cached != null) return cached;

        const int size = 44;
        const float half = size * 0.5f;
        const float radius = 12f;
        const float borderPx = 3.0f;
        const float inner = half - radius;

        var fill = active ? CheckOnFill : CheckOffFill;
        var border = active ? CheckOnBorder : CheckOffBorder;
        if (hover)
        {
            fill.a = Mathf.Clamp01(fill.a + 0.08f);
            border.a = Mathf.Clamp01(border.a + 0.15f);
        }

        var markColor = active ? CheckOnMark : CheckOffMark;

        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = $"UiAndUiuiCheckbox_{idx}",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        for (var y = 0; y < size; y++)
        {
            var py = y + 0.5f;
            var ny = py / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var px = x + 0.5f;
                var nx = px / half - 1f;

                var dx = Mathf.Abs(px - half) - inner;
                var dy = Mathf.Abs(py - half) - inner;
                var sd = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
                         + Mathf.Min(Mathf.Max(dx, dy), 0f) - radius;
                var d = -sd;
                var outerAlpha = Mathf.Clamp01(d + 0.5f);
                if (outerAlpha <= 0f)
                {
                    pixels[y * size + x] = new Color32(0, 0, 0, 0);
                    continue;
                }

                var borderFactor = Mathf.Clamp01(borderPx + 0.5f - d);
                var bg = Color.Lerp(fill, border, borderFactor);
                bg.a *= outerAlpha;

                var p = new Vector2(nx, ny);
                float symDist;
                const float symStroke = 0.072f;
                if (active)
                {
                    symDist = Mathf.Min(
                        SdSegment(p, new Vector2(-0.34f, 0.01f), new Vector2(-0.08f, -0.25f)),
                        SdSegment(p, new Vector2(-0.08f, -0.25f), new Vector2(0.36f, 0.27f)));
                }
                else
                {
                    symDist = Mathf.Min(
                        SdSegment(p, new Vector2(-0.27f, -0.27f), new Vector2(0.27f, 0.27f)),
                        SdSegment(p, new Vector2(-0.27f, 0.27f), new Vector2(0.27f, -0.27f)));
                }

                var symAlpha = Mathf.Clamp01(0.5f - (symDist - symStroke) * half);
                if (symAlpha > 0f)
                {
                    var outA = symAlpha + bg.a * (1f - symAlpha);
                    bg = outA > 1e-5f
                        ? new Color(
                            (markColor.r * symAlpha + bg.r * bg.a * (1f - symAlpha)) / outA,
                            (markColor.g * symAlpha + bg.g * bg.a * (1f - symAlpha)) / outA,
                            (markColor.b * symAlpha + bg.b * bg.a * (1f - symAlpha)) / outA,
                            outA)
                        : Color.clear;
                }

                pixels[y * size + x] = bg;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        CheckboxTexCache[idx] = tex;
        return tex;
    }

    private static Texture2D GetRadioTexture(bool chosen, bool hover)
    {
        var idx = (chosen ? 2 : 0) | (hover ? 1 : 0);
        var cached = RadioTexCache[idx];
        if (cached != null) return cached;

        const int size = 44;
        const float half = size * 0.5f;
        const float outerRadius = half - 1f;
        const float ringThickness = 3.0f;
        const float innerDotRadius = 8.4f;

        var fill = chosen ? TabActiveFill : FlatFill;
        var border = chosen ? TabActiveBorder : (hover ? FlatBorderHover : FlatBorder);
        if (hover)
        {
            fill.a = Mathf.Clamp01(fill.a + 0.06f);
        }

        var dotColor = hover ? Color.white : PrimaryHTop;

        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = $"UiAndUiuiRadio_{idx}",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        for (var y = 0; y < size; y++)
        {
            var py = y + 0.5f - half;
            for (var x = 0; x < size; x++)
            {
                var px = x + 0.5f - half;
                var dist = Mathf.Sqrt(px * px + py * py);
                var dFromOuter = outerRadius - dist;
                var outerAlpha = Mathf.Clamp01(dFromOuter + 0.5f);
                if (outerAlpha <= 0f)
                {
                    pixels[y * size + x] = new Color32(0, 0, 0, 0);
                    continue;
                }

                var borderFactor = Mathf.Clamp01(ringThickness + 0.5f - dFromOuter);
                var bg = Color.Lerp(fill, border, borderFactor);
                bg.a *= outerAlpha;

                if (chosen)
                {
                    var dotAlpha = Mathf.Clamp01(innerDotRadius - dist + 0.5f);
                    if (dotAlpha > 0f)
                    {
                        var outA = dotAlpha + bg.a * (1f - dotAlpha);
                        bg = outA > 1e-5f
                            ? new Color(
                                (dotColor.r * dotAlpha + bg.r * bg.a * (1f - dotAlpha)) / outA,
                                (dotColor.g * dotAlpha + bg.g * bg.a * (1f - dotAlpha)) / outA,
                                (dotColor.b * dotAlpha + bg.b * bg.a * (1f - dotAlpha)) / outA,
                                outA)
                            : Color.clear;
                    }
                }

                pixels[y * size + x] = bg;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        RadioTexCache[idx] = tex;
        return tex;
    }

    private static void EnsureCloseCrossTextures()
    {
        if (_closeCrossInnerTex != null &&
            _closeOutlineBaseTex != null &&
            _closeOutlineWaveATex != null &&
            _closeOutlineWaveBTex != null)
        {
            return;
        }

        const int size = 48;
        const float half = size * 0.5f;
        const float arm = 0.44f;
        const float coreStroke = 0.082f;
        const float outlineStroke = 0.155f;

        _closeCrossInnerTex = CreateCloseLayerTexture("UiAndUiuiCloseInner");
        _closeOutlineBaseTex = CreateCloseLayerTexture("UiAndUiuiCloseOutlineBase");
        _closeOutlineWaveATex = CreateCloseLayerTexture("UiAndUiuiCloseOutlineWaveA");
        _closeOutlineWaveBTex = CreateCloseLayerTexture("UiAndUiuiCloseOutlineWaveB");

        var innerPx = new Color32[size * size];
        var basePx = new Color32[size * size];
        var waveAPx = new Color32[size * size];
        var waveBPx = new Color32[size * size];

        for (var y = 0; y < size; y++)
        {
            var py = (y + 0.5f) / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var px = (x + 0.5f) / half - 1f;
                var p = new Vector2(px, py);
                var d = Mathf.Min(
                    SdSegment(p, new Vector2(-arm, -arm), new Vector2(arm, arm)),
                    SdSegment(p, new Vector2(-arm, arm), new Vector2(arm, -arm)));

                var r = Mathf.Sqrt(px * px + py * py);
                var edgeMask = Mathf.Clamp01((0.96f - r) / 0.18f);

                var innerAlpha = Mathf.Clamp01(0.5f - (d - coreStroke) * half);
                var outlineAlpha = Mathf.Clamp01(0.5f - (d - outlineStroke) * half);
                var glowAlpha = Mathf.Exp(-Mathf.Max(0f, d - outlineStroke) * 7.0f) * 0.48f * edgeMask;
                var contourTotal = Mathf.Max(outlineAlpha, glowAlpha);

                var wA = 0.5f + 0.5f * Mathf.Sin(px * 2.4f + py * 1.5f);
                var wB = 0.5f + 0.5f * Mathf.Cos(px * 1.7f - py * 2.5f);

                var idx = y * size + x;
                innerPx[idx] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(innerAlpha * 255f));
                basePx[idx] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(contourTotal * 255f));
                waveAPx[idx] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(contourTotal * wA * 255f));
                waveBPx[idx] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(contourTotal * wB * 255f));
            }
        }

        _closeCrossInnerTex.SetPixels32(innerPx);
        _closeCrossInnerTex.Apply();
        _closeOutlineBaseTex.SetPixels32(basePx);
        _closeOutlineBaseTex.Apply();
        _closeOutlineWaveATex.SetPixels32(waveAPx);
        _closeOutlineWaveATex.Apply();
        _closeOutlineWaveBTex.SetPixels32(waveBPx);
        _closeOutlineWaveBTex.Apply();
    }

    private static Texture2D CreateCloseLayerTexture(string name) => new(48, 48, TextureFormat.ARGB32, false)
    {
        name = name,
        filterMode = FilterMode.Bilinear,
        wrapMode = TextureWrapMode.Clamp
    };

    private static Texture2D BuildDotIconTexture()
    {
        const int size = 16;
        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            name = "UiAndUiuiDotIcon",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        const float half = size * 0.5f;

        for (var y = 0; y < size; y++)
        {
            var py = (y + 0.5f) / half - 1f;
            for (var x = 0; x < size; x++)
            {
                var px = (x + 0.5f) / half - 1f;
                var d = Mathf.Sqrt(px * px + py * py) - 0.72f;
                var alpha = Mathf.Clamp01(0.5f - d * half);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }
}
