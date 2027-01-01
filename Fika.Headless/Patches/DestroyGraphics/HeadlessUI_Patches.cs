using EFT;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine.UI;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Prevents in-raid HUD initialization and skips uGUI <see cref="CanvasUpdateRegistry.PerformUpdate"/>
/// layout/graphic rebuilds (including SoftMask) on headless clients.
/// </summary>
public sealed class EftGamePlayerOwner_InitBattleUIScreen_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EftGamePlayerOwner).GetMethod(
            nameof(EftGamePlayerOwner.InitBattleUIScreen),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class EftGamePlayerOwner_ShowBattleUIScreen_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EftGamePlayerOwner).GetMethod(
            nameof(EftGamePlayerOwner.ShowBattleUIScreen),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class CanvasUpdateRegistry_PerformUpdate_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CanvasUpdateRegistry).GetMethod(
            nameof(CanvasUpdateRegistry.PerformUpdate),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
