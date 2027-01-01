using EFT;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.PlayerPatches;

/// <summary>
/// Skips movement surface audio raycasts on headless clients.
/// Targets <see cref="Player.CheckSurface"/> because <see cref="Player.UpdateSurfaceData"/> is inlined into it.
/// </summary>
internal sealed class Player_UpdateSurfaceData_Transpiler : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Player).GetMethod(nameof(Player.CheckSurface));
    }

    [PatchPrefix]
    public static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}
