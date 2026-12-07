using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace UiAndUiui;

internal static class Category1LoadingScope
{
    internal static int RegistrationDepth;
    internal static int LoadingWindowDepth;
    internal static int ModSummaryDepth;
    internal static readonly HashSet<int> LoadingImmediateWindowIds = new();

    private static readonly FieldInfo? BgField = AccessTools.Field(typeof(ModSummaryWindow), "ModInfoListBackground");
    private static readonly FieldInfo? ItemBgField = AccessTools.Field(typeof(ModSummaryWindow), "ModInfoListItemBackground");
    private static readonly FieldInfo? ItemIncompatField = AccessTools.Field(typeof(ModSummaryWindow), "ModInfoListItemBackgroundIncompatible");
    private static readonly FieldInfo? ItemDisabledField = AccessTools.Field(typeof(ModSummaryWindow), "ModInfoListItemBackgroundDisabled");

    internal static readonly Color ModInfoListBackground = ReadColor(BgField, new Color(0.13f, 0.13f, 0.13f, 1f));
    internal static readonly Color ModInfoListItemBackground = ReadColor(ItemBgField, new Color(0.32f, 0.32f, 0.32f, 1f));
    internal static readonly Color ModInfoListItemBackgroundIncompatible = ReadColor(ItemIncompatField, new Color(0.31f, 0.29f, 0.15f, 1f));
    internal static readonly Color ModInfoListItemBackgroundDisabled = ReadColor(ItemDisabledField, new Color(0.10f, 0.10f, 0.10f, 1f));

    private static Color ReadColor(FieldInfo? field, Color fallback) =>
        field != null ? (Color)field.GetValue(null)! : fallback;

    internal static bool ColorApprox(Color a, Color b) =>
        Mathf.Abs(a.r - b.r) < 0.015f &&
        Mathf.Abs(a.g - b.g) < 0.015f &&
        Mathf.Abs(a.b - b.b) < 0.015f &&
        Mathf.Abs(a.a - b.a) < 0.015f;
}

[HarmonyPatch(typeof(LongEventHandler), nameof(LongEventHandler.LongEventsOnGUI))]
internal static class Patch_LongEventHandler_LongEventsOnGUI
{
    public static void Prefix()
    {
        Category1LoadingScope.RegistrationDepth++;
        Category1LoadingScope.LoadingWindowDepth++;
        Category1OptionsScope.GenericWindowDepth++;
    }

    public static void Finalizer()
    {
        if (Category1LoadingScope.RegistrationDepth > 0)
        {
            Category1LoadingScope.RegistrationDepth--;
        }
        if (Category1LoadingScope.LoadingWindowDepth > 0)
        {
            Category1LoadingScope.LoadingWindowDepth--;
        }
        if (Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }
    }
}

[HarmonyPatch(
    typeof(WindowStack),
    nameof(WindowStack.ImmediateWindow),
    new[]
    {
        typeof(int),
        typeof(Rect),
        typeof(WindowLayer),
        typeof(Action),
        typeof(bool),
        typeof(bool),
        typeof(float),
        typeof(Action),
        typeof(bool)
    })]
internal static class Patch_WindowStack_ImmediateWindow_LoadingTrack
{
    public static void Prefix(int ID)
    {
        if (Category1LoadingScope.RegistrationDepth > 0)
        {
            Category1LoadingScope.LoadingImmediateWindowIds.Add(ID);
        }
    }
}

[HarmonyPatch(typeof(Window), "InnerWindowOnGUI", new[] { typeof(int) })]
internal static class Patch_Window_InnerWindowOnGUI_LoadingScope
{
    public static void Prefix(Window __instance, int __0, out bool __state)
    {
        if (__instance.GetType().Name == "ImmediateWindow" &&
            Category1LoadingScope.LoadingImmediateWindowIds.Contains(__0))
        {
            Category1LoadingScope.LoadingWindowDepth++;
            Category1OptionsScope.GenericWindowDepth++;
            __state = true;
        }
        else
        {
            __state = false;
        }
    }

    public static void Finalizer(bool __state)
    {
        if (!__state) return;

        if (Category1LoadingScope.LoadingWindowDepth > 0)
        {
            Category1LoadingScope.LoadingWindowDepth--;
        }
        if (Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }
    }
}

[HarmonyPatch(typeof(ModSummaryWindow), "DrawContents", new[] { typeof(Rect) })]
internal static class Patch_ModSummaryWindow_DrawContents_LoadingScope
{
    public static void Prefix()
    {
        Category1LoadingScope.ModSummaryDepth++;
    }

    public static void Finalizer()
    {
        if (Category1LoadingScope.ModSummaryDepth > 0)
        {
            Category1LoadingScope.ModSummaryDepth--;
        }
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawShadowAround), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawShadowAround_Loading
{
    public static bool Prefix(Rect rect)
    {
        if (Category1LoadingScope.LoadingWindowDepth <= 0)
        {
            return true;
        }

        UiSkin.DrawSoftWindowShadow(rect, radius: 10, alpha: 0.9f);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawBoxSolid), new[] { typeof(Rect), typeof(Color) })]
internal static class Patch_Widgets_DrawBoxSolid_LoadingModSummary
{
    public static bool Prefix(Rect rect, Color color)
    {
        if (Category1LoadingScope.ModSummaryDepth <= 0)
        {
            return true;
        }

        if (Category1LoadingScope.ColorApprox(color, Category1LoadingScope.ModInfoListBackground))
        {
            UiSkin.DrawFlatSurface(rect, new Color(0f, 0f, 0f, 0.24f), UiSkin.CardBorder, radius: 7);
            return false;
        }

        if (Category1LoadingScope.ColorApprox(color, Category1LoadingScope.ModInfoListItemBackground))
        {
            UiSkin.DrawFlatSurface(rect, UiSkin.FlatFill, UiSkin.FlatBorder, radius: 6);
            return false;
        }

        if (Category1LoadingScope.ColorApprox(color, Category1LoadingScope.ModInfoListItemBackgroundIncompatible))
        {
            UiSkin.DrawFlatSurface(
                rect,
                new Color(0.85f, 0.65f, 0.20f, 0.16f),
                new Color(0.95f, 0.75f, 0.28f, 0.55f),
                radius: 6);
            return false;
        }

        if (Category1LoadingScope.ColorApprox(color, Category1LoadingScope.ModInfoListItemBackgroundDisabled))
        {
            UiSkin.DrawFlatSurface(
                rect,
                new Color(1f, 1f, 1f, 0.015f),
                new Color(1f, 1f, 1f, 0.06f),
                radius: 6);
            return false;
        }

        return true;
    }
}
