using EFT.Ballistics;
using EFT.InventoryLogic;
using HarmonyLib;
using Il2CppSystems.Effects;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public sealed class Effects_Update_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Effects).GetMethod(nameof(Effects.Update));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class Effects_AddEffectEmit_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Effects).GetMethod(nameof(Effects.AddEffectEmit));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class Effects_EmitBleeding_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Effects).GetMethod(nameof(Effects.EmitBleeding));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsPrewarm_EmitAllParticleSystemsOnce_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EffectsPrewarm).GetMethod(nameof(EffectsPrewarm.EmitAllParticleSystemsOnce));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsCommutator_PlayHitEffect_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EffectsCommutator).GetMethod(nameof(EffectsCommutator.PlayHitEffect));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsCommutator_PlayKnifeHitEffect1_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayKnifeHitEffect), [typeof(DamageInfo)]);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsCommutator_PlayKnifeHitEffect2_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayKnifeHitEffect),
            [typeof(BallisticCollider), typeof(Vector3), typeof(Vector3), typeof(Knife)]);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsCommutator_CheckEnvironmentHitAfterBodyHit_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EffectsCommutator).GetMethod(nameof(EffectsCommutator.CheckEnvironmentHitAfterBodyHit));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsCommutator_PlayerMeshesHit_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EffectsCommutator).GetMethod(nameof(EffectsCommutator.PlayerMeshesHit));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EffectsCommutator_UpdatePlayersBleedings_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EffectsCommutator).GetMethod(nameof(EffectsCommutator.UpdatePlayersBleedings));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
