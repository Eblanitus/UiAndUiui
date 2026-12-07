using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace UiAndUiui;

internal sealed class Category1WindowMeta
{
    public bool IsCategory1;
}

public static class Category1WindowTracker
{
    private static readonly ConditionalWeakTable<Window, Category1WindowMeta> Table = new();
    private static readonly HashSet<Type> ExplicitIncludedTypes = new();
    private static readonly HashSet<Type> ExplicitExcludedTypes = new();
    private static readonly List<string> ExcludedNamespacePrefixes = new() { "Amity" };

    /// <summary>
    /// Allows addon mods to register custom window types to be styled as Category 1 dialogs.
    /// </summary>
    public static void RegisterCategory1WindowType(Type windowType)
    {
        if (windowType != null)
        {
            ExplicitIncludedTypes.Add(windowType);
        }
    }

    /// <summary>
    /// Allows addon mods to explicitly exclude a window type from generic Category 1 styling.
    /// </summary>
    public static void RegisterExcludedWindowType(Type windowType)
    {
        if (windowType != null)
        {
            ExplicitExcludedTypes.Add(windowType);
        }
    }

    /// <summary>
    /// Allows addon mods to exclude an entire namespace prefix from generic Category 1 styling.
    /// </summary>
    public static void RegisterExcludedNamespacePrefix(string prefix)
    {
        if (!string.IsNullOrWhiteSpace(prefix) && !ExcludedNamespacePrefixes.Contains(prefix))
        {
            ExcludedNamespacePrefixes.Add(prefix);
        }
    }

    public static bool IsExcludedWindow(Window? window)
    {
        if (window == null || window is FloatMenu || window is Screen_Credits)
        {
            return true;
        }

        var type = window.GetType();
        if (type.Name == "ImmediateWindow")
        {
            return true;
        }

        if (ExplicitIncludedTypes.Contains(type))
        {
            return false;
        }

        if (ExplicitExcludedTypes.Contains(type))
        {
            return true;
        }

        var ns = type.Namespace;
        if (!string.IsNullOrEmpty(ns))
        {
            for (var i = 0; i < ExcludedNamespacePrefixes.Count; i++)
            {
                if (ns!.StartsWith(ExcludedNamespacePrefixes[i], StringComparison.Ordinal))
                {
                    return true;
                }
            }
        }

        return false;
    }

    internal static bool IsExplicitCategory1Type(Window window) =>
        ExplicitIncludedTypes.Contains(window.GetType())
        || window is Dialog_Options
            or Page_ModsConfig
            or Dialog_KeyBindings
            or Dialog_AddPreferredName
            or Dialog_ModSettings
            or Dialog_ResolutionConfirm
            or Dialog_ModList
            or Dialog_SaveFileList_Load
            or Dialog_MessageBox
            or MainTabWindow_Menu;

    internal static bool ShouldTrackAsCategory1(Window window)
    {
        if (IsExcludedWindow(window))
        {
            return false;
        }

        if (window is RimWorld.Planet.WorldInspectPane)
        {
            return Current.ProgramState != ProgramState.Playing;
        }

        if (IsExplicitCategory1Type(window))
        {
            return true;
        }

        if (Current.ProgramState != ProgramState.Playing)
        {
            return true;
        }

        return Category1OptionsScope.IsInCategory1ParentExecution;
    }

    internal static void RegisterIfCategory1(Window window)
    {
        if (!ShouldTrackAsCategory1(window))
        {
            return;
        }

        var meta = Table.GetOrCreateValue(window);
        meta.IsCategory1 = true;
    }

    public static bool IsCategory1(Window window)
    {
        if (IsExcludedWindow(window))
        {
            return false;
        }

        if (window is RimWorld.Planet.WorldInspectPane)
        {
            return Current.ProgramState != ProgramState.Playing;
        }

        if (Table.TryGetValue(window, out var meta) && meta.IsCategory1)
        {
            return true;
        }

        if (IsExplicitCategory1Type(window) || Current.ProgramState != ProgramState.Playing)
        {
            var created = Table.GetOrCreateValue(window);
            created.IsCategory1 = true;
            return true;
        }

        return false;
    }

    public static bool HasAnyOpenCategory1Window()
    {
        var windows = Find.WindowStack?.Windows;
        if (windows == null)
        {
            return false;
        }

        for (var i = 0; i < windows.Count; i++)
        {
            if (IsCategory1(windows[i]))
            {
                return true;
            }
        }

        return false;
    }
}

public static class Category1OptionsScope
{
    public static int WindowDepth;
    public static int ContentDepth;
    public static int ModsWindowDepth;
    public static int ModsDragPopupDepth;
    public static int GenericWindowDepth;
    public static int VanillaMainMenuDepth;
    public static int FloatMenuContextDepth;
    public static int ChildParentContextDepth;
    public static int CustomSearchWidgetDepth;

    public static Window? CurrentGenericWindow;
    public static Dialog_MessageBox? CurrentMessageBox;
    public static bool MessageBoxButtonADrawn;
    public static bool VanillaMainMenuContinueDrawn;

    public static Rect? CurrentCheckboxRowRect;
    public static Rect? CurrentRadioRowRect;
    public static string? ActivePrimaryButtonLabel;
    public static string? LastClickedButtonLabel;
    public static int LastClickedButtonFrame = -1;

    public static bool IsInOptionsWindow => WindowDepth > 0;
    public static bool IsInOptionsContent => WindowDepth > 0 && ContentDepth > 0;
    public static bool IsInModsWindow => ModsWindowDepth > 0;
    public static bool IsInModsOrDrag => ModsWindowDepth > 0 || ModsDragPopupDepth > 0;
    public static bool IsInOptionsOrModsWindow => WindowDepth > 0 || ModsWindowDepth > 0;
    public static bool IsInVanillaMainMenu => VanillaMainMenuDepth > 0;
    public static bool IsInCategory1GenericWindow => WindowDepth > 0 || ModsWindowDepth > 0 || GenericWindowDepth > 0;
    public static bool IsInCategory1Dialog => IsInCategory1GenericWindow || ModsDragPopupDepth > 0;

    public static bool IsInCategory1ParentExecution =>
        IsInCategory1GenericWindow || FloatMenuContextDepth > 0 || ChildParentContextDepth > 0;
}

[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.Add), new[] { typeof(Window) })]
internal static class Patch_WindowStack_Add_Category1Window
{
    public static void Prefix(Window window)
    {
        Category1WindowTracker.RegisterIfCategory1(window);
    }
}

[HarmonyPatch(typeof(Window), nameof(Window.OnCloseRequest))]
internal static class Patch_Window_OnCloseRequest_Category1Scope
{
    public static void Prefix(Window __instance, out bool __state)
    {
        if (Category1WindowTracker.IsCategory1(__instance))
        {
            Category1OptionsScope.ChildParentContextDepth++;
            __state = true;
        }
        else
        {
            __state = false;
        }
    }

    public static void Finalizer(bool __state)
    {
        if (__state && Category1OptionsScope.ChildParentContextDepth > 0)
        {
            Category1OptionsScope.ChildParentContextDepth--;
        }
    }
}

[HarmonyPatch(typeof(Window), "InnerWindowOnGUI", new[] { typeof(int) })]
internal static class Patch_Window_InnerWindowOnGUI_OptionsScope
{
    public static void Prefix(Window __instance, out (int Kind, Window? PrevWindow) __state)
    {
        var prev = Category1OptionsScope.CurrentGenericWindow;
        if (__instance is Dialog_Options)
        {
            Category1OptionsScope.WindowDepth++;
            Category1OptionsScope.CurrentGenericWindow = __instance;
            __state = (1, prev);
        }
        else if (__instance is Page_ModsConfig)
        {
            Category1OptionsScope.ModsWindowDepth++;
            Category1OptionsScope.CurrentGenericWindow = __instance;
            __state = (2, prev);
        }
        else if (Category1WindowTracker.IsCategory1(__instance))
        {
            Category1OptionsScope.GenericWindowDepth++;
            Category1OptionsScope.CurrentGenericWindow = __instance;
            __state = (3, prev);
        }
        else
        {
            __state = (0, prev);
        }
    }

    public static void Finalizer((int Kind, Window? PrevWindow) __state)
    {
        if (__state.Kind == 1 && Category1OptionsScope.WindowDepth > 0)
        {
            Category1OptionsScope.WindowDepth--;
        }
        else if (__state.Kind == 2 && Category1OptionsScope.ModsWindowDepth > 0)
        {
            Category1OptionsScope.ModsWindowDepth--;
        }
        else if (__state.Kind == 3 && Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }

        Category1OptionsScope.CurrentGenericWindow = __state.PrevWindow;
    }
}

[HarmonyPatch(typeof(Dialog_MessageBox), nameof(Dialog_MessageBox.DoWindowContents), new[] { typeof(Rect) })]
internal static class Patch_Dialog_MessageBox_DoWindowContents_Category1Scope
{
    public static void Prefix(Dialog_MessageBox __instance, out (Dialog_MessageBox? PrevBox, bool PrevDrawn) __state)
    {
        __state = (Category1OptionsScope.CurrentMessageBox, Category1OptionsScope.MessageBoxButtonADrawn);
        if (Category1OptionsScope.IsInCategory1GenericWindow)
        {
            Category1OptionsScope.CurrentMessageBox = __instance;
            Category1OptionsScope.MessageBoxButtonADrawn = false;
        }
    }

    public static void Finalizer((Dialog_MessageBox? PrevBox, bool PrevDrawn) __state)
    {
        Category1OptionsScope.CurrentMessageBox = __state.PrevBox;
        Category1OptionsScope.MessageBoxButtonADrawn = __state.PrevDrawn;
    }
}

[HarmonyPatch(typeof(Dialog_Options), nameof(Dialog_Options.PostOpen))]
internal static class Patch_Dialog_Options_PostOpen
{
    public static void Postfix(Dialog_Options __instance, ref bool ___hasModSettings)
    {
        __instance.doCloseButton = false;
        __instance.doCloseX = true;
        // Keep the "Mod Options" tab visible so "Open mod list" is always reachable.
        ___hasModSettings = true;
    }
}

[HarmonyPatch(typeof(Dialog_Options), "DoOptions", new[] { typeof(OptionCategoryDef), typeof(Rect) })]
internal static class Patch_Dialog_Options_DoOptions
{
    public static void Prefix(out bool __state)
    {
        if (Category1OptionsScope.IsInOptionsWindow)
        {
            Category1OptionsScope.ContentDepth++;
            __state = true;
        }
        else
        {
            __state = false;
        }
    }

    public static void Finalizer(bool __state)
    {
        if (__state && Category1OptionsScope.ContentDepth > 0)
        {
            Category1OptionsScope.ContentDepth--;
        }
    }
}

[HarmonyPatch(typeof(Dialog_Options), "DoCategoryRow", new[] { typeof(Rect), typeof(OptionCategoryDef) })]
internal static class Patch_Dialog_Options_DoCategoryRow
{
    public static bool Prefix(
        Rect r,
        OptionCategoryDef optionCategory,
        ref OptionCategoryDef ___selectedCategory,
        ref Mod? ___selectedMod)
    {
        var active = optionCategory == ___selectedCategory;
        var hover = Mouse.IsOver(r);

        var fill = active
            ? UiSkin.TabActiveFill
            : (hover ? UiSkin.FlatFillHover : UiSkin.FlatFill);
        var border = active
            ? UiSkin.TabActiveBorder
            : (hover ? UiSkin.FlatBorderHover : UiSkin.FlatBorder);

        UiSkin.DrawFlatSurface(r, fill, border, UiSkin.CornerRadius);

        if (Widgets.ButtonInvisible(r, doMouseoverSound: true))
        {
            ___selectedCategory = optionCategory;
            ___selectedMod = null;
            SoundDefOf.Click.PlayOneShotOnCamera();
        }

        var iconX = r.x + 10f;
        if (!GenText.NullOrEmpty(optionCategory.texPath))
        {
            var iconTex = ContentFinder<Texture2D>.Get(optionCategory.texPath, reportFailure: false);
            if (iconTex != null)
            {
                var iconRect = new Rect(iconX, r.y + (r.height - 20f) * 0.5f, 20f, 20f);
                var prev = GUI.color;
                GUI.color = active ? Color.white : (hover ? Color.white : new Color(1f, 1f, 1f, 0.84f));
                GUI.DrawTexture(iconRect, iconTex);
                GUI.color = prev;
            }
        }

        var labelX = iconX + 28f;
        var labelRect = new Rect(labelX, r.y, Mathf.Max(0f, r.xMax - labelX - 6f), r.height);
        var label = optionCategory.label.CapitalizeFirst();
        UiSkin.DrawLabelVariant5Fit(
            labelRect,
            label,
            TextAnchor.MiddleLeft,
            active ? Color.white : (hover ? Color.white : UiSkin.Variant5Text));

        return false;
    }
}

[HarmonyPatch(typeof(Dialog_Options), "DoModOptions", new[] { typeof(Listing_Standard) })]
internal static class Patch_Dialog_Options_DoModOptions
{
    public static void Prefix(Listing_Standard listing)
    {
        var btnRect = listing.GetRect(38f);
        if (UiSkin.AccentSoftButton(btnRect, "Открыть список модов"))
        {
            Find.WindowStack.Add(new Page_ModsConfig());
        }
        listing.Gap(10f);
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawWindowBackground), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawWindowBackground_Options
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1Dialog)
        {
            return true;
        }

        UiSkin.DrawFlatSurface(rect, UiSkin.OptionsPanelFill, UiSkin.OptionsPanelBorder, radius: 10);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawMenuSection), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawMenuSection_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        UiSkin.DrawFlatSurface(rect, UiSkin.FlatFill, UiSkin.FlatBorder, UiSkin.CornerRadius);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.CloseButtonFor), new[] { typeof(Rect) })]
internal static class Patch_Widgets_CloseButtonFor_Options
{
    public static bool Prefix(Rect rectToClose, ref bool __result)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        __result = UiSkin.OptionsCloseButton(rectToClose);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawOptionBackground), new[] { typeof(Rect), typeof(bool) })]
internal static class Patch_Widgets_DrawOptionBackground_Options
{
    public static bool Prefix(Rect rect, bool selected)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        var hover = Mouse.IsOver(rect);
        var fill = selected
            ? UiSkin.TabActiveFill
            : (hover ? UiSkin.FlatFillHover : UiSkin.FlatFill);
        var border = selected
            ? UiSkin.TabActiveBorder
            : (hover ? UiSkin.FlatBorderHover : UiSkin.FlatBorder);

        UiSkin.DrawFlatSurface(rect, fill, border, UiSkin.CornerRadius);
        return false;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    nameof(Widgets.CheckboxLabeled),
    new[]
    {
        typeof(Rect),
        typeof(string),
        typeof(bool),
        typeof(bool),
        typeof(Texture2D),
        typeof(Texture2D),
        typeof(bool),
        typeof(bool)
    },
    new[]
    {
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Ref,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal
    })]
internal static class Patch_Widgets_CheckboxLabeled_Options
{
    public static void Prefix(Rect rect, out Rect? __state)
    {
        __state = Category1OptionsScope.CurrentCheckboxRowRect;
        if (Category1OptionsScope.IsInCategory1GenericWindow)
        {
            Category1OptionsScope.CurrentCheckboxRowRect = rect;
        }
    }

    public static void Finalizer(Rect? __state)
    {
        Category1OptionsScope.CurrentCheckboxRowRect = __state;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    nameof(Widgets.CheckboxDraw),
    new[]
    {
        typeof(float),
        typeof(float),
        typeof(bool),
        typeof(bool),
        typeof(float),
        typeof(Texture2D),
        typeof(Texture2D)
    })]
internal static class Patch_Widgets_CheckboxDraw_Options
{
    public static bool Prefix(
        float x,
        float y,
        bool active,
        bool disabled,
        float size,
        Texture2D? texChecked,
        Texture2D? texUnchecked)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow || texChecked != null || texUnchecked != null)
        {
            return true;
        }

        var rowHover = Category1OptionsScope.CurrentCheckboxRowRect.HasValue &&
                       Mouse.IsOver(Category1OptionsScope.CurrentCheckboxRowRect.Value);
        UiSkin.CheckboxVariant4(x, y, active, disabled, size, rowHover);
        return false;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    "ButtonTextWorker",
    new[]
    {
        typeof(Rect),
        typeof(string),
        typeof(bool),
        typeof(bool),
        typeof(Color),
        typeof(bool),
        typeof(bool),
        typeof(TextAnchor?)
    })]
internal static class Patch_Widgets_ButtonTextWorker_Options
{
    public static bool Prefix(
        Rect rect,
        string label,
        bool drawBackground,
        bool doMouseoverSound,
        bool active,
        TextAnchor? overrideTextAnchor,
        ref Widgets.DraggableResult __result)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow || !drawBackground)
        {
            return true;
        }

        var isOkButtonInOptions = Category1OptionsScope.IsInOptionsWindow &&
                                  !Category1OptionsScope.IsInOptionsContent &&
                                  string.Equals(label, "OK".Translate(), StringComparison.Ordinal);
        if (isOkButtonInOptions)
        {
            __result = Widgets.DraggableResult.Idle;
            return false;
        }

        var anchor = overrideTextAnchor ?? TextAnchor.MiddleCenter;
        bool clicked;

        if (Category1OptionsScope.CurrentMessageBox is { } msgBox)
        {
            var isButtonA = !Category1OptionsScope.MessageBoxButtonADrawn &&
                            !string.IsNullOrEmpty(msgBox.buttonAText) &&
                            (string.Equals(label, msgBox.buttonAText, StringComparison.Ordinal) ||
                             (label.StartsWith(msgBox.buttonAText, StringComparison.Ordinal) &&
                              label.Length > msgBox.buttonAText.Length &&
                              label.EndsWith(")", StringComparison.Ordinal) &&
                              (label[msgBox.buttonAText.Length] == '(' || label[msgBox.buttonAText.Length] == ' ')));

            if (isButtonA)
            {
                Category1OptionsScope.MessageBoxButtonADrawn = true;
                var isDestructiveTint = msgBox.buttonADestructive ||
                                        (GUI.color.r > 0.9f && GUI.color.g < 0.4f && GUI.color.b < 0.45f);
                clicked = isDestructiveTint
                    ? UiSkin.DestructiveDarkButton(rect, label, active, doMouseoverSound, anchor)
                    : UiSkin.PrimaryButtonH(rect, label, active, doMouseoverSound, anchor);
            }
            else
            {
                clicked = UiSkin.SecondaryButtonFlat(rect, label, active, doMouseoverSound, anchor);
            }
        }
        else if (IsPrimaryActionButton(label))
        {
            clicked = UiSkin.PrimaryButtonH(rect, label, active, doMouseoverSound, anchor);
        }
        else if (Category1OptionsScope.IsInVanillaMainMenu)
        {
            clicked = UiSkin.SecondaryButtonSolidDark(rect, label, active, doMouseoverSound, anchor);
        }
        else
        {
            clicked = UiSkin.SecondaryButtonFlat(rect, label, active, doMouseoverSound, anchor);
            if (clicked && Category1OptionsScope.IsInOptionsContent)
            {
                Category1OptionsScope.LastClickedButtonLabel = label;
                Category1OptionsScope.LastClickedButtonFrame = Time.frameCount;
            }
        }

        __result = clicked ? Widgets.DraggableResult.Pressed : Widgets.DraggableResult.Idle;
        return false;
    }

    private static bool IsPrimaryActionButton(string label)
    {
        if (Category1OptionsScope.IsInVanillaMainMenu)
        {
            if (string.Equals(label, "ContinueGame".Translate(), StringComparison.Ordinal))
            {
                Category1OptionsScope.VanillaMainMenuContinueDrawn = true;
                return true;
            }

            if (!Category1OptionsScope.VanillaMainMenuContinueDrawn &&
                string.Equals(label, "NewColony".Translate(), StringComparison.Ordinal))
            {
                return true;
            }

            return false;
        }

        if (!string.IsNullOrEmpty(Category1OptionsScope.ActivePrimaryButtonLabel) &&
            string.Equals(label, Category1OptionsScope.ActivePrimaryButtonLabel, StringComparison.Ordinal))
        {
            return true;
        }

        if (Category1OptionsScope.IsInModsWindow)
        {
            return string.Equals(label, "SaveModChanges".Translate(), StringComparison.Ordinal);
        }

        if (Category1OptionsScope.CurrentGenericWindow is Dialog_KeyBindings)
        {
            return string.Equals(label, "OK".Translate(), StringComparison.Ordinal);
        }

        if (Category1OptionsScope.CurrentGenericWindow is Dialog_ResolutionConfirm)
        {
            return string.Equals(label, "ResolutionKeep".Translate(), StringComparison.Ordinal);
        }

        if (Category1OptionsScope.CurrentGenericWindow is Dialog_CreateXenotype)
        {
            return string.Equals(label, "SaveAndApply".Translate(), StringComparison.Ordinal) ||
                   string.Equals(label, "Accept".Translate(), StringComparison.Ordinal);
        }

        if (!Category1OptionsScope.IsInOptionsWindow)
        {
            return string.Equals(label, "OK".Translate(), StringComparison.Ordinal) ||
                   string.Equals(label, "Confirm".Translate(), StringComparison.Ordinal) ||
                   string.Equals(label, "Accept".Translate(), StringComparison.Ordinal);
        }

        return false;
    }
}

[HarmonyPatch(
    typeof(Page),
    "DoBottomButtons",
    new[] { typeof(Rect), typeof(string), typeof(string), typeof(Action), typeof(bool), typeof(bool) })]
internal static class Patch_Page_DoBottomButtons_Category1
{
    public static void Prefix(string? nextLabel, bool showNext, out string? __state)
    {
        __state = Category1OptionsScope.ActivePrimaryButtonLabel;
        if (Category1OptionsScope.IsInCategory1GenericWindow && showNext)
        {
            Category1OptionsScope.ActivePrimaryButtonLabel = string.IsNullOrEmpty(nextLabel)
                ? "Next".Translate().ToString()
                : nextLabel;
        }
    }

    public static void Finalizer(string? __state)
    {
        Category1OptionsScope.ActivePrimaryButtonLabel = __state;
    }
}

[HarmonyPatch(typeof(Page_SelectStartingSite), "DoCustomBottomButtons")]
internal static class Patch_Page_SelectStartingSite_DoCustomBottomButtons
{
    public static void Prefix(Page_SelectStartingSite __instance, out (Window? PrevWindow, string? PrevPrimary) __state)
    {
        __state = (Category1OptionsScope.CurrentGenericWindow, Category1OptionsScope.ActivePrimaryButtonLabel);
        Category1OptionsScope.GenericWindowDepth++;
        Category1OptionsScope.CurrentGenericWindow = __instance;
        Category1OptionsScope.ActivePrimaryButtonLabel = "Next".Translate().ToString();
    }

    public static void Finalizer((Window? PrevWindow, string? PrevPrimary) __state)
    {
        if (Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }

        Category1OptionsScope.CurrentGenericWindow = __state.PrevWindow;
        Category1OptionsScope.ActivePrimaryButtonLabel = __state.PrevPrimary;
    }
}

[HarmonyPatch(typeof(RimWorld.Planet.WorldInspectPane), nameof(RimWorld.Planet.WorldInspectPane.ExtraOnGUI))]
internal static class Patch_WorldInspectPane_ExtraOnGUI
{
    public static void Prefix(out bool __state)
    {
        if (Current.ProgramState != ProgramState.Playing)
        {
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
        if (__state && Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }
    }
}

[HarmonyPatch(typeof(RimWorld.Planet.WorldGlobalControls), nameof(RimWorld.Planet.WorldGlobalControls.WorldGlobalControlsOnGUI))]
internal static class Patch_WorldGlobalControls_WorldGlobalControlsOnGUI
{
    public static void Prefix(out bool __state)
    {
        if (Current.ProgramState != ProgramState.Playing)
        {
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
        if (__state && Category1OptionsScope.GenericWindowDepth > 0)
        {
            Category1OptionsScope.GenericWindowDepth--;
        }
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawWindowBackground), new[] { typeof(Rect), typeof(Color) })]
internal static class Patch_Widgets_DrawWindowBackground_Color_Category1
{
    public static bool Prefix(Rect rect, Color colorFactor)
    {
        if (!Category1OptionsScope.IsInCategory1Dialog)
        {
            return true;
        }

        UiSkin.DrawFlatSurface(rect, UiSkin.OptionsPanelFill * colorFactor, UiSkin.OptionsPanelBorder, radius: 10);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawWindowBackgroundTutor), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawWindowBackgroundTutor_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        UiSkin.DrawFlatSurface(rect, UiSkin.OptionsPanelFill, UiSkin.TabActiveBorder, radius: 8);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawOptionSelected), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawOptionSelected_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        UiSkin.DrawFlatSurface(rect, UiSkin.TabActiveFill, UiSkin.TabActiveBorder, UiSkin.CornerRadius);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawOptionUnselected), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawOptionUnselected_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        var hover = Mouse.IsOver(rect);
        var fill = hover ? UiSkin.FlatFillHover : UiSkin.FlatFill;
        var border = hover ? UiSkin.FlatBorderHover : UiSkin.FlatBorder;
        UiSkin.DrawFlatSurface(rect, fill, border, UiSkin.CornerRadius);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawTitleBG), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawTitleBG_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        UiSkin.DrawTitleBanner(rect);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawAltRect), new[] { typeof(Rect) })]
internal static class Patch_Widgets_DrawAltRect_Category1
{
    public static bool Prefix(Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        UiSkin.DrawAltRowBackground(rect);
        return false;
    }
}
