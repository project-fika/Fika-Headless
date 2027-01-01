using EFT.Settings.Graphics;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches;

/// <summary>
/// Prevents <see cref="GraphicsSettingsController.ValidateWindowMaxSize"/> from failing
/// repeatedly when no active display is attached (e.g. disconnected RDP or scheduled task),
/// which otherwise spams <c>GetMonitorInfoW failed: Invalid monitor handle.</c> and
/// continuously rewrites <c>Graphics.ini</c>. Returning <c>false</c> also short-circuits
/// <c>ClientApplication.LateUpdate</c> before <c>CheckDisplayOff</c>.
/// </summary>
public sealed class GraphicsSettingsController_ValidateWindowMaxSize_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GraphicsSettingsController).GetMethod(
            nameof(GraphicsSettingsController.ValidateWindowMaxSize),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}

/// <summary>
/// Skips <see cref="GraphicsSettingsController.CheckDisplayOff"/> so headless never polls
/// <c>Screen.GetDisplayLayout</c> or triggers display-disconnect recovery in non-windowed modes.
/// </summary>
public sealed class GraphicsSettingsController_CheckDisplayOff_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GraphicsSettingsController).GetMethod(
            nameof(GraphicsSettingsController.CheckDisplayOff),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

/// <summary>
/// Prevents <see cref="GraphicsSettingsGroup.ApplyDisplaySettings"/> from touching the OS window
/// or monitor APIs on startup/apply in headless mode, while still storing the display settings
/// and returning a completed task.
/// </summary>
public sealed class GraphicsSettingsGroup_ApplyDisplaySettings_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GraphicsSettingsGroup).GetMethod(
            nameof(GraphicsSettingsGroup.ApplyDisplaySettings),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix(
        GraphicsSettingsGroup __instance,
        EftDisplaySettings displaySettings,
        ref Il2CppSystem.Threading.Tasks.Task<EftDisplaySettings> __result)
    {
        __instance.StoreDisplaySettings(displaySettings);
        __result = Il2CppSystem.Threading.Tasks.Task.FromResult(displaySettings);
        return false;
    }
}
