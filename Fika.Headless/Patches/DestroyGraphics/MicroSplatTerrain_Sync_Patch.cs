using JBooth.MicroSplat;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Copies splat maps and the heightmap texture into the terrain material, the collider does not use any of it
/// </summary>
public class MicroSplatTerrain_Sync_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MicroSplatTerrain).GetMethod(nameof(MicroSplatTerrain.Sync));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
