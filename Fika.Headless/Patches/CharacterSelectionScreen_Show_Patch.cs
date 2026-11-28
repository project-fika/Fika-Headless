using EFT;
using EFT.UI;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches;

public class CharacterSelectionScreen_Show_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CharacterSelectionScreen).GetMethod(nameof(CharacterSelectionScreen.Show),
            [typeof(CharacterSelectionScreen.CharacterSelectionScreenController)]);
    }

    [PatchPostfix]
    public static void Postfix(CharacterSelectionScreen.CharacterSelectionScreenController controller)
    {
        if (!controller.Data.TryGetValue(EGameMode.Pve, out var profileData))
        {
            Logger.LogError("No PVE profile to select");
            return;
        }

        var selected = controller._completion.TrySetResult(
            new CharacterSelectionScreen.CharacterSelectionResult(EGameMode.Pve, profileData, false));
        Logger.LogInfo(selected ? "Selected the PVE profile" : "The PVE profile was not accepted, the selection already ended");
    }
}
