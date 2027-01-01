using EFT;
using HarmonyLib;
using RootMotion.FinalIK;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public sealed class TracerSystem_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TracerSystem).GetMethod(nameof(TracerSystem.Awake));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class TracerSystem_LateUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TracerSystem).GetMethod(nameof(TracerSystem.LateUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class TracerSystem_Add_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TracerSystem), nameof(TracerSystem.Add),
            [typeof(Vector3), typeof(Vector3), typeof(Color32)]);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class TracerController_DrawTracers_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TracerController).GetMethod(nameof(TracerController.DrawTracers));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MuzzleManager_ManualUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MuzzleManager).GetMethod(nameof(MuzzleManager.ManualUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MuzzleManager_Shot_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MuzzleManager).GetMethod(nameof(MuzzleManager.Shot));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MuzzleSystem_LateUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MuzzleSystem).GetMethod(nameof(MuzzleSystem.LateUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class MuzzleSystem_LateUpdateComponent_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MuzzleSystem).GetMethod(nameof(MuzzleSystem.LateUpdateComponent));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class HitReaction_OnModifyOffset_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(HitReaction).GetMethod(nameof(HitReaction.OnModifyOffset));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class HitReaction_Hit_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(HitReaction).GetMethod(nameof(HitReaction.Hit));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class HitReactionCharacter_Update_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(HitReactionCharacter).GetMethod(nameof(HitReactionCharacter.Update));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class GrounderFBBIK_OnSolverUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GrounderFBBIK).GetMethod(nameof(GrounderFBBIK.OnSolverUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class GrounderFBBIK_SetLegIK_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GrounderFBBIK).GetMethod(nameof(GrounderFBBIK.SetLegIK));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class TwistRelax_StoreValues_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TwistRelax).GetMethod(nameof(TwistRelax.StoreValues));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class TwistRelax_Relax_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TwistRelax).GetMethod(nameof(TwistRelax.Relax));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class BreathController_Start_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(BreathController).GetMethod(nameof(BreathController.Start));
    }

    [PatchPrefix]
    public static bool Prefix(BreathController __instance)
    {
        if (__instance != null)
        {
            Object.Destroy(__instance);
        }

        return false;
    }
}

public sealed class WeaponWetDropsController_Init_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponWetDropsController).GetMethod(nameof(WeaponWetDropsController.Init));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WeaponOverHeatSystem_LateUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponOverHeatSystem).GetMethod(nameof(WeaponOverHeatSystem.LateUpdate));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WeaponPrefab_ManualUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponPrefab).GetMethod(
            nameof(WeaponPrefab.ManualUpdate),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class WeaponPrefab_InitHotObjects_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponPrefab).GetMethod(
            nameof(WeaponPrefab.InitHotObjects),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
