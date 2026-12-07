using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace UiAndUiui;

internal static class Category1ModsScope
{
    internal static int ModRowDepth;

    internal static bool IsInModRow => ModRowDepth > 0;
}

[HarmonyPatch(typeof(Page_ModsConfig), "DoDraggedMods")]
internal static class Patch_Page_ModsConfig_DoDraggedMods
{
    public static void Prefix(out bool __state)
    {
        Category1OptionsScope.ModsDragPopupDepth++;
        __state = true;
    }

    public static void Finalizer(bool __state)
    {
        if (__state && Category1OptionsScope.ModsDragPopupDepth > 0)
        {
            Category1OptionsScope.ModsDragPopupDepth--;
        }
    }
}

[HarmonyPatch(
    typeof(Page_ModsConfig),
    "DoModRow",
    new[] { typeof(Rect), typeof(ModMetaData), typeof(List<ModMetaData>), typeof(int), typeof(bool) })]
internal static class Patch_Page_ModsConfig_DoModRow
{
    public static void Prefix(out bool __state)
    {
        if (Category1OptionsScope.IsInModsOrDrag)
        {
            Category1ModsScope.ModRowDepth++;
            __state = true;
        }
        else
        {
            __state = false;
        }
    }

    public static void Finalizer(bool __state)
    {
        if (__state && Category1ModsScope.ModRowDepth > 0)
        {
            Category1ModsScope.ModRowDepth--;
        }
    }
}

[HarmonyPatch(typeof(Page_ModsConfig), "DoModInfo", new[] { typeof(Rect), typeof(ModMetaData) })]
internal static class Patch_Page_ModsConfig_DoModInfo_PreviewBorder
{
    public static void Postfix(Rect r, ModMetaData? mod)
    {
        var preview = mod?.PreviewImage;
        if (preview == null || preview.width <= 0 || preview.height <= 0)
        {
            return;
        }

        var imageRect = new Rect(0f, r.y, 0f, 20f);
        imageRect.width = Mathf.Min(preview.width, r.width);
        imageRect.height = preview.height * (imageRect.width / preview.width);
        var maxH = Mathf.Ceil(r.height * 0.35f);
        if (imageRect.height > maxH)
        {
            var prevH = imageRect.height;
            imageRect.height = maxH;
            imageRect.width *= imageRect.height / prevH;
        }
        imageRect.x = r.width * 0.5f - imageRect.width * 0.5f;

        imageRect.x += r.x;
        imageRect.y += r.y;
        UiSkin.DrawOnePixelBorder(imageRect, UiSkin.PreviewBannerBorder);
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawHighlightSelected), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawHighlightSelected_Mods
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1Dialog)
        {
            return true;
        }

        UiSkin.DrawFlatSurface(rect, UiSkin.ModRowSelectedFill, UiSkin.ModRowSelectedBorder, radius: 5);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawHighlightIfMouseover), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawHighlightIfMouseover_Mods
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1Dialog)
        {
            return true;
        }

        if (Mouse.IsOver(rect))
        {
            UiSkin.DrawRounded(rect, Category1ModsScope.IsInModRow ? 5 : 4, UiSkin.ModRowHoverFill);
        }
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawLightHighlight), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawLightHighlight_Mods
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1Dialog)
        {
            return true;
        }

        if (Category1OptionsScope.IsInModsOrDrag)
        {
            UiSkin.DrawRounded(rect, 5, UiSkin.ModRowDraggedFill);
        }
        else if (Category1OptionsScope.IsInCategory1GenericWindow)
        {
            UiSkin.DrawRounded(rect, 6, new Color(1f, 1f, 1f, 0.018f));
        }
        else
        {
            return true;
        }

        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawHighlight), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawHighlight_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        UiSkin.DrawRounded(rect, 6, new Color(1f, 1f, 1f, 0.045f));
        return false;
    }
}

[HarmonyPatch(
    typeof(QuickSearchWidget),
    nameof(QuickSearchWidget.OnGUI),
    new[] { typeof(Rect), typeof(Action), typeof(Action) })]
internal static class Patch_QuickSearchWidget_OnGUI_Mods
{
    private static readonly AccessTools.FieldRef<QuickSearchWidget, string> ControlNameRef =
        AccessTools.FieldRefAccess<QuickSearchWidget, string>("controlName");

    public static bool Prefix(QuickSearchWidget __instance, Rect rect, Action? onFilterChange, Action? onClear)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        Category1OptionsScope.CustomSearchWidgetDepth++;
        try
        {
            var ev = Event.current;
            if (__instance.CurrentlyFocused() && ev.type == EventType.KeyDown && ev.keyCode == KeyCode.Escape)
            {
                __instance.Unfocus();
                ev.Use();
            }
            if (OriginalEventUtility.EventType == EventType.MouseDown && !rect.Contains(ev.mousePosition))
            {
                __instance.Unfocus();
            }

            var focused = __instance.CurrentlyFocused();
            UiSkin.DrawSearchFieldBox(rect, focused);

            var iconSize = Mathf.Min(16f, rect.height - 8f);
            var iconRect = new Rect(rect.x + 8f, rect.y + (rect.height - iconSize) * 0.5f, iconSize, iconSize);
            var prevColor = GUI.color;
            var active = __instance.filter.Active;
            GUI.color = (focused || active)
                ? new Color(1f, 1f, 1f, 0.86f)
                : new Color(1f, 1f, 1f, 0.52f);
            GUI.DrawTexture(iconRect, TexButton.Search);
            GUI.color = prevColor;

            var controlName = ControlNameRef(__instance);
            if (!string.IsNullOrEmpty(controlName))
            {
                GUI.SetNextControlName(controlName);
            }

            var clearSize = Mathf.Min(16f, rect.height - 8f);
            var clearRect = new Rect(
                rect.xMax - clearSize - 7f,
                rect.y + (rect.height - clearSize) * 0.5f,
                clearSize,
                clearSize);

            var textX = iconRect.xMax + 6f;
            var textRight = active ? (clearRect.x - 4f) : (rect.xMax - 8f);
            var textRect = new Rect(
                textX,
                rect.y + 1f,
                Mathf.Max(0f, textRight - textX),
                Mathf.Max(0f, rect.height - 2f));

            var style = UiSkin.GetSearchFieldStyle();
            Color textColor;
            if (__instance.noResultsMatched && active)
            {
                textColor = ColorLibrary.RedReadable;
            }
            else if (!active && !focused)
            {
                textColor = __instance.inactiveTextColor;
            }
            else
            {
                textColor = UiSkin.Variant5Text;
            }
            style.normal.textColor = textColor;
            style.hover.textColor = textColor;
            style.active.textColor = textColor;
            style.focused.textColor = textColor;

            var currentText = __instance.filter.Text ?? string.Empty;
            var nextText = GUI.TextField(textRect, currentText, __instance.maxSearchTextLength, style);
            if (!string.Equals(nextText, currentText, StringComparison.Ordinal))
            {
                __instance.filter.Text = nextText;
                onFilterChange?.Invoke();
            }

            if (active)
            {
                GUI.color = Color.white;
                if (Widgets.ButtonImage(clearRect, TexButton.CloseXSmall))
                {
                    __instance.filter.Text = string.Empty;
                    SoundDefOf.CancelMode.PlayOneShotOnCamera();
                    onFilterChange?.Invoke();
                    onClear?.Invoke();
                }
            }

            GUI.color = prevColor;
            return false;
        }
        finally
        {
            Category1OptionsScope.CustomSearchWidgetDepth--;
        }
    }
}
