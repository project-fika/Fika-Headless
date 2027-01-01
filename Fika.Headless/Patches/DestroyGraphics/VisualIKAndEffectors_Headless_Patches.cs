using EFT.Animations;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Skips purely visual finger posing (<see cref="HandPoser"/>) and visual weapon sway/bob/alignment
/// effectors on headless clients while leaving <see cref="TurnAwayEffector"/> (front-collision hand
/// pullback / <c>AvoidObstacles</c>) and <see cref="ShotEffector"/> completely untouched.
/// </summary>
public sealed class HandPoser_SimpleGrip_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(HandPoser).GetMethod(
            nameof(HandPoser.SimpleGrip),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class BreathEffector_Process_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(BreathEffector).GetMethod(
            nameof(BreathEffector.Process),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WalkEffector_Process_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WalkEffector).GetMethod(
            nameof(WalkEffector.Process),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MotionEffector_Process_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MotionEffector).GetMethod(
            nameof(MotionEffector.Process),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class ForceEffector_Process_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ForceEffector).GetMethod(
            nameof(ForceEffector.Process),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class HandShakeEffector_Process_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(HandShakeEffector).GetMethod(
            nameof(HandShakeEffector.Process),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class ProceduralWeaponAnimation_ApplyTacticalReloadTransformations_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ProceduralWeaponAnimation).GetMethod(
            nameof(ProceduralWeaponAnimation.ApplyTacticalReloadTransformations),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class ProceduralWeaponAnimation_ApplyAimingAlignment_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ProceduralWeaponAnimation).GetMethod(
            nameof(ProceduralWeaponAnimation.ApplyAimingAlignment),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
