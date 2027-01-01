using EFT.UI;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.LoadingPatches;

/// <summary>
/// Skips loading the 3D main menu background environment scene on headless clients.
/// </summary>
public sealed class EnvironmentUI_ScheduleEnvironmentLoading_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EnvironmentUI).GetMethod(nameof(EnvironmentUI.ScheduleEnvironmentLoading));
    }

    [PatchPrefix]
    public static bool Prefix(ref Il2CppSystem.Threading.Tasks.Task<bool> __result)
    {
        __result = Il2CppSystem.Threading.Tasks.Task.FromResult(true);
        return false;
    }
}

public sealed class EnvironmentUIRoot_WarmupAsync_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EnvironmentUIRoot).GetMethod(nameof(EnvironmentUIRoot.WarmupAsync));
    }

    [PatchPrefix]
    public static bool Prefix(ref Il2CppSystem.Threading.Tasks.Task __result)
    {
        __result = Il2CppSystem.Threading.Tasks.Task.CompletedTask;
        return false;
    }
}

public sealed class StreamingVideoPlayer_WarmupAsync_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(StreamingVideoPlayer).GetMethod(nameof(StreamingVideoPlayer.WarmupAsync));
    }

    [PatchPrefix]
    public static bool Prefix(ref Il2CppSystem.Threading.Tasks.Task<bool> __result)
    {
        __result = Il2CppSystem.Threading.Tasks.Task.FromResult(false);
        return false;
    }
}

public sealed class StreamingVideoPlayer_PrepareForPlaybackAsync_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(StreamingVideoPlayer).GetMethod(nameof(StreamingVideoPlayer.PrepareForPlaybackAsync));
    }

    [PatchPrefix]
    public static bool Prefix(ref Il2CppSystem.Threading.Tasks.Task<bool> __result)
    {
        __result = Il2CppSystem.Threading.Tasks.Task.FromResult(false);
        return false;
    }
}

public sealed class StreamingVideoPlayer_Play_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(StreamingVideoPlayer).GetMethod(nameof(StreamingVideoPlayer.Play));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return false;
    }
}
