using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Draws bullet tracers as a mesh. The bullets themselves live in the ballistics calculator, nothing reads this back
/// </summary>
public class Tracers_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Tracers).GetMethod(nameof(Tracers.Awake));
    }

    [PatchPrefix]
    public static bool Prefix(Tracers __instance)
    {
        // Destroy only happens at the end of the frame, Update would run on empty arrays until then
        __instance.enabled = false;
        Object.Destroy(__instance);
        return false;
    }
}
