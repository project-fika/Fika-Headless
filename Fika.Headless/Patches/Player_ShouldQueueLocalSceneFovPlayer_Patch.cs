using EFT;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches;

/// <summary>
/// This patch aims to decrease the amount of CPU cycles spent updating data the headless does not see. <br/>
/// Nothing is queued, so ExecuteLocalSceneFovBatch does not start any FOV coroutines
/// </summary>
public class Player_ShouldQueueLocalSceneFovPlayer_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Player).GetMethod(nameof(Player.ShouldQueueLocalSceneFovPlayer));
    }

    [PatchPrefix]
    public static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}
