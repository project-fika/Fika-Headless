using EFT.Settings.Graphics;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Forces Unity to drop textures to their smallest mipmap level on headless clients,
/// keeping texture RAM usage minimal across maps, items, and characters.
/// </summary>
public sealed class GraphicsSettingsGroup_TextureQualityToMipBias_Patch : ModulePatch
{
    public const int HeadlessMipmapLimit = 10;

    protected override MethodBase GetTargetMethod()
    {
        return typeof(GraphicsSettingsGroup).GetMethod(nameof(GraphicsSettingsGroup.TextureQualityToMipBias));
    }

    [PatchPrefix]
    public static bool Prefix(ref int __result)
    {
        __result = HeadlessMipmapLimit;
        return false;
    }
}

/// <summary>
/// Prevents graphics settings updates from resetting mipmap streaming or texture mipmap limits.
/// </summary>
public sealed class GraphicsSettingsController_SetMipStreaming_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GraphicsSettingsController).GetMethod(nameof(GraphicsSettingsController.SetMipStreaming));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        ApplyHeadlessTextureLimits();
        return false;
    }

    public static void ApplyHeadlessTextureLimits()
    {
        QualitySettings.globalTextureMipmapLimit = GraphicsSettingsGroup_TextureQualityToMipBias_Patch.HeadlessMipmapLimit;
        QualitySettings.streamingMipmapsActive = true;
        QualitySettings.streamingMipmapsMemoryBudget = 1f;
        QualitySettings.streamingMipmapsMaxLevelReduction = GraphicsSettingsGroup_TextureQualityToMipBias_Patch.HeadlessMipmapLimit;
        QualitySettings.streamingMipmapsAddAllCameras = false;
    }
}
