using Audio.SpatialSystem;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.Audio;

/// <summary>
/// Disables Meta XR acoustic geometry (.xrageo), acoustic map (.xramap) loading,
/// and per-frame spatial audio updates on headless clients.
/// </summary>
public sealed class MetaXRAcousticGeometry_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAcousticGeometry).GetMethod(nameof(MetaXRAcousticGeometry.Awake));
    }

    [PatchPrefix]
    public static bool Prefix(MetaXRAcousticGeometry __instance)
    {
        if (__instance != null)
        {
            Object.Destroy(__instance);
        }

        return false;
    }
}

public sealed class MetaXRAcousticGeometry_StartInternal_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAcousticGeometry).GetMethod(nameof(MetaXRAcousticGeometry.StartInternal));
    }

    [PatchPrefix]
    public static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}

public sealed class MetaXRAcousticMap_Start_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAcousticMap).GetMethod(nameof(MetaXRAcousticMap.Start));
    }

    [PatchPrefix]
    public static bool Prefix(MetaXRAcousticMap __instance)
    {
        if (__instance != null)
        {
            Object.Destroy(__instance);
        }

        return false;
    }
}

public sealed class MetaXRAcousticMap_StartInternal_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAcousticMap).GetMethod(nameof(MetaXRAcousticMap.StartInternal));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaXRAudioSource_ManualUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAudioSource).GetMethod(nameof(MetaXRAudioSource.ManualUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaXRAudioSource_UpdateParameters_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAudioSource).GetMethod(nameof(MetaXRAudioSource.UpdateParameters));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaXRAudioSourceExperimentalFeatures_ManualUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAudioSourceExperimentalFeatures).GetMethod(nameof(MetaXRAudioSourceExperimentalFeatures.ManualUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaXRAudioSourceExperimentalFeatures_UpdateParameters_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaXRAudioSourceExperimentalFeatures).GetMethod(nameof(MetaXRAudioSourceExperimentalFeatures.UpdateParameters));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaSpatialAudioSource_ManualUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaSpatialAudioSource).GetMethod(nameof(MetaSpatialAudioSource.ManualUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaSpatialAudioSource_UpdateParameters_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaSpatialAudioSource).GetMethod(nameof(MetaSpatialAudioSource.UpdateParameters));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaSpatialAudioSource_SetParameters_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaSpatialAudioSource).GetMethod(nameof(MetaSpatialAudioSource.SetParameters));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaSpatialAudioSource_ApplyAcousticSettings_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaSpatialAudioSource).GetMethod(nameof(MetaSpatialAudioSource.ApplyAcousticSettings));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MetaSpatialAudioSource_ApplySpatializerSettings_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MetaSpatialAudioSource).GetMethod(nameof(MetaSpatialAudioSource.ApplySpatializerSettings));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
