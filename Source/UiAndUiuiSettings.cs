using UnityEngine;
using Verse;

namespace UiAndUiui;

public sealed class UiAndUiuiSettings : ModSettings
{
    public string AccentHex = UiTheme.DefaultAccentHex;
    public bool HasCustomAccent;
    public bool StyleVanillaMainMenu = true;

    private string? _hexBuffer;
    private bool _useHsvSliders = true;
    private bool _previewCheckbox = true;
    private float _previewSlider = 0.65f;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref AccentHex, "accentHex", UiTheme.DefaultAccentHex);
        Scribe_Values.Look(ref HasCustomAccent, "hasCustomAccent", false);
        Scribe_Values.Look(ref StyleVanillaMainMenu, "styleVanillaMainMenu", true);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            ApplySavedAccent();
        }
    }

    public void ApplySavedAccent()
    {
        if (HasCustomAccent && UiTheme.TryParseHex(AccentHex, out var color))
        {
            UiTheme.ApplyAccent(color);
        }
        else
        {
            HasCustomAccent = false;
            AccentHex = UiTheme.ActiveDefaultHex;
            UiTheme.ApplyAccent(UiTheme.ActiveDefaultColor);
        }

        _hexBuffer = AccentHex;
    }

    public void DoWindowContents(Rect inRect)
    {
        if (_hexBuffer == null)
        {
            _hexBuffer = AccentHex;
        }

        var y = inRect.y;
        var w = inRect.width;

        // Section 1: Header & Reset
        UiSkin.DrawLabelVariant5(
            new Rect(inRect.x, y, w - 180f, 26f),
            "Акцентный цвет интерфейса",
            TextAnchor.MiddleLeft,
            Color.white,
            GameFont.Medium);

        if (UiSkin.SecondaryButtonFlat(new Rect(inRect.xMax - 170f, y, 170f, 28f), "Сбросить цвет"))
        {
            ResetAccentToDefault();
        }

        y += 34f;

        // Section 2: 7 Accent Presets Grid
        const float presetGap = 8f;
        const float presetH = 34f;
        const int cols = 4;
        var colW = (w - (cols - 1) * presetGap) / cols;

        for (var i = 0; i < UiTheme.Presets.Length; i++)
        {
            var preset = UiTheme.Presets[i];
            var col = i % cols;
            var row = i / cols;
            var cellRect = new Rect(
                inRect.x + col * (colW + presetGap),
                y + row * (presetH + presetGap),
                colW,
                presetH);

            var selected = string.Equals(AccentHex, preset.Hex, StringComparison.OrdinalIgnoreCase);
            var hover = Mouse.IsOver(cellRect);
            var fill = selected ? UiSkin.TabActiveFill : (hover ? UiSkin.FlatFillHover : UiSkin.FlatFill);
            var border = selected ? UiSkin.TabActiveBorder : (hover ? UiSkin.FlatBorderHover : UiSkin.FlatBorder);

            UiSkin.DrawFlatSurface(cellRect, fill, border, radius: 6);

            var swatchRect = new Rect(cellRect.x + 8f, cellRect.y + (presetH - 18f) * 0.5f, 18f, 18f);
            UiSkin.DrawRounded(swatchRect, 4, preset.Color);
            UiSkin.DrawFlatSurface(swatchRect, Color.clear, new Color(1f, 1f, 1f, 0.35f), radius: 4);

            UiSkin.DrawText(
                new Rect(swatchRect.xMax + 8f, cellRect.y, Mathf.Max(20f, cellRect.width - 38f), presetH),
                preset.Name,
                12,
                selected ? FontStyle.Bold : FontStyle.Normal,
                TextAnchor.MiddleLeft,
                selected || hover ? Color.white : UiSkin.Variant5Text,
                ellipsize: true);

            if (Widgets.ButtonInvisible(cellRect, doMouseoverSound: true))
            {
                SetAccent(preset.Color, preset.Hex);
            }
        }

        var presetRows = (UiTheme.Presets.Length + cols - 1) / cols;
        y += presetRows * (presetH + presetGap) + 8f;

        // Section 3: Custom HEX + HSV / RGB sliders
        var customCard = new Rect(inRect.x, y, w, 174f);
        UiSkin.DrawFlatSurface(customCard, UiSkin.AccountBarFill, UiSkin.AccountBarBorder, radius: 8);

        var cx = customCard.x + 14f;
        var cw = customCard.width - 28f;
        var cy = customCard.y + 12f;

        UiSkin.DrawText(new Rect(cx, cy, 86f, 30f), "HEX цвет:", 12, FontStyle.Bold, TextAnchor.MiddleLeft, UiSkin.Variant5Text);
        var nextHex = UiSkin.Category1TextField(
            new Rect(cx + 88f, cy, 114f, 30f),
            _hexBuffer,
            UiTheme.ActiveDefaultHex,
            "UiAndUiui_HexInput",
            enabled: true,
            maxLength: 7);

        if (!string.Equals(nextHex, _hexBuffer, StringComparison.Ordinal))
        {
            _hexBuffer = nextHex;
            if (UiTheme.TryParseHex(nextHex, out var parsed))
            {
                SetAccent(parsed, UiTheme.ToHex(parsed), updateHexBuffer: false);
            }
        }

        var currentColor = UiTheme.Accent;
        var bigSwatch = new Rect(cx + 210f, cy, 34f, 30f);
        UiSkin.DrawRounded(bigSwatch, 6, currentColor);
        UiSkin.DrawFlatSurface(bigSwatch, Color.clear, new Color(1f, 1f, 1f, 0.32f), radius: 6);

        const float modeBtnW = 74f;
        var rgbRect = new Rect(cx + cw - modeBtnW, cy, modeBtnW, 30f);
        var hsvRect = new Rect(rgbRect.x - modeBtnW - 6f, cy, modeBtnW, 30f);

        if (DrawModeChip(hsvRect, "HSV", _useHsvSliders))
        {
            _useHsvSliders = true;
        }
        if (DrawModeChip(rgbRect, "RGB", !_useHsvSliders))
        {
            _useHsvSliders = false;
        }

        cy += 42f;

        if (_useHsvSliders)
        {
            Color.RGBToHSV(currentColor, out var h, out var s, out var v);
            var nh = DrawColorSliderRow(new Rect(cx, cy, cw, 32f), "Оттенок (H)", h, $"{Mathf.RoundToInt(h * 360f)}°");
            cy += 36f;
            var ns = DrawColorSliderRow(new Rect(cx, cy, cw, 32f), "Насыщенность (S)", s, $"{Mathf.RoundToInt(s * 100f)}%");
            cy += 36f;
            var nv = DrawColorSliderRow(new Rect(cx, cy, cw, 32f), "Яркость (V)", v, $"{Mathf.RoundToInt(v * 100f)}%");

            if (Mathf.Abs(nh - h) > 0.001f || Mathf.Abs(ns - s) > 0.001f || Mathf.Abs(nv - v) > 0.001f)
            {
                var updated = Color.HSVToRGB(nh, ns, nv);
                SetAccent(updated, UiTheme.ToHex(updated));
            }
        }
        else
        {
            var r = currentColor.r;
            var g = currentColor.g;
            var b = currentColor.b;
            var nr = DrawColorSliderRow(new Rect(cx, cy, cw, 32f), "Красный (R)", r, Mathf.RoundToInt(r * 255f).ToString());
            cy += 36f;
            var ng = DrawColorSliderRow(new Rect(cx, cy, cw, 32f), "Зелёный (G)", g, Mathf.RoundToInt(g * 255f).ToString());
            cy += 36f;
            var nb = DrawColorSliderRow(new Rect(cx, cy, cw, 32f), "Синий (B)", b, Mathf.RoundToInt(b * 255f).ToString());

            if (Mathf.Abs(nr - r) > 0.001f || Mathf.Abs(ng - g) > 0.001f || Mathf.Abs(nb - b) > 0.001f)
            {
                var updated = new Color(nr, ng, nb, 1f);
                SetAccent(updated, UiTheme.ToHex(updated));
            }
        }

        y = customCard.yMax + 14f;

        // Section 4: Live Preview
        var previewCard = new Rect(inRect.x, y, w, 114f);
        UiSkin.DrawFlatSurface(previewCard, UiSkin.AccountBarFill, UiSkin.AccountBarBorder, radius: 8);

        var px = previewCard.x + 14f;
        var pw = previewCard.width - 28f;
        var py = previewCard.y + 10f;

        UiSkin.DrawText(new Rect(px, py, pw, 20f), "Предпросмотр элементов", 12, FontStyle.Bold, TextAnchor.MiddleLeft, UiSkin.TextMuted);
        py += 26f;

        var btnW = Mathf.Min(170f, (pw - 24f) * 0.34f);
        UiSkin.PrimaryButtonH(new Rect(px, py, btnW, 34f), "Главная кнопка");
        UiSkin.DrawCategory1Tab(new Rect(px + btnW + 10f, py, btnW, 34f), "Активная вкладка", selected: true, hover: false);
        UiSkin.AccentSoftButton(new Rect(px + (btnW + 10f) * 2f, py, Mathf.Max(110f, pw - (btnW + 10f) * 2f), 34f), "Мягкий акцент");

        py += 44f;
        UiSkin.Category1Checkbox(new Rect(px, py, 200f, 26f), "Пример чекбокса", ref _previewCheckbox);
        _previewSlider = Widgets.HorizontalSlider(
            new Rect(px + 210f, py + 4f, Mathf.Max(120f, pw - 210f), 20f),
            _previewSlider,
            0f,
            1f,
            middleAlignment: true);

        y = previewCard.yMax + 14f;

        // Section 5: General options
        UiSkin.Category1Checkbox(
            new Rect(inRect.x, y, w, 28f),
            "Стилизовать ванильное главное меню",
            ref StyleVanillaMainMenu,
            "Применяет тёмный стиль кнопок и акцентную главную кнопку в стандартном главном меню RimWorld.");
    }

    private void ResetAccentToDefault()
    {
        HasCustomAccent = false;
        AccentHex = UiTheme.ActiveDefaultHex;
        _hexBuffer = AccentHex;
        UiTheme.ApplyAccent(UiTheme.ActiveDefaultColor);
    }

    private void SetAccent(Color color, string hex, bool updateHexBuffer = true)
    {
        HasCustomAccent = true;
        AccentHex = hex;
        if (updateHexBuffer)
        {
            _hexBuffer = hex;
        }

        UiTheme.ApplyAccent(color);
    }

    private static bool DrawModeChip(Rect rect, string label, bool active)
    {
        var hover = Mouse.IsOver(rect);
        UiSkin.DrawFlatSurface(
            rect,
            active ? UiSkin.TabActiveFill : (hover ? UiSkin.FlatFillHover : UiSkin.FlatFill),
            active ? UiSkin.TabActiveBorder : (hover ? UiSkin.FlatBorderHover : UiSkin.FlatBorder),
            radius: 6);
        UiSkin.DrawText(
            rect,
            label,
            12,
            active ? FontStyle.Bold : FontStyle.Normal,
            TextAnchor.MiddleCenter,
            active || hover ? Color.white : UiSkin.Variant5Text);
        return Widgets.ButtonInvisible(rect, doMouseoverSound: true);
    }

    private static float DrawColorSliderRow(Rect rect, string label, float value, string valueText)
    {
        const float labelW = 148f;
        const float valW = 48f;
        UiSkin.DrawText(new Rect(rect.x, rect.y, labelW, rect.height), label, 12, FontStyle.Normal, TextAnchor.MiddleLeft, UiSkin.Variant5Text);
        var sliderRect = new Rect(rect.x + labelW + 6f, rect.y + 6f, Mathf.Max(60f, rect.width - labelW - valW - 14f), 20f);
        var next = Widgets.HorizontalSlider(sliderRect, value, 0f, 1f, middleAlignment: true);
        UiSkin.DrawText(new Rect(rect.xMax - valW, rect.y, valW, rect.height), valueText, 12, FontStyle.Bold, TextAnchor.MiddleRight, Color.white);
        return next;
    }
}
