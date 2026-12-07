using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace UiAndUiui;

internal static class Category1SliderDrawer
{
    private static readonly FieldInfo? SliderDraggingIdField = AccessTools.Field(typeof(Widgets), "sliderDraggingID");
    private static readonly FieldInfo? RailAtlasField = AccessTools.Field(typeof(Widgets), "SliderRailAtlas");
    private static readonly FieldInfo? SliderHandleField = AccessTools.Field(typeof(Widgets), "SliderHandle");

    private static Rect _lastRailRect;
    private static bool _hasPendingRailRect;
    private static int _activeDragId;
    private static float? _activeDragScreenY;

    public static void DrawRail(Rect railRect, Texture2D atlas)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow || !ReferenceEquals(atlas, RailAtlasField?.GetValue(null)))
        {
            _hasPendingRailRect = false;
            Widgets.DrawAtlas(railRect, atlas);
            return;
        }

        _lastRailRect = railRect;
        _hasPendingRailRect = true;
    }

    public static void DrawHandle(Rect handleRect, Texture image)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow || !ReferenceEquals(image, SliderHandleField?.GetValue(null)))
        {
            _hasPendingRailRect = false;
            GUI.DrawTexture(handleRect, image);
            return;
        }

        if (_hasPendingRailRect)
        {
            _hasPendingRailRect = false;
            UiSkin.DrawSliderTrack(_lastRailRect, handleRect.center.x);
        }

        var dragId = SliderDraggingIdField != null ? (int)SliderDraggingIdField.GetValue(null)! : 0;
        var screenCenterY = Verse.UI.GUIToScreenPoint(handleRect.center).y;

        if (dragId == 0)
        {
            _activeDragId = 0;
            _activeDragScreenY = null;
        }
        else if (!_activeDragScreenY.HasValue &&
                 Input.GetMouseButton(0) &&
                 (Mouse.IsOver(GenUI.ExpandedBy(_lastRailRect, 6f)) || Mouse.IsOver(GenUI.ExpandedBy(handleRect, 4f))))
        {
            _activeDragId = dragId;
            _activeDragScreenY = screenCenterY;
        }

        var isDraggingThis = dragId != 0 &&
                             dragId == _activeDragId &&
                             _activeDragScreenY.HasValue &&
                             Mathf.Abs(_activeDragScreenY.Value - screenCenterY) < 2f;

        var isHoverOrActive = isDraggingThis ||
                              Mouse.IsOver(GenUI.ExpandedBy(handleRect, 2f)) ||
                              (Input.GetMouseButton(0) && Mouse.IsOver(GenUI.ExpandedBy(_lastRailRect, 4f)));

        UiSkin.DrawSliderHandle(handleRect, image, isHoverOrActive);
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.TextField), new[] { typeof(Rect), typeof(string) })]
internal static class Patch_Widgets_TextField_Category1
{
    public static bool Prefix(Rect rect, string? text, ref string __result)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow || Category1OptionsScope.CustomSearchWidgetDepth > 0)
        {
            return true;
        }

        var style = UiSkin.GetCategory1InputStyle(Text.Font, multiline: false, readOnly: false);
        __result = GUI.TextField(rect, text ?? string.Empty, style);
        return false;
    }
}

[HarmonyPatch(typeof(Widgets), nameof(Widgets.TextArea), new[] { typeof(Rect), typeof(string), typeof(bool) })]
internal static class Patch_Widgets_TextArea_Category1
{
    public static bool Prefix(Rect rect, string? text, bool readOnly, ref string __result)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        var style = UiSkin.GetCategory1InputStyle(Text.Font, multiline: true, readOnly);
        __result = GUI.TextArea(rect, text ?? string.Empty, style);
        return false;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    nameof(Widgets.HorizontalSlider),
    new[]
    {
        typeof(Rect), typeof(float), typeof(float), typeof(float), typeof(bool),
        typeof(string), typeof(string), typeof(string), typeof(float)
    })]
internal static class Patch_Widgets_HorizontalSlider_Category1
{
    private static readonly FieldInfo? RailAtlasField = AccessTools.Field(typeof(Widgets), "SliderRailAtlas");
    private static readonly FieldInfo? SliderHandleField = AccessTools.Field(typeof(Widgets), "SliderHandle");
    private static readonly MethodInfo? DrawAtlasMethod =
        AccessTools.Method(typeof(Widgets), nameof(Widgets.DrawAtlas), new[] { typeof(Rect), typeof(Texture2D) });
    private static readonly MethodInfo? DrawTextureMethod =
        AccessTools.Method(typeof(GUI), nameof(GUI.DrawTexture), new[] { typeof(Rect), typeof(Texture) });
    private static readonly MethodInfo DrawRailReplacement =
        AccessTools.Method(typeof(Category1SliderDrawer), nameof(Category1SliderDrawer.DrawRail))!;
    private static readonly MethodInfo DrawHandleReplacement =
        AccessTools.Method(typeof(Category1SliderDrawer), nameof(Category1SliderDrawer.DrawHandle))!;

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var list = instructions.ToList();
        var railReplaced = 0;
        var handleReplaced = 0;

        for (var i = 0; i < list.Count; i++)
        {
            var ci = list[i];
            if (i > 0 &&
                ci.opcode == OpCodes.Call &&
                DrawAtlasMethod != null &&
                Equals(ci.operand, DrawAtlasMethod) &&
                list[i - 1].opcode == OpCodes.Ldsfld &&
                RailAtlasField != null &&
                Equals(list[i - 1].operand, RailAtlasField))
            {
                ci.operand = DrawRailReplacement;
                railReplaced++;
            }
            else if (i > 0 &&
                     ci.opcode == OpCodes.Call &&
                     DrawTextureMethod != null &&
                     Equals(ci.operand, DrawTextureMethod) &&
                     list[i - 1].opcode == OpCodes.Ldsfld &&
                     SliderHandleField != null &&
                     Equals(list[i - 1].operand, SliderHandleField))
            {
                ci.operand = DrawHandleReplacement;
                handleReplaced++;
            }
        }

        if (railReplaced != 1 || handleReplaced != 1)
        {
            Log.Warning($"[UiAndUiui] HorizontalSlider transpiler expected 1 rail and 1 handle call, replaced rail={railReplaced}, handle={handleReplaced}.");
        }

        return list;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    nameof(Widgets.TextField),
    new[] { typeof(Rect), typeof(string), typeof(int), typeof(Regex) })]
internal static class Patch_Widgets_TextField_MaxLength_Category1
{
    public static bool Prefix(Rect rect, string? text, int maxLength, Regex? inputValidator, ref string __result)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow || Category1OptionsScope.CustomSearchWidgetDepth > 0)
        {
            return true;
        }

        var style = UiSkin.GetCategory1InputStyle(Text.Font, multiline: false, readOnly: false);
        var current = text ?? string.Empty;
        var next = GUI.TextField(rect, current, style) ?? string.Empty;
        __result = next.Length <= maxLength && (inputValidator == null || inputValidator.IsMatch(next))
            ? next
            : current;
        return false;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    nameof(Widgets.RadioButtonLabeled),
    new[] { typeof(Rect), typeof(string), typeof(bool), typeof(bool) })]
internal static class Patch_Widgets_RadioButtonLabeled_Category1
{
    public static void Prefix(Rect rect, out Rect? __state)
    {
        __state = Category1OptionsScope.CurrentRadioRowRect;
        if (Category1OptionsScope.IsInCategory1GenericWindow)
        {
            Category1OptionsScope.CurrentRadioRowRect = rect;
        }
    }

    public static void Finalizer(Rect? __state)
    {
        Category1OptionsScope.CurrentRadioRowRect = __state;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    "RadioButtonDraw",
    new[] { typeof(float), typeof(float), typeof(bool), typeof(bool) })]
internal static class Patch_Widgets_RadioButtonDraw_Category1
{
    public static bool Prefix(float x, float y, bool chosen, bool disabled)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        var rowHover = Category1OptionsScope.CurrentRadioRowRect.HasValue &&
                       Mouse.IsOver(Category1OptionsScope.CurrentRadioRowRect.Value);
        UiSkin.RadioButtonVariant1(x, y, chosen, disabled, rowHover);
        return false;
    }
}

[HarmonyPatch(typeof(TabRecord), nameof(TabRecord.Draw), new[] { typeof(Rect) })]
internal static class Patch_TabRecord_Draw_Category1
{
    public static bool Prefix(TabRecord __instance, Rect rect)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        if (!GenText.NullOrEmpty(__instance.TutorTag))
        {
            UIHighlighter.HighlightOpportunity(rect, __instance.TutorTag);
        }

        UiSkin.DrawCategory1Tab(
            rect,
            __instance.label ?? string.Empty,
            __instance.Selected,
            Mouse.IsOver(rect),
            __instance.labelColor);
        return false;
    }
}

[HarmonyPatch(
    typeof(Widgets),
    nameof(Widgets.ButtonTextSubtle),
    new[]
    {
        typeof(Rect),
        typeof(string),
        typeof(float),
        typeof(float),
        typeof(SoundDef),
        typeof(Vector2),
        typeof(Color?),
        typeof(bool)
    })]
internal static class Patch_Widgets_ButtonTextSubtle_Category1
{
    public static bool Prefix(
        Rect rect,
        string label,
        float barPercent,
        float textLeftMargin,
        SoundDef? mouseoverSound,
        Color? labelColor,
        bool highlight,
        ref bool __result)
    {
        if (!Category1OptionsScope.IsInCategory1GenericWindow)
        {
            return true;
        }

        var hover = Mouse.IsOver(rect);
        var fill = highlight
            ? UiSkin.TabActiveFill
            : (hover ? UiSkin.FlatFillHover : UiSkin.FlatFill);
        var border = highlight
            ? UiSkin.TabActiveBorder
            : (hover ? UiSkin.FlatBorderHover : UiSkin.FlatBorder);

        UiSkin.DrawFlatSurface(rect, fill, border, radius: 6);

        if (barPercent > 0.001f)
        {
            var barW = Mathf.Max(0f, (rect.width - 4f) * Mathf.Clamp01(barPercent));
            if (barW > 0.5f)
            {
                Widgets.DrawBoxSolid(
                    new Rect(rect.x + 2f, rect.yMax - 3f, barW, 2f),
                    UiSkin.SliderRailFillActive);
            }
        }

        var leftPad = Mathf.Max(6f, textLeftMargin);
        var textRect = new Rect(
            rect.x + leftPad,
            rect.y,
            Mathf.Max(0f, rect.width - leftPad - 6f),
            rect.height);
        UiSkin.DrawLabelVariant5Fit(
            textRect,
            label ?? string.Empty,
            TextAnchor.MiddleLeft,
            labelColor ?? (highlight || hover ? Color.white : UiSkin.Variant5Text));

        if (mouseoverSound != null)
        {
            MouseoverSounds.DoRegion(rect, mouseoverSound);
        }

        __result = Widgets.ButtonInvisible(rect, doMouseoverSound: mouseoverSound == null);
        return false;
    }
}
