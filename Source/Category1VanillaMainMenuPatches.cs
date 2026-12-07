using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace UiAndUiui;

/// <summary>
/// Styles RimWorld's vanilla MainMenuDrawer controls (dark flat buttons with Variant 5 font,
/// primary action button in the chosen accent color) without conflicting with external login overlays.
/// </summary>
[HarmonyPatch(typeof(MainMenuDrawer), nameof(MainMenuDrawer.DoMainMenuControls), new[] { typeof(Rect), typeof(bool) })]
internal static class Patch_MainMenuDrawer_DoMainMenuControls_Category1
{
    public static void Prefix(bool anyMapFiles, out (bool Active, string? PrevPrimary, bool PrevContinue) __state)
    {
        if (UiAndUiuiMod.Settings == null ||
            !UiAndUiuiMod.Settings.StyleVanillaMainMenu ||
            HasExternalMainMenuOverlay())
        {
            __state = (false, null, false);
            return;
        }

        __state = (true, Category1OptionsScope.ActivePrimaryButtonLabel, Category1OptionsScope.VanillaMainMenuContinueDrawn);
        Category1OptionsScope.GenericWindowDepth++;
        Category1OptionsScope.VanillaMainMenuDepth++;
        Category1OptionsScope.VanillaMainMenuContinueDrawn = false;

        if (Current.ProgramState == ProgramState.Entry)
        {
            Category1OptionsScope.ActivePrimaryButtonLabel = anyMapFiles
                ? "ContinueGame".Translate().ToString()
                : "NewColony".Translate().ToString();
        }
    }

    public static void Finalizer((bool Active, string? PrevPrimary, bool PrevContinue) __state)
    {
        if (!__state.Active)
        {
            return;
        }

        if (Category1OptionsScope.VanillaMainMenuDepth > 0)
        {
            Category1OptionsScope.VanillaMainMenuDepth--;
        }

        if (Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }

        Category1OptionsScope.ActivePrimaryButtonLabel = __state.PrevPrimary;
        Category1OptionsScope.VanillaMainMenuContinueDrawn = __state.PrevContinue;
    }

    private static bool HasExternalMainMenuOverlay()
    {
        var windows = Find.WindowStack?.Windows;
        if (windows == null)
        {
            return false;
        }

        for (var i = 0; i < windows.Count; i++)
        {
            var name = windows[i]?.GetType().Name;
            if (string.Equals(name, "AmityLoginWindow", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
