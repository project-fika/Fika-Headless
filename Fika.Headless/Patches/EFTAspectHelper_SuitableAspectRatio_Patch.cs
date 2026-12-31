using EFT.Settings.Graphics;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches;

/// <summary>
/// Prevents divide-by-zero crashes in <see cref="EFTAspectHelper.SuitableAspectRatio"/>
/// when running without an active display session (e.g. disconnected RDP), where the
/// reported resolution can be 0x0.
/// </summary>
public sealed class EFTAspectHelper_SuitableAspectRatio_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EFTAspectHelper).GetMethod(nameof(EFTAspectHelper.SuitableAspectRatio));
    }

    [PatchPrefix]
    public static void Prefix(ref EftResolution resolution)
    {
        if (resolution.Width <= 0 || resolution.Height <= 0)
        {
            resolution = new EftResolution(1024, 768);
        }
    }
}
