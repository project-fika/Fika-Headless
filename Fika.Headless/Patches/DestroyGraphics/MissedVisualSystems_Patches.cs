using EFT.CameraControl;
using EFT.UI;
using JBooth.MicroSplat;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public sealed class MBOIT_Scattering_Init_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MBOIT_Scattering).GetMethod(nameof(MBOIT_Scattering.Init));
    }

    [PatchPrefix]
    public static bool Prefix(MBOIT_Scattering __instance)
    {
        if (__instance != null)
        {
            Object.Destroy(__instance);
        }

        return false;
    }
}

public sealed class MBOIT_Scattering_OnPreCull_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MBOIT_Scattering).GetMethod(nameof(MBOIT_Scattering.OnPreCull));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MBOIT_Scattering_InitRTSlices_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MBOIT_Scattering).GetMethod(nameof(MBOIT_Scattering.InitRTSlices));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MBOIT_Scattering_OnRenderImageMBOITMode_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MBOIT_Scattering).GetMethod(nameof(MBOIT_Scattering.OnRenderImageMBOITMode));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WetRenderer_Start_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WetRenderer).GetMethod(nameof(WetRenderer.Start));
    }

    [PatchPrefix]
    public static bool Prefix(WetRenderer __instance)
    {
        if (__instance != null)
        {
            Object.Destroy(__instance);
        }

        return false;
    }
}

public sealed class WetRenderer_Update_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WetRenderer).GetMethod(nameof(WetRenderer.Update));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WetRenderer_ManualOnRenderObject_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WetRenderer).GetMethod(nameof(WetRenderer.ManualOnRenderObject));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class SeasonsEnvironmentController_SetSeason_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(SeasonsEnvironmentController).GetMethod(nameof(SeasonsEnvironmentController.SetSeason));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class PrecipitationController_ApplySurfaceSnow_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PrecipitationController).GetMethod(nameof(PrecipitationController.ApplySurfaceSnow));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class PrecipitationController_ControlRain_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PrecipitationController).GetMethod(nameof(PrecipitationController.ControlRain));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class PrecipitationController_ControlSnow_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PrecipitationController).GetMethod(nameof(PrecipitationController.ControlSnow));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MicroSplatTerrain_Sync_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MicroSplatTerrain).GetMethod(nameof(MicroSplatTerrain.Sync));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class CameraImage_RecreateTexture_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CameraImage).GetMethod(nameof(CameraImage.RecreateTexture));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
