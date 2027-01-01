using EFT.AssetsManager;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Disables visual-only components and unloads material textures / audio clip buffers on pooled
/// item, weapon, gear, and character role models before they are cloned into raid pools.
/// Preserves Renderer components (disabled) and bone transforms so hitboxes and cached references stay valid.
/// </summary>
public sealed class AssetPoolObject_OnCreatePoolRoleModel_Patch : ModulePatch
{
    private static readonly Il2CppSystem.Collections.Generic.List<ParticleSystem> _particlesBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<Light> _lightsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<LODGroup> _lodGroupsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<AudioSource> _audioSourcesBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<Renderer> _renderersBuffer = new();

    protected override MethodBase GetTargetMethod()
    {
        return typeof(AssetPoolObject).GetMethod(nameof(AssetPoolObject.OnCreatePoolRoleModel));
    }

    [PatchPostfix]
    public static void Postfix(AssetPoolObject __instance)
    {
        if (__instance == null || !FikaHeadlessPlugin.ShouldDestroyGraphics.Value)
        {
            return;
        }

        var go = __instance.gameObject;
        if (go == null)
        {
            return;
        }

        _particlesBuffer.Clear();
        go.GetComponentsInChildren(true, _particlesBuffer);
        for (var i = 0; i < _particlesBuffer.Count; i++)
        {
            var particle = _particlesBuffer[i];
            if (particle != null)
            {
                particle.Stop();
                Object.Destroy(particle);
            }
        }
        _particlesBuffer.Clear();

        _lightsBuffer.Clear();
        go.GetComponentsInChildren(true, _lightsBuffer);
        for (var i = 0; i < _lightsBuffer.Count; i++)
        {
            var light = _lightsBuffer[i];
            if (light != null)
            {
                light.enabled = false;
                light.shadows = LightShadows.None;
            }
        }
        _lightsBuffer.Clear();

        _lodGroupsBuffer.Clear();
        go.GetComponentsInChildren(true, _lodGroupsBuffer);
        for (var i = 0; i < _lodGroupsBuffer.Count; i++)
        {
            if (_lodGroupsBuffer[i] != null)
            {
                _lodGroupsBuffer[i].enabled = false;
            }
        }
        _lodGroupsBuffer.Clear();

        _audioSourcesBuffer.Clear();
        go.GetComponentsInChildren(true, _audioSourcesBuffer);
        for (var i = 0; i < _audioSourcesBuffer.Count; i++)
        {
            var source = _audioSourcesBuffer[i];
            if (source == null)
            {
                continue;
            }

            if (source.clip != null)
            {
                source.clip.UnloadAudioData();
                source.clip = null;
            }

            source.enabled = false;
        }
        _audioSourcesBuffer.Clear();

        _renderersBuffer.Clear();
        go.GetComponentsInChildren(true, _renderersBuffer);
        for (var i = 0; i < _renderersBuffer.Count; i++)
        {
            var renderer = _renderersBuffer[i];
            if (renderer == null)
            {
                continue;
            }

            renderer.enabled = false;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            if (renderer.TryCast<SkinnedMeshRenderer>() is { } smr)
            {
                smr.updateWhenOffscreen = false;
            }

            var materials = renderer.sharedMaterials;
            for (var j = 0; j < materials.Length; j++)
            {
                HeadlessSceneStripper.UnloadMaterialTextures(materials[j]);
            }
        }
        _renderersBuffer.Clear();
    }
}
