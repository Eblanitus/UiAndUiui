using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace UiAndUiui;

public sealed class Category1FloatMenuMeta
{
    public string? SelectedLabel;
    public int Radius = UiSkin.CornerRadius;
}

public static class Category1FloatMenuTracker
{
    private static readonly ConditionalWeakTable<FloatMenu, Category1FloatMenuMeta> Table = new();

    internal static readonly AccessTools.FieldRef<FloatMenu, List<FloatMenuOption>> OptionsRef =
        AccessTools.FieldRefAccess<FloatMenu, List<FloatMenuOption>>("options");

    internal static readonly AccessTools.FieldRef<FloatMenu, Color> BaseColorRef =
        AccessTools.FieldRefAccess<FloatMenu, Color>("baseColor");

    internal static readonly AccessTools.FieldRef<FloatMenu, Vector2> ScrollPositionRef =
        AccessTools.FieldRefAccess<FloatMenu, Vector2>("scrollPosition");

    internal static readonly AccessTools.FieldRef<FloatMenu, bool> NeedSelectionRef =
        AccessTools.FieldRefAccess<FloatMenu, bool>("needSelection");

    internal static readonly AccessTools.FieldRef<FloatMenuOption, FloatMenuSizeMode> OptionSizeModeRef =
        AccessTools.FieldRefAccess<FloatMenuOption, FloatMenuSizeMode>("sizeMode");

    private static readonly MethodInfo? UpdateBaseColorMethod =
        AccessTools.Method(typeof(FloatMenu), "UpdateBaseColor");

    private static readonly MethodInfo? GetUsingScrollbarMethod =
        AccessTools.PropertyGetter(typeof(FloatMenu), "UsingScrollbar");

    private static readonly MethodInfo? GetMaxViewHeightMethod =
        AccessTools.PropertyGetter(typeof(FloatMenu), "MaxViewHeight");

    private static readonly MethodInfo? GetColumnWidthMethod =
        AccessTools.PropertyGetter(typeof(FloatMenu), "ColumnWidth");

    private static readonly MethodInfo? GetTotalWidthMethod =
        AccessTools.PropertyGetter(typeof(FloatMenu), "TotalWidth");

    private static readonly MethodInfo? GetTotalViewHeightMethod =
        AccessTools.PropertyGetter(typeof(FloatMenu), "TotalViewHeight");

    internal static bool ShouldStyleAsCategory1()
    {
        if (Current.ProgramState != ProgramState.Playing) return true;
        if (Category1OptionsScope.IsInCategory1GenericWindow) return true;
        return Category1WindowTracker.HasAnyOpenCategory1Window();
    }

    public static void Register(FloatMenu fm, string? selectedLabel, int radius = UiSkin.CornerRadius)
    {
        var meta = Table.GetOrCreateValue(fm);
        meta.SelectedLabel = selectedLabel;
        meta.Radius = radius;
    }

    public static void OpenTacticalFloatMenu(List<FloatMenuOption> options, string? selectedLabel = null, int radius = 0)
    {
        var fm = new FloatMenu(options);
        Register(fm, selectedLabel, radius);
        Find.WindowStack.Add(fm);
    }

    public static bool TryGet(FloatMenu fm, out Category1FloatMenuMeta meta) =>
        Table.TryGetValue(fm, out meta!);

    internal static void CallUpdateBaseColor(FloatMenu fm) =>
        UpdateBaseColorMethod?.Invoke(fm, null);

    internal static bool GetUsingScrollbar(FloatMenu fm) =>
        GetUsingScrollbarMethod != null && (bool)GetUsingScrollbarMethod.Invoke(fm, null)!;

    internal static float GetMaxViewHeight(FloatMenu fm) =>
        GetMaxViewHeightMethod != null ? (float)GetMaxViewHeightMethod.Invoke(fm, null)! : 400f;

    internal static float GetColumnWidth(FloatMenu fm) =>
        GetColumnWidthMethod != null ? (float)GetColumnWidthMethod.Invoke(fm, null)! : 200f;

    internal static float GetTotalWidth(FloatMenu fm) =>
        GetTotalWidthMethod != null ? (float)GetTotalWidthMethod.Invoke(fm, null)! : 200f;

    internal static float GetTotalViewHeight(FloatMenu fm) =>
        GetTotalViewHeightMethod != null ? (float)GetTotalViewHeightMethod.Invoke(fm, null)! : 200f;
}

[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.Add), new[] { typeof(Window) })]
internal static class Patch_WindowStack_Add_Category1FloatMenu
{
    public static void Prefix(Window window)
    {
        if (window is not FloatMenu fm)
        {
            return;
        }

        if (Category1FloatMenuTracker.TryGet(fm, out _))
        {
            return;
        }

        if (!Category1FloatMenuTracker.ShouldStyleAsCategory1())
        {
            return;
        }

        string? selectedLabel = null;
        if (Category1OptionsScope.LastClickedButtonFrame == Time.frameCount &&
            !string.IsNullOrEmpty(Category1OptionsScope.LastClickedButtonLabel))
        {
            var candidate = Category1OptionsScope.LastClickedButtonLabel!;
            var options = Category1FloatMenuTracker.OptionsRef(fm);
            if (options != null)
            {
                var matches = 0;
                for (var i = 0; i < options.Count; i++)
                {
                    if (string.Equals(options[i].Label, candidate, StringComparison.OrdinalIgnoreCase))
                    {
                        matches++;
                    }
                }
                if (matches == 1)
                {
                    selectedLabel = candidate;
                }
            }
        }

        Category1FloatMenuTracker.Register(fm, selectedLabel);
    }
}

[HarmonyPatch(typeof(FloatMenu), "ColumnWidth", MethodType.Getter)]
internal static class Patch_FloatMenu_ColumnWidth_Category1
{
    public static void Postfix(FloatMenu __instance, ref float __result)
    {
        if (Category1FloatMenuTracker.TryGet(__instance, out _))
        {
            __result += 18f;
        }
    }
}

[HarmonyPatch(typeof(FloatMenu), nameof(FloatMenu.InitialSize), MethodType.Getter)]
internal static class Patch_FloatMenu_InitialSize_Category1
{
    private const float OuterPadding = 5f;

    public static void Postfix(FloatMenu __instance, ref Vector2 __result)
    {
        if (!Category1FloatMenuTracker.TryGet(__instance, out var meta))
        {
            return;
        }

        var pad = meta.Radius <= 0 ? 3f : OuterPadding;
        __result.x = Mathf.Min(__result.x + pad * 2f, Verse.UI.screenWidth);
        __result.y = Mathf.Min(__result.y + pad * 2f, Verse.UI.screenHeight);
    }
}

[HarmonyPatch(typeof(Window), nameof(Window.WindowOnGUI))]
internal static class Patch_Window_WindowOnGUI_Category1FloatMenuShadow
{
    public static void Prefix(Window __instance)
    {
        if (__instance is not FloatMenu fm || !Category1FloatMenuTracker.TryGet(fm, out var meta))
        {
            return;
        }

        if (meta.Radius <= 0)
        {
            return;
        }

        var alpha = Category1FloatMenuTracker.BaseColorRef(fm).a;
        UiSkin.DrawSoftWindowShadow(fm.windowRect, meta.Radius, alpha);
    }
}

[HarmonyPatch(typeof(FloatMenu), nameof(FloatMenu.DoWindowContents), new[] { typeof(Rect) })]
internal static class Patch_FloatMenu_DoWindowContents_Category1
{
    private const float OuterPadding = 5f;

    public static bool Prefix(FloatMenu __instance, Rect rect)
    {
        if (!Category1FloatMenuTracker.TryGet(__instance, out var meta))
        {
            return true;
        }

        if (Category1FloatMenuTracker.NeedSelectionRef(__instance) && Find.Selector?.SingleSelectedThing == null)
        {
            Find.WindowStack.TryRemove(__instance);
            return false;
        }

        Category1FloatMenuTracker.CallUpdateBaseColor(__instance);
        var baseColor = Category1FloatMenuTracker.BaseColorRef(__instance);
        var alpha = baseColor.a;

        float outerPad;
        if (meta.Radius <= 0)
        {
            Widgets.DrawBoxSolid(rect, new Color(0.075f, 0.085f, 0.098f, 0.95f * alpha));
            UiSkin.DrawOnePixelBorder(rect, new Color(1f, 1f, 1f, 0.16f * alpha));
            outerPad = 3f;
        }
        else
        {
            var panelFill = UiSkin.FloatMenuFill;
            panelFill.a *= alpha;
            var panelBorder = UiSkin.FloatMenuBorder;
            panelBorder.a *= alpha;
            UiSkin.DrawFlatSurface(rect, panelFill, panelBorder, meta.Radius);
            outerPad = OuterPadding;
        }

        var contentRect = GenUI.ContractedBy(rect, outerPad);
        var usingScrollbar = Category1FloatMenuTracker.GetUsingScrollbar(__instance);

        var prevColor = GUI.color;
        GUI.color = baseColor;
        Text.Font = GameFont.Small;
        Category1OptionsScope.FloatMenuContextDepth++;
        try
        {
            var cur = new Vector2(contentRect.x, contentRect.y);
            var maxViewHeight = Category1FloatMenuTracker.GetMaxViewHeight(__instance);
            var colWidth = Category1FloatMenuTracker.GetColumnWidth(__instance);
            var totalWidth = Category1FloatMenuTracker.GetTotalWidth(__instance);
            var totalViewHeight = Category1FloatMenuTracker.GetTotalViewHeight(__instance);

            if (usingScrollbar)
            {
                colWidth -= 10f;
                cur = Vector2.zero;
                ref var scrollPos = ref Category1FloatMenuTracker.ScrollPositionRef(__instance);
                Widgets.BeginScrollView(contentRect, ref scrollPos, new Rect(0f, 0f, totalWidth - 16f, totalViewHeight));
            }

            var options = Category1FloatMenuTracker.OptionsRef(__instance);
            for (var i = 0; i < options.Count; i++)
            {
                var opt = options[i];
                var reqHeight = opt.RequiredHeight;
                if (!usingScrollbar && cur.y - contentRect.y + reqHeight - 1f > maxViewHeight)
                {
                    cur.y = contentRect.y;
                    cur.x += colWidth - 1f;
                }
                else if (usingScrollbar && cur.y + reqHeight - 1f > maxViewHeight)
                {
                    cur.y = 0f;
                    cur.x += colWidth - 1f;
                }

                var optRect = new Rect(cur.x, cur.y, colWidth, reqHeight);
                cur.y += reqHeight - 1f;

                var isSelected = !opt.Disabled &&
                                 !string.IsNullOrEmpty(meta.SelectedLabel) &&
                                 string.Equals(opt.Label, meta.SelectedLabel, StringComparison.OrdinalIgnoreCase);

                if (DrawCategory1Option(opt, optRect, __instance.givesColonistOrders, __instance, alpha, isSelected, meta.Radius))
                {
                    Find.WindowStack.TryRemove(__instance);
                    break;
                }
            }

            if (usingScrollbar)
            {
                Widgets.EndScrollView();
            }
        }
        finally
        {
            Category1OptionsScope.FloatMenuContextDepth--;
        }

        if (Event.current.type == EventType.MouseDown)
        {
            Event.current.Use();
            __instance.Close();
        }

        GUI.color = prevColor;
        return false;
    }

    private static bool DrawCategory1Option(
        FloatMenuOption opt,
        Rect rect,
        bool colonistOrdering,
        FloatMenu floatMenu,
        float panelAlpha,
        bool isSelected,
        int panelRadius)
    {
        var capsuleRect = new Rect(rect.x, rect.y, rect.width, Mathf.Max(18f, rect.height - 2f));
        var disabled = opt.Disabled;
        var hover = !disabled && Mouse.IsOver(capsuleRect);
        var optFont = Category1FloatMenuTracker.OptionSizeModeRef(opt) == FloatMenuSizeMode.Tiny
            ? GameFont.Tiny
            : GameFont.Small;

        var prevFont = Text.Font;
        Text.Font = optFont;

        if (opt.tooltip.HasValue)
        {
            TooltipHandler.TipRegion(capsuleRect, opt.tooltip.Value);
        }

        var extraRect = Rect.zero;
        var mouseOverExtra = false;
        if (opt.extraPartWidth != 0f)
        {
            var extraX = capsuleRect.xMax - opt.extraPartWidth - 6f;
            extraRect = new Rect(extraX, capsuleRect.y, opt.extraPartWidth, Mathf.Min(30f, capsuleRect.height));
            mouseOverExtra = Mouse.IsOver(extraRect);
        }

        if (!disabled)
        {
            MouseoverSounds.DoRegion(capsuleRect);
        }

        if (hover && !mouseOverExtra)
        {
            var hoverBg = UiSkin.FloatMenuItemHover;
            hoverBg.a *= panelAlpha;
            if (panelRadius <= 0)
            {
                Widgets.DrawBoxSolid(capsuleRect, hoverBg);
            }
            else
            {
                UiSkin.DrawRounded(capsuleRect, Mathf.Max(3, panelRadius - 1), hoverBg);
            }
        }

        var textColor = disabled
            ? UiSkin.FloatMenuItemDisabled
            : (hover || isSelected ? Color.white : UiSkin.FloatMenuItemText);
        textColor.a *= panelAlpha;

        const float padX = 10f;
        var rightReserve = padX + (isSelected ? 14f : 0f) + (opt.extraPartWidth != 0f ? opt.extraPartWidth + 6f : 0f);
        var textRect = new Rect(
            capsuleRect.x + padX,
            capsuleRect.y,
            Mathf.Max(0f, capsuleRect.width - padX - rightReserve),
            capsuleRect.height);

        UiSkin.DrawLabelMenuItem(textRect, opt.Label, textColor, bold: isSelected, font: optFont);

        if (isSelected)
        {
            const float dotSize = 6f;
            var dotRect = new Rect(
                capsuleRect.xMax - padX - dotSize,
                Mathf.Round(capsuleRect.y + (capsuleRect.height - dotSize) * 0.5f),
                dotSize,
                dotSize);
            var prev = GUI.color;
            var dotColor = panelRadius <= 0
                ? new Color(1f, 1f, 1f, 0.85f * panelAlpha)
                : new Color(UiSkin.FloatMenuDot.r, UiSkin.FloatMenuDot.g, UiSkin.FloatMenuDot.b, UiSkin.FloatMenuDot.a * panelAlpha);
            GUI.color = dotColor;
            if (panelRadius <= 0)
            {
                Widgets.DrawBoxSolid(dotRect, dotColor);
            }
            else
            {
                GUI.DrawTexture(dotRect, UiSkin.DotIcon, ScaleMode.ScaleToFit, alphaBlend: true);
            }
            GUI.color = prev;
        }

        if (opt.extraPartOnGUI != null)
        {
            var prev = GUI.color;
            var clickedExtra = opt.extraPartOnGUI(extraRect);
            GUI.color = prev;
            if (clickedExtra)
            {
                Text.Font = prevFont;
                return true;
            }
        }

        if (hover && opt.mouseoverGuiAction != null)
        {
            opt.mouseoverGuiAction(capsuleRect);
        }

        if (opt.tutorTag != null)
        {
            UIHighlighter.HighlightOpportunity(capsuleRect, opt.tutorTag);
        }

        Text.Font = prevFont;

        if (!Widgets.ButtonInvisible(capsuleRect, doMouseoverSound: true))
        {
            return false;
        }

        if (opt.tutorTag != null && !TutorSystem.AllowAction(opt.tutorTag))
        {
            return false;
        }

        opt.Chosen(colonistOrdering, floatMenu);
        if (opt.tutorTag != null)
        {
            TutorSystem.Notify_Event(opt.tutorTag);
        }
        return true;
    }
}
