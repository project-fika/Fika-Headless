using System.Reflection;
using EFT.Visual;
using SPTushonka.Reflection.Patching;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Skips <see cref="ArmBandView.SetBodyHandler"/> on headless clients to avoid
/// cosmetic armband mesh lookups, skinning work, and missing customization ID error logs.
/// </summary>
public sealed class ArmBandView_SetBodyHandler_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ArmBandView).GetMethod(
            nameof(ArmBandView.SetBodyHandler),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
