using GPUInstancer;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

public sealed class GPUInstancerTreeManager_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GPUInstancerTreeManager).GetMethod(nameof(GPUInstancerTreeManager.Awake));
    }

    [PatchPrefix]
    public static bool Prefix(GPUInstancerTreeManager __instance)
    {
        Object.Destroy(__instance);
        return false;
    }
}

public sealed class GPUInstancerTreeManager_InitializeRuntimeDataAndBuffers_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GPUInstancerTreeManager).GetMethod(nameof(GPUInstancerTreeManager.InitializeRuntimeDataAndBuffers));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class GPUInstancerPrefabManager_Awake_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GPUInstancerPrefabManager).GetMethod(nameof(GPUInstancerPrefabManager.Awake));
    }

    [PatchPrefix]
    public static bool Prefix(GPUInstancerPrefabManager __instance)
    {
        Object.Destroy(__instance);
        return false;
    }
}

public sealed class GPUInstancerPrefabManager_Update_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GPUInstancerPrefabManager).GetMethod(nameof(GPUInstancerPrefabManager.Update));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}

public sealed class GPUInstancerPrefabManager_InitializeRuntimeDataAndBuffers_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GPUInstancerPrefabManager).GetMethod(nameof(GPUInstancerPrefabManager.InitializeRuntimeDataAndBuffers));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
