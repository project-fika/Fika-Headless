using EFT.UI;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// The camera picture behind the menu screens. Without a texture the component acts the same as without a target camera
/// </summary>
public class CameraImage_RecreateTexture_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CameraImage).GetMethod(nameof(CameraImage.RecreateTexture));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
