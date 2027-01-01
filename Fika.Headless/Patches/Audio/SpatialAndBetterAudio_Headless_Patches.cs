using Audio.SpatialSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.Audio;

/// <summary>
/// Disables per-frame <see cref="SpatialAudioSystem"/> occlusion/container ticks and
/// <see cref="BetterAudio.Update"/> on headless clients. Bot hearing uses
/// <c>BotEventHandler.PlaySound</c> and is completely unaffected.
/// </summary>
public sealed class SpatialAudioSystem_Update_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(SpatialAudioSystem).GetMethod(
            nameof(SpatialAudioSystem.Update),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class SpatialAudioSystem_LateUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(SpatialAudioSystem).GetMethod(
            nameof(SpatialAudioSystem.LateUpdate),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class SpatialAudioSystem_ProcessWeaponSourceOcclusion_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(SpatialAudioSystem).GetMethod(
            nameof(SpatialAudioSystem.ProcessWeaponSourceOcclusion),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class SpatialAudioSystem_ProcessSourceOcclusion_Player_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SpatialAudioSystem),
            nameof(SpatialAudioSystem.ProcessSourceOcclusion),
            [typeof(EFT.IPlayer), typeof(BetterSource), typeof(bool), typeof(EOcclusionTest)]);
    }

    [PatchPrefix]
    public static bool Prefix(ref int __result)
    {
        __result = -1;
        return false;
    }
}

public sealed class SpatialAudioSystem_ProcessSourceOcclusion_GameObject_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SpatialAudioSystem),
            nameof(SpatialAudioSystem.ProcessSourceOcclusion),
            [typeof(GameObject), typeof(BetterSource), typeof(EOcclusionTest), typeof(Vector3), typeof(bool)]);
    }

    [PatchPrefix]
    public static bool Prefix(ref int __result)
    {
        __result = -1;
        return false;
    }
}

public sealed class SpatialAudioSystem_ProcessSourceOcclusion_Simple_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SpatialAudioSystem),
            nameof(SpatialAudioSystem.ProcessSourceOcclusion),
            [typeof(BetterSource), typeof(EOcclusionTest), typeof(Vector3)]);
    }

    [PatchPrefix]
    public static bool Prefix(ref int __result)
    {
        __result = -1;
        return false;
    }
}

public sealed class BetterAudio_Update_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(BetterAudio).GetMethod(
            nameof(BetterAudio.Update),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
