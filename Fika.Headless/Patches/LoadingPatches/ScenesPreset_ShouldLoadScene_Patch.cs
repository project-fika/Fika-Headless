using System;
using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace Fika.Headless.Patches.LoadingPatches;

/// <summary>
/// Skips purely visual/audio additive sub-scenes (<c>_Light</c>/<c>_Lights</c>, <c>_Culling</c>,
/// <c>_Grass</c>, <c>_Portals</c>, <c>_Stencil</c>, <c>_Background</c>, <c>_Sound</c>) before
/// <c>SceneManager.LoadSceneAsync</c> is ever invoked, avoiding disk I/O, deserialization,
/// and post-load stripping overhead while preserving all gameplay, collider, AI, quest, and
/// script sub-scenes.
/// </summary>
public sealed class ScenesPreset_ShouldLoadScene_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ScenesPreset).GetMethod(
            nameof(ScenesPreset.ShouldLoadScene),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix(ScenesPreset __instance, ISceneResource scene, ref bool __result)
    {
        if (scene == null)
        {
            return true;
        }

        var key = scene.TryCast<SceneResourceKey>();
        if (key == null)
        {
            return true;
        }

        var rawName = key.ToAssetName();
        if (string.IsNullOrEmpty(rawName))
        {
            rawName = key.rcid;
        }
        if (string.IsNullOrEmpty(rawName))
        {
            rawName = key.path;
        }
        if (string.IsNullOrEmpty(rawName))
        {
            return true;
        }

        // Never skip the preset's active/root scene
        if (__instance != null
            && !string.IsNullOrEmpty(__instance._activeSceneName)
            && string.Equals(rawName, __instance._activeSceneName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (!IsVisualOnlySubScene(rawName))
        {
            return true;
        }

#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo($"[SceneSkip] Skipping visual sub-scene '{rawName}'");
#endif
        __result = false;
        return false;
    }

    private static bool IsVisualOnlySubScene(string rawName)
    {
        var span = rawName.AsSpan();

        var lastSlash = span.LastIndexOf('/');
        if (lastSlash >= 0)
        {
            span = span.Slice(lastSlash + 1);
        }

        const string unityExt = ".unity";
        if (span.EndsWith(unityExt, StringComparison.OrdinalIgnoreCase))
        {
            span = span.Slice(0, span.Length - unityExt.Length);
        }

        return span.EndsWith("_light", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_lights", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_culling", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_grass", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_portals", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_stencil", StringComparison.OrdinalIgnoreCase)
            || span.Contains("_stencil_", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_background", StringComparison.OrdinalIgnoreCase)
            || span.Contains("_background_", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_sound", StringComparison.OrdinalIgnoreCase)
            || span.EndsWith("_sound_rework", StringComparison.OrdinalIgnoreCase);
    }
}
