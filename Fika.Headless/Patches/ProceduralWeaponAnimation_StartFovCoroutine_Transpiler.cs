using EFT;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches;

/// <summary>
/// Prevents players from being queued into the local scene FOV batch on headless clients.
/// </summary>
public sealed class Player_ShouldQueueLocalSceneFovPlayer_Patch : ModulePatch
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
