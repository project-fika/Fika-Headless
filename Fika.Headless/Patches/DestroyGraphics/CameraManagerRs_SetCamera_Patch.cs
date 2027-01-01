using EFT.CameraControl;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace Fika.Headless.Patches.DestroyGraphics;

public class CameraManagerRs_SetCamera_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CameraManagerRs).GetMethod(nameof(CameraManagerRs.SetCamera));
    }

    [PatchPrefix]
    public static bool Prefix(CameraManagerRs __instance, Camera camera)
    {
        __instance.Camera = camera;
        if (camera != null)
        {
            camera.cullingMask = 0;
            camera.useOcclusionCulling = false;
        }
        return false;
    }
}
