using EFT.Weather;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public class WeatherControllerRs_ControlComponents_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeatherControllerRs).GetMethod(nameof(WeatherControllerRs.ControlComponents));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
