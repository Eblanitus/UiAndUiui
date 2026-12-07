using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace UiAndUiui;

public sealed class UiAndUiuiMod : Mod
{
    public const string HarmonyId = "krote.uianduiui";

    public static UiAndUiuiSettings Settings { get; private set; } = null!;

    public UiAndUiuiMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<UiAndUiuiSettings>();
        Settings.ApplySavedAccent();
        ApplyPatches();
    }

    public override string SettingsCategory() => "UI and UIUI";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        Settings.DoWindowContents(inRect);
    }

    private static void ApplyPatches()
    {
        var harmony = new Harmony(HarmonyId);
        var patched = 0;
        var failed = 0;

        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.GetCustomAttribute<HarmonyPatch>() == null)
            {
                continue;
            }

            try
            {
                harmony.CreateClassProcessor(type).Patch();
                patched++;
            }
            catch (Exception ex)
            {
                failed++;
                Log.Warning($"[UiAndUiui] Failed to patch {type.Name}: {ex.Message}");
            }
        }

        Log.Message($"[UiAndUiui] Initialized ({patched} patches applied, {failed} skipped).");
    }
}
