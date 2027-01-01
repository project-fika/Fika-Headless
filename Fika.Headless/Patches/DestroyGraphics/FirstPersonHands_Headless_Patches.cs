using EFT;
using EFT.Customization;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Prevents first-person hand skins (<c>assets/content/hands/*</c>) and wristwatches from being
/// preloaded or instantiated on headless clients, where no first-person viewmodel is ever rendered.
/// </summary>
public sealed class Profile_GetAllPrefabPaths_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Profile).GetMethod(
            nameof(Profile.GetAllPrefabPaths),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static void Prefix(ref bool allCustomization)
    {
        allCustomization = false;
    }
}

public sealed class CustomizationSolver_GetWatchBundle_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CustomizationSolver).GetMethod(
            nameof(CustomizationSolver.GetWatchBundle),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    private static WatchBundleInfo _emptyWatch;

    [PatchPrefix]
    public static bool Prefix(ref WatchBundleInfo __result)
    {
        __result = _emptyWatch ??= new WatchBundleInfo();
        return false;
    }
}

public sealed class PlayerBody_SetSkin_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PlayerBody).GetMethod(
            nameof(PlayerBody.SetSkin),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix(Il2CppSystem.Collections.Generic.KeyValuePair<EBodyModelPart, ResourceKey> part)
    {
        return part.Key != EBodyModelPart.Hands;
    }
}
