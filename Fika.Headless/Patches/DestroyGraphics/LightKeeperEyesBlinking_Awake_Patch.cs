using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Sets blend shapes on a renderer that <see cref="LoadScenePatch"/> has destroyed
/// </summary>
public class LightKeeperEyesBlinking_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(LightKeeperEyesBlinking).GetMethod(nameof(LightKeeperEyesBlinking.Awake));
    }

    [PatchPrefix]
    public static bool Prefix(LightKeeperEyesBlinking __instance)
    {
        Object.Destroy(__instance);
        return false;
    }
}
