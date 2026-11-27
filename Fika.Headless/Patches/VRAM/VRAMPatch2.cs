using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.VRAM;

public class VRAMPatch2 : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(VRamUsageWrapper).GetMethod(nameof(VRamUsageWrapper.Init));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
