using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public class LaserBeam_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(LaserBeam)
            .GetMethod(nameof(LaserBeam.Awake));
    }

    [PatchPrefix]
    public static bool Prefix(LaserBeam __instance)
    {
        __instance.enabled = false;
        Object.Destroy(__instance);
        return false;
    }
}
