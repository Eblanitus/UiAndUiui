using System.Text.RegularExpressions;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace UiAndUiui;

/// <summary>
/// Category 2 (Flat Graphite) shared UI primitives for in-game windows and overlays.
/// Strictly flat 0px geometry using dense graphite fills and 1px hairlines,
/// with dynamic accent color driven by UiTheme.
/// </summary>
public static class UiGameSkin
{
    public static readonly Color WindowFill = new(0.075f, 0.085f, 0.098f, 0.92f);
    public static readonly Color FullscreenWindowFill = new(0.075f, 0.085f, 0.098f, 0.97f);
    public static readonly Color WindowBorder = new(1f, 1f, 1f, 0.14f);
    public static readonly Color HeaderFill = new(0.055f, 0.063f, 0.074f, 0.96f);
    public static readonly Color SectionFill = new(1f, 1f, 1f, 0.04f);

    public static readonly Color TableHeaderFill = new(1f, 1f, 1f, 0.035f);
    public static readonly Color RowAltFill = new(1f, 1f, 1f, 0.015f);
    public static readonly Color RowHoverFill = new(1f, 1f, 1f, 0.06f);
    public static readonly Color RowSelectedFill = new(1f, 1f, 1f, 0.13f);
    public static readonly Color RowSelectedStripe = new(1f, 1f, 1f, 0.65f);
    public static readonly Color Divider = new(1f, 1f, 1f, 0.11f);

    // Dynamic accent updated by UiTheme.ApplyAccent(...)
    public static Color Accent = new(107f / 255f, 120f / 255f, 1f, 1f);
    public static Color PrimaryFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.24f);
    public static Color PrimaryHoverFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.36f);
    public static Color PrimaryPressedFill = new(88f / 255f, 101f / 255f, 242f / 255f, 0.46f);
    public static Color PrimaryBorder = new(107f / 255f, 120f / 255f, 1f, 0.78f);
    public static Color PrimaryHoverBorder = new(107f / 255f, 120f / 255f, 1f, 1f);

    // Neutral monochrome controls
    public static readonly Color BtnFill = new(1f, 1f, 1f, 0.06f);
    public static readonly Color BtnHoverFill = new(1f, 1f, 1f, 0.12f);
    public static readonly Color BtnActiveFill = new(1f, 1f, 1f, 0.16f);
    public static readonly Color BtnBorder = new(1f, 1f, 1f, 0.12f);
    public static readonly Color BtnActiveBorder = new(1f, 1f, 1f, 0.34f);

    public static readonly Color FieldFill = new(0.045f, 0.052f, 0.062f, 0.92f);
    public static readonly Color FieldBorder = new(1f, 1f, 1f, 0.14f);
    public static readonly Color FieldFocusBorder = new(1f, 1f, 1f, 0.42f);

    public static readonly Color TextPrimary = new(1f, 1f, 1f, 0.90f);
    public static readonly Color TextSecondary = new(1f, 1f, 1f, 0.68f);
    public static readonly Color TextMuted = new(1f, 1f, 1f, 0.48f);

    public static readonly Color SilverColor = new(226f / 255f, 232f / 255f, 240f / 255f, 1f);
    public static readonly Color Positive = new(110f / 255f, 231f / 255f, 168f / 255f, 1f);
    public static readonly Color Warning = new(245f / 255f, 194f / 255f, 91f / 255f, 1f);
    public static readonly Color Danger = new(242f / 255f, 118f / 255f, 128f / 255f, 1f);

    private static readonly Color QualityAwful = new(176f / 255f, 120f / 255f, 120f / 255f, 1f);
    private static readonly Color QualityPoor = new(196f / 255f, 155f / 255f, 122f / 255f, 1f);
    private static readonly Color QualityNormal = new(216f / 255f, 222f / 255f, 230f / 255f, 1f);
    private static readonly Color QualityGood = Positive;
    private static readonly Color QualityExcellent = new(104f / 255f, 184f / 255f, 1f, 1f);
    private static readonly Color QualityMasterwork = new(192f / 255f, 148f / 255f, 1f, 1f);
    private static readonly Color QualityLegendary = Warning;

    private static readonly Color DestructiveFill = new(185f / 255f, 52f / 255f, 66f / 255f, 0.22f);
    private static readonly Color DestructiveHoverFill = new(185f / 255f, 52f / 255f, 66f / 255f, 0.36f);
    private static readonly Color DestructiveBorder = new(220f / 255f, 88f / 255f, 100f / 255f, 0.60f);

    private static readonly Color ToastErrorFill = new(185f / 255f, 52f / 255f, 66f / 255f, 0.22f);
    private static readonly Color ToastOkFill = new(46f / 255f, 160f / 255f, 95f / 255f, 0.20f);

    private static readonly Dictionary<int, GUIStyle> FieldStyleCache = new();
    private static readonly Dictionary<int, GUIStyle> AreaStyleCache = new();

    public static void DrawWindowFrame(Rect rect, bool fullscreen = false)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;
        Widgets.DrawBoxSolid(rect, fullscreen ? FullscreenWindowFill : WindowFill);
        UiSkin.DrawOnePixelBorder(rect, WindowBorder);
    }

    public static void DrawHeaderBar(Rect headerRect)
    {
        if (headerRect.width <= 2f || headerRect.height <= 2f) return;
        Widgets.DrawBoxSolid(
            new Rect(headerRect.x + 1f, headerRect.y + 1f, headerRect.width - 2f, headerRect.height - 1f),
            HeaderFill);
        Widgets.DrawBoxSolid(new Rect(headerRect.x + 1f, headerRect.yMax - 1f, headerRect.width - 2f, 1f), Divider);
    }

    public static void DrawSection(Rect rect, bool topBorder = false, bool bottomBorder = false)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;
        Widgets.DrawBoxSolid(rect, SectionFill);
        if (topBorder)
        {
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, rect.width, 1f), Divider);
        }
        if (bottomBorder)
        {
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Divider);
        }
    }

    public static void DrawDivider(float x, float y, float width)
    {
        if (width <= 0f) return;
        Widgets.DrawBoxSolid(new Rect(x, y, width, 1f), Divider);
    }

    public static void DrawVerticalDivider(float x, float y, float height)
    {
        if (height <= 0f) return;
        Widgets.DrawBoxSolid(new Rect(x, y, 1f, height), Divider);
    }

    public static bool HeaderTab(Rect rect, string label, bool active, int? badgeCount = null, bool enabled = true)
    {
        var hover = enabled && Mouse.IsOver(rect);
        if (active)
        {
            Widgets.DrawBoxSolid(rect, new Color(1f, 1f, 1f, 0.08f));
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.yMax - 2f, rect.width, 2f), Accent);
        }
        else if (hover)
        {
            Widgets.DrawBoxSolid(rect, new Color(1f, 1f, 1f, 0.05f));
        }

        var hasBadge = badgeCount.HasValue && badgeCount.Value > 0;
        var badgeStr = hasBadge ? badgeCount!.Value.ToString() : string.Empty;
        var badgeW = hasBadge ? Mathf.Max(18f, UiSkin.MeasureTextWidth(badgeStr, 10, FontStyle.Bold) + 8f) : 0f;

        var labelW = hasBadge ? Mathf.Max(10f, rect.width - badgeW - 14f) : rect.width - 8f;
        var labelRect = new Rect(rect.x + (hasBadge ? 7f : 4f), rect.y, labelW, rect.height - (active ? 1f : 0f));
        var textColor = !enabled
            ? TextMuted
            : (active ? Color.white : (hover ? TextPrimary : TextSecondary));

        UiSkin.DrawText(
            labelRect,
            label,
            12,
            active ? FontStyle.Bold : FontStyle.Normal,
            hasBadge ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
            textColor,
            ellipsize: true);

        if (hasBadge)
        {
            var badgeRect = new Rect(rect.xMax - badgeW - 6f, rect.y + Mathf.Round((rect.height - 16f) * 0.5f), badgeW, 16f);
            Widgets.DrawBoxSolid(badgeRect, new Color(1f, 1f, 1f, active ? 0.14f : 0.08f));
            UiSkin.DrawOnePixelBorder(badgeRect, new Color(1f, 1f, 1f, active ? 0.24f : 0.12f));
            UiSkin.DrawText(
                badgeRect,
                badgeStr,
                10,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                active ? Color.white : TextSecondary);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool PrimaryButton(Rect rect, string label, bool enabled = true, string? tooltip = null)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var pressed = hover && Input.GetMouseButton(0);

        Color fill;
        Color border;
        Color textColor;
        if (!enabled)
        {
            fill = new Color(1f, 1f, 1f, 0.04f);
            border = new Color(1f, 1f, 1f, 0.08f);
            textColor = new Color(1f, 1f, 1f, 0.34f);
        }
        else
        {
            fill = pressed ? PrimaryPressedFill : (hover ? PrimaryHoverFill : PrimaryFill);
            border = hover ? PrimaryHoverBorder : PrimaryBorder;
            textColor = Color.white;
        }

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
            label,
            13,
            FontStyle.Bold,
            TextAnchor.MiddleCenter,
            textColor,
            ellipsize: true);

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool TacticalButton(
        Rect rect,
        string label,
        bool active = false,
        bool enabled = true,
        string? tooltip = null,
        int fontSize = 12)
    {
        var hover = enabled && Mouse.IsOver(rect);
        Color fill;
        Color border;
        Color textColor;

        if (!enabled)
        {
            fill = new Color(1f, 1f, 1f, 0.025f);
            border = new Color(1f, 1f, 1f, 0.07f);
            textColor = new Color(1f, 1f, 1f, 0.30f);
        }
        else if (active)
        {
            fill = hover ? new Color(1f, 1f, 1f, 0.20f) : BtnActiveFill;
            border = BtnActiveBorder;
            textColor = Color.white;
        }
        else
        {
            fill = hover ? BtnHoverFill : BtnFill;
            border = hover ? new Color(1f, 1f, 1f, 0.22f) : BtnBorder;
            textColor = hover ? Color.white : TextPrimary;
        }

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
            label,
            fontSize,
            active ? FontStyle.Bold : FontStyle.Normal,
            TextAnchor.MiddleCenter,
            textColor,
            ellipsize: true);

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool DropdownButton(
        Rect rect,
        string label,
        bool active = false,
        bool enabled = true,
        string? tooltip = null)
    {
        var hover = enabled && Mouse.IsOver(rect);
        Color fill;
        Color border;
        Color textColor;

        if (!enabled)
        {
            fill = new Color(1f, 1f, 1f, 0.025f);
            border = new Color(1f, 1f, 1f, 0.07f);
            textColor = new Color(1f, 1f, 1f, 0.30f);
        }
        else if (active)
        {
            fill = hover ? new Color(1f, 1f, 1f, 0.20f) : BtnActiveFill;
            border = BtnActiveBorder;
            textColor = Color.white;
        }
        else
        {
            fill = hover ? BtnHoverFill : BtnFill;
            border = hover ? new Color(1f, 1f, 1f, 0.22f) : BtnBorder;
            textColor = hover ? Color.white : TextPrimary;
        }

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            new Rect(rect.x + 8f, rect.y, Mathf.Max(0f, rect.width - 22f), rect.height),
            label,
            12,
            active ? FontStyle.Bold : FontStyle.Normal,
            TextAnchor.MiddleLeft,
            textColor,
            ellipsize: true);

        UiSkin.DrawText(
            new Rect(rect.xMax - 17f, rect.y, 13f, rect.height),
            "▾",
            11,
            FontStyle.Normal,
            TextAnchor.MiddleCenter,
            !enabled ? TextMuted : (hover || active ? Color.white : TextSecondary));

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool IconActionButton(
        Rect rect,
        Texture2D icon,
        bool active = false,
        bool enabled = true,
        string? tooltip = null)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(1f, 1f, 1f, 0.025f)
            : (active ? BtnActiveFill : (hover ? BtnHoverFill : BtnFill));
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.07f)
            : (active ? BtnActiveBorder : (hover ? new Color(1f, 1f, 1f, 0.22f) : BtnBorder));

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);

        var iconSize = Mathf.Max(12f, Mathf.Min(rect.width, rect.height) - 10f);
        var iconRect = new Rect(
            rect.center.x - iconSize * 0.5f,
            rect.center.y - iconSize * 0.5f,
            iconSize,
            iconSize);

        var prev = GUI.color;
        GUI.color = !enabled ? TextMuted : (hover || active ? Color.white : TextSecondary);
        GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, alphaBlend: true);
        GUI.color = prev;

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool GlyphActionButton(
        Rect rect,
        string glyph,
        bool active = false,
        bool enabled = true,
        string? tooltip = null)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(1f, 1f, 1f, 0.025f)
            : (active ? BtnActiveFill : (hover ? BtnHoverFill : BtnFill));
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.07f)
            : (active ? BtnActiveBorder : (hover ? new Color(1f, 1f, 1f, 0.22f) : BtnBorder));

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            rect,
            glyph,
            13,
            FontStyle.Bold,
            TextAnchor.MiddleCenter,
            !enabled ? TextMuted : (hover || active ? Color.white : TextSecondary));

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool FlatIconButton(
        Rect rect,
        string glyph,
        string? tooltip = null,
        bool enabled = true,
        bool danger = false,
        bool primary = false)
    {
        var hover = enabled && Mouse.IsOver(rect);
        Color fill;
        Color border;
        Color textColor;

        if (!enabled)
        {
            fill = danger ? new Color(185f / 255f, 52f / 255f, 66f / 255f, 0.08f) : new Color(1f, 1f, 1f, 0.025f);
            border = danger ? new Color(220f / 255f, 88f / 255f, 100f / 255f, 0.24f) : new Color(1f, 1f, 1f, 0.07f);
            textColor = new Color(1f, 1f, 1f, 0.30f);
        }
        else if (danger)
        {
            fill = hover ? DestructiveHoverFill : DestructiveFill;
            border = hover ? new Color(235f / 255f, 108f / 255f, 118f / 255f, 0.85f) : DestructiveBorder;
            textColor = hover ? Color.white : Danger;
        }
        else if (primary)
        {
            fill = hover ? PrimaryHoverFill : PrimaryFill;
            border = hover ? PrimaryHoverBorder : PrimaryBorder;
            textColor = Color.white;
        }
        else
        {
            fill = hover ? BtnHoverFill : BtnFill;
            border = hover ? new Color(1f, 1f, 1f, 0.24f) : BtnBorder;
            textColor = hover ? Color.white : TextPrimary;
        }

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            rect,
            glyph,
            13,
            FontStyle.Bold,
            TextAnchor.MiddleCenter,
            textColor);

        if (enabled && !string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static bool CloseButton(Rect rect, string tooltip = "Закрыть")
    {
        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return UiSkin.OptionsCloseButton(new Rect(rect.center.x - 13f, rect.center.y - 13f, 26f, 26f));
    }

    public static bool DestructiveButton(Rect rect, string label, bool enabled = true, string? tooltip = null)
    {
        var hover = enabled && Mouse.IsOver(rect);
        var fill = !enabled
            ? new Color(185f / 255f, 52f / 255f, 66f / 255f, 0.08f)
            : (hover ? DestructiveHoverFill : DestructiveFill);
        var border = !enabled
            ? new Color(220f / 255f, 88f / 255f, 100f / 255f, 0.24f)
            : (hover ? new Color(235f / 255f, 108f / 255f, 118f / 255f, 0.85f) : DestructiveBorder);
        var textColor = !enabled
            ? TextMuted
            : (hover ? Color.white : new Color(1f, 218f / 255f, 222f / 255f, 0.96f));

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            new Rect(rect.x + 6f, rect.y, Mathf.Max(0f, rect.width - 12f), rect.height),
            label,
            12,
            FontStyle.Bold,
            TextAnchor.MiddleCenter,
            textColor,
            ellipsize: true);

        if (!string.IsNullOrEmpty(tooltip))
        {
            TooltipHandler.TipRegion(rect, tooltip);
        }

        return enabled && Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static string TextField(
        Rect rect,
        string value,
        string controlName,
        string? placeholder = null,
        int maxLength = 0,
        bool enabled = true,
        int fontSize = 13)
    {
        var focused = enabled && string.Equals(GUI.GetNameOfFocusedControl(), controlName, StringComparison.Ordinal);
        var hover = enabled && Mouse.IsOver(rect);
        var border = !enabled
            ? new Color(1f, 1f, 1f, 0.07f)
            : (focused ? FieldFocusBorder : (hover ? new Color(1f, 1f, 1f, 0.22f) : FieldBorder));

        Widgets.DrawBoxSolid(rect, FieldFill);
        UiSkin.DrawOnePixelBorder(rect, border);

        var style = GetFlatFieldStyle(fontSize);
        var textColor = enabled ? TextPrimary : TextMuted;
        style.normal.textColor = textColor;
        style.hover.textColor = textColor;
        style.focused.textColor = Color.white;
        style.active.textColor = Color.white;

        var ev = Event.current;
        if (enabled && ev != null && ev.type == EventType.MouseDown && ev.button == 0 && rect.Contains(ev.mousePosition))
        {
            GUI.FocusControl(controlName);
        }

        var inner = new Rect(rect.x + 2f, rect.y + 1f, Mathf.Max(0f, rect.width - 4f), Mathf.Max(0f, rect.height - 2f));
        var prevEnabled = GUI.enabled;
        GUI.enabled = enabled;
        GUI.SetNextControlName(controlName);
        var next = maxLength > 0
            ? (GUI.TextField(inner, value ?? string.Empty, maxLength, style) ?? string.Empty)
            : (GUI.TextField(inner, value ?? string.Empty, style) ?? string.Empty);
        GUI.enabled = prevEnabled;

        if (string.IsNullOrEmpty(next) && !focused && !string.IsNullOrEmpty(placeholder))
        {
            UiSkin.DrawText(
                new Rect(rect.x + 9f, rect.y, Mathf.Max(0f, rect.width - 14f), rect.height),
                placeholder!,
                Mathf.Max(11, fontSize - 1),
                FontStyle.Normal,
                TextAnchor.MiddleLeft,
                TextMuted,
                ellipsize: true);
        }

        return next;
    }

    public static int SegmentedToggle(
        Rect rect,
        string leftLabel,
        string rightLabel,
        bool rightSelected,
        bool enabled = true,
        string? leftTip = null,
        string? rightTip = null)
    {
        Widgets.DrawBoxSolid(rect, FieldFill);
        UiSkin.DrawOnePixelBorder(rect, FieldBorder);

        var split = Mathf.Round(rect.width * 0.56f);
        var leftRect = new Rect(rect.x + 1f, rect.y + 1f, Mathf.Max(20f, split - 1f), Mathf.Max(10f, rect.height - 2f));
        var rightRect = new Rect(leftRect.xMax, rect.y + 1f, Mathf.Max(20f, rect.xMax - 1f - leftRect.xMax), Mathf.Max(10f, rect.height - 2f));

        var leftClicked = DrawSegment(leftRect, leftLabel, !rightSelected, enabled, leftTip);
        Widgets.DrawBoxSolid(new Rect(leftRect.xMax, rect.y + 1f, 1f, rect.height - 2f), FieldBorder);
        var rightClicked = DrawSegment(rightRect, rightLabel, rightSelected, enabled, rightTip);

        if (leftClicked) return 0;
        if (rightClicked) return 1;
        return -1;

        static bool DrawSegment(Rect segRect, string segLabel, bool selected, bool segEnabled, string? tip)
        {
            var hover = segEnabled && Mouse.IsOver(segRect);
            if (selected)
            {
                Widgets.DrawBoxSolid(segRect, BtnActiveFill);
            }
            else if (hover)
            {
                Widgets.DrawBoxSolid(segRect, RowHoverFill);
            }

            var color = !segEnabled
                ? TextMuted
                : (selected ? Color.white : (hover ? TextPrimary : TextSecondary));
            UiSkin.DrawText(
                new Rect(segRect.x + 3f, segRect.y, Mathf.Max(0f, segRect.width - 6f), segRect.height),
                segLabel,
                11,
                selected ? FontStyle.Bold : FontStyle.Normal,
                TextAnchor.MiddleCenter,
                color,
                ellipsize: true);

            if (!string.IsNullOrEmpty(tip))
            {
                TooltipHandler.TipRegion(segRect, tip);
            }

            return segEnabled && Widgets.ButtonInvisible(segRect, doMouseoverSound: true);
        }
    }

    public static void DrawTag(
        Rect rect,
        string text,
        Color fill,
        Color border,
        Color textColor,
        int fontSize = 11,
        bool bold = false)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, border);
        UiSkin.DrawText(
            new Rect(rect.x + 4f, rect.y, Mathf.Max(0f, rect.width - 8f), rect.height),
            text,
            fontSize,
            bold ? FontStyle.Bold : FontStyle.Normal,
            TextAnchor.MiddleCenter,
            textColor,
            ellipsize: true);
    }

    public static bool FilterChip(Rect rect, string text)
    {
        var hover = Mouse.IsOver(rect);
        Widgets.DrawBoxSolid(rect, new Color(1f, 1f, 1f, hover ? 0.14f : 0.09f));
        Widgets.DrawBoxSolid(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), new Color(1f, 1f, 1f, hover ? 0.30f : 0.16f));

        UiSkin.DrawText(
            new Rect(rect.x + 7f, rect.y, Mathf.Max(0f, rect.width - 24f), rect.height),
            text,
            11,
            FontStyle.Normal,
            TextAnchor.MiddleLeft,
            TextPrimary,
            ellipsize: true);

        UiSkin.DrawText(
            new Rect(rect.xMax - 18f, rect.y, 16f, rect.height),
            "×",
            12,
            FontStyle.Bold,
            TextAnchor.MiddleCenter,
            hover ? Color.white : TextSecondary);

        TooltipHandler.TipRegion(rect, "Убрать фильтр");
        return Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    public static void DrawMiniProgressBar(Rect rect, float fill01, Color fillColor)
    {
        if (rect.width <= 2f || rect.height <= 1f) return;

        Widgets.DrawBoxSolid(rect, new Color(0f, 0f, 0f, 0.45f));
        var w = Mathf.Clamp01(fill01) * rect.width;
        if (w > 0.5f)
        {
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, w, rect.height), fillColor);
        }
    }

    public static bool DrawToastBanner(Rect rect, string text, bool isError)
    {
        if (rect.width <= 0f || rect.height <= 0f) return false;

        var fill = isError ? ToastErrorFill : ToastOkFill;
        var accent = isError ? Danger : Positive;

        Widgets.DrawBoxSolid(rect, fill);
        UiSkin.DrawOnePixelBorder(rect, new Color(accent.r, accent.g, accent.b, 0.40f));
        Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, 3f, rect.height), accent);

        UiSkin.DrawText(
            new Rect(rect.x + 10f, rect.y, Mathf.Max(0f, rect.width - 36f), rect.height),
            text,
            12,
            FontStyle.Normal,
            TextAnchor.MiddleLeft,
            isError ? new Color(1f, 224f / 255f, 228f / 255f, 1f) : new Color(218f / 255f, 1f, 232f / 255f, 1f),
            ellipsize: true);

        var closeRect = new Rect(rect.xMax - 22f, rect.y + 2f, 20f, Mathf.Max(16f, rect.height - 4f));
        var closeHover = Mouse.IsOver(closeRect);
        UiSkin.DrawText(
            closeRect,
            "×",
            13,
            FontStyle.Bold,
            TextAnchor.MiddleCenter,
            closeHover ? Color.white : TextSecondary);

        return Widgets.ButtonInvisible(closeRect, doMouseoverSound: true);
    }

    public static Color GetQualityColor(QualityCategory qc) => qc switch
    {
        QualityCategory.Awful => QualityAwful,
        QualityCategory.Poor => QualityPoor,
        QualityCategory.Normal => QualityNormal,
        QualityCategory.Good => QualityGood,
        QualityCategory.Excellent => QualityExcellent,
        QualityCategory.Masterwork => QualityMasterwork,
        QualityCategory.Legendary => QualityLegendary,
        _ => QualityNormal
    };

    public static void Checkbox(Rect rect, string label, ref bool value, string? tooltip = null, bool disabled = false)
    {
        var hover = !disabled && Mouse.IsOver(rect);
        UiSkin.CheckboxVariant4(rect.x, rect.y + (rect.height - 22f) * 0.5f, value, disabled, 22f, hover);

        UiSkin.DrawText(
            new Rect(rect.x + 28f, rect.y, Mathf.Max(0f, rect.width - 28f), rect.height),
            label,
            12,
            FontStyle.Normal,
            TextAnchor.MiddleLeft,
            disabled ? TextMuted : (hover ? Color.white : TextPrimary),
            ellipsize: true);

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

    public static void OpenDropdownMenu(List<FloatMenuOption> options, string? selectedLabel = null) =>
        Category1FloatMenuTracker.OpenTacticalFloatMenu(options, selectedLabel, radius: 0);

    public static string DrawFlatTextField(
        Rect rect,
        string? value,
        int maxLength = 1000000,
        Regex? validCharacterRegex = null,
        int fontSize = 12)
    {
        var hover = Mouse.IsOver(rect);
        Widgets.DrawBoxSolid(rect, FieldFill);
        UiSkin.DrawOnePixelBorder(rect, hover ? new Color(1f, 1f, 1f, 0.24f) : FieldBorder);

        var style = GetFlatFieldStyle(fontSize);
        style.normal.textColor = TextPrimary;
        style.hover.textColor = TextPrimary;
        style.focused.textColor = Color.white;
        style.active.textColor = Color.white;

        var current = value ?? string.Empty;
        var next = maxLength > 0
            ? (GUI.TextField(rect, current, maxLength, style) ?? string.Empty)
            : (GUI.TextField(rect, current, style) ?? string.Empty);

        if (validCharacterRegex != null && !validCharacterRegex.IsMatch(next))
        {
            return current;
        }

        return next;
    }

    public static string DrawFlatTextArea(
        Rect rect,
        string? value,
        bool readOnly = false,
        int fontSize = 12)
    {
        var hover = Mouse.IsOver(rect);
        Widgets.DrawBoxSolid(rect, FieldFill);
        UiSkin.DrawOnePixelBorder(rect, hover ? new Color(1f, 1f, 1f, 0.24f) : FieldBorder);

        var style = GetFlatAreaStyle(fontSize);
        style.normal.textColor = TextPrimary;
        style.hover.textColor = TextPrimary;
        style.focused.textColor = Color.white;
        style.active.textColor = Color.white;

        var current = value ?? string.Empty;
        var next = GUI.TextArea(rect, current, style) ?? string.Empty;
        return readOnly ? current : next;
    }

    private static GUIStyle GetFlatAreaStyle(int fontSize)
    {
        if (AreaStyleCache.TryGetValue(fontSize, out var cached))
        {
            return cached;
        }

        var prevFont = Text.Font;
        Text.Font = GameFont.Small;
        var style = new GUIStyle(Text.CurFontStyle)
        {
            fontSize = fontSize,
            fontStyle = FontStyle.Normal,
            padding = new RectOffset(7, 7, 5, 5),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = TextAnchor.UpperLeft,
            clipping = TextClipping.Clip,
            wordWrap = true,
            richText = false,
            border = new RectOffset(0, 0, 0, 0)
        };
        style.normal = new GUIStyleState();
        style.hover = new GUIStyleState();
        style.active = new GUIStyleState();
        style.focused = new GUIStyleState();
        style.onNormal = new GUIStyleState();
        style.onHover = new GUIStyleState();
        style.onActive = new GUIStyleState();
        style.onFocused = new GUIStyleState();
        Text.Font = prevFont;

        AreaStyleCache[fontSize] = style;
        return style;
    }

    private static GUIStyle GetFlatFieldStyle(int fontSize)
    {
        if (FieldStyleCache.TryGetValue(fontSize, out var cached))
        {
            return cached;
        }

        var prevFont = Text.Font;
        Text.Font = GameFont.Small;
        var style = new GUIStyle(Text.CurFontStyle)
        {
            fontSize = fontSize,
            fontStyle = FontStyle.Normal,
            padding = new RectOffset(7, 7, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = TextAnchor.MiddleLeft,
            clipping = TextClipping.Clip,
            wordWrap = false,
            richText = false,
            border = new RectOffset(0, 0, 0, 0)
        };
        style.normal = new GUIStyleState();
        style.hover = new GUIStyleState();
        style.active = new GUIStyleState();
        style.focused = new GUIStyleState();
        style.onNormal = new GUIStyleState();
        style.onHover = new GUIStyleState();
        style.onActive = new GUIStyleState();
        style.onFocused = new GUIStyleState();
        Text.Font = prevFont;

        FieldStyleCache[fontSize] = style;
        return style;
    }
}
