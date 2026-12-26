using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Starts the coroutine that turns the eyes to a player, it sets blend shapes on the same destroyed renderer as <see cref="LightKeeperEyesBlinking_Awake_Patch"/>
/// </summary>
public class LightKeeperEyeTargetFollower_ToggleWorking_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(LightKeeperEyeTargetFollower).GetMethod(nameof(LightKeeperEyeTargetFollower.ToggleWorking));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
