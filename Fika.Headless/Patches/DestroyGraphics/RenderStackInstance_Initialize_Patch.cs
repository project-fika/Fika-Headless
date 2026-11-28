using RenderStackStructure.Core;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public class RenderStackInstance_Initialize_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RenderStackInstance).GetMethod(nameof(RenderStackInstance.Initialize));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
