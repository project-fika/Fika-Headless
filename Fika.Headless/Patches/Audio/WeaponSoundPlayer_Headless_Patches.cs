using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.Audio;

/// <summary>
/// Skips <see cref="WeaponSoundPlayer"/> audio initialization and playback on headless clients.
/// Fixes <c>NullReferenceException</c> in <see cref="WeaponSoundPlayer.InitInternal"/> when audio
/// bank bundles are excluded, and eliminates per-shot gunshot/sonic/aiming/mount audio overhead.
/// </summary>
public sealed class WeaponSoundPlayer_InitInternal_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponSoundPlayer).GetMethod(
            nameof(WeaponSoundPlayer.InitInternal),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WeaponSoundPlayer_FireSonicSound_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponSoundPlayer).GetMethod(
            nameof(WeaponSoundPlayer.FireSonicSound),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WeaponSoundPlayer_PlayAimingSound_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponSoundPlayer).GetMethod(
            nameof(WeaponSoundPlayer.PlayAimingSound),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WeaponSoundPlayer_PlayMountSound_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponSoundPlayer).GetMethod(
            nameof(WeaponSoundPlayer.PlayMountSound),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
