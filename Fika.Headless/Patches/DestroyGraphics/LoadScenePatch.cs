using BSG.Unity.Wires;
using EFT.Interactive;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Strips visual-only assets (textures, materials, visual meshes, particles,
/// reflection probes, terrain rendering, and audio clip buffers) whenever a scene finishes loading.
/// Uses reusable IL2CPP list buffers to avoid temporary array allocations during scene and pool loads.
/// </summary>
public static class HeadlessSceneStripper
{
    private static readonly Type[] _protectedComponents =
    [
        typeof(WindowBreaker),
        typeof(AmbientLight),
        typeof(AreaLight),
        typeof(HotObject),
        typeof(RoadSplineGenerator),
        typeof(RoadSolidMarkGenerator),
        typeof(RoadMarksGenerator),
        typeof(WireGenerator), // These can't be removed, MeshRenderers keep these alive at the moment
        typeof(WireSplineGenerator)
    ];

    private static readonly Il2CppSystem.Collections.Generic.List<string> _texturePropNamesBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<Terrain> _terrainsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<ParticleSystem> _particlesBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<ReflectionProbe> _probesBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<LightProbeGroup> _lightProbeGroupsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<Projector> _projectorsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<LODGroup> _lodGroupsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<Light> _lightsBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<AudioSource> _audioSourcesBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<MeshCollider> _meshCollidersBuffer = new();
    private static readonly Il2CppSystem.Collections.Generic.List<Renderer> _renderersBuffer = new();
    private static readonly HashSet<int> _colliderMeshIdsBuffer = [];

    private static bool _registered;

    public static void Register()
    {
        if (_registered)
        {
            return;
        }

        _registered = true;
        SceneManager.add_sceneLoaded(new Action<Scene, LoadSceneMode>(OnSceneLoaded));
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!FikaHeadlessPlugin.DestroyRenderersOnSceneLoad.Value || !scene.IsValid())
        {
            return;
        }

        FikaHeadlessPlugin.FikaHeadlessLogger.LogDebug($"Scene {scene.name} loaded ({mode}), stripping visual assets.");

        var rootObjects = scene.GetRootGameObjects();
        for (var i = 0; i < rootObjects.Length; i++)
        {
            StripHierarchy(rootObjects[i]);
        }
    }

    internal static void UnloadMaterialTextures(Material material)
    {
        if (material == null)
        {
            return;
        }

        if (material.name.Contains("glass", StringComparison.OrdinalIgnoreCase) ||
            (material.shader != null && material.shader.name.StartsWith("TextMeshPro", StringComparison.Ordinal)))
        {
            return;
        }

        _texturePropNamesBuffer.Clear();
        material.GetTexturePropertyNames(_texturePropNamesBuffer);
        for (var i = 0; i < _texturePropNamesBuffer.Count; i++)
        {
            var propName = _texturePropNamesBuffer[i];
            if (string.IsNullOrEmpty(propName))
            {
                continue;
            }

            var tex = material.GetTexture(propName);
            if (tex != null)
            {
                material.SetTexture(propName, null);
                UnloadTexture(tex);
            }
        }
    }

    internal static void UnloadTexture(Texture tex)
    {
        if (tex == null || tex.TryCast<RenderTexture>() != null)
        {
            return;
        }

        Resources.UnloadAsset(tex);
    }

    private static void StripHierarchy(GameObject root)
    {
        if (root == null)
        {
            return;
        }

        // Disable terrain rendering while preserving TerrainCollider for physics/navigation
        _terrainsBuffer.Clear();
        root.GetComponentsInChildren(true, _terrainsBuffer);
        for (var i = 0; i < _terrainsBuffer.Count; i++)
        {
            var terrain = _terrainsBuffer[i];
            if (terrain == null)
            {
                continue;
            }

            terrain.drawHeightmap = false;
            terrain.drawTreesAndFoliage = false;
            terrain.detailObjectDensity = 0f;
            terrain.treeDistance = 0f;
            terrain.materialTemplate = null;
        }
        _terrainsBuffer.Clear();

        // Strip particles
        _particlesBuffer.Clear();
        root.GetComponentsInChildren(true, _particlesBuffer);
        for (var i = 0; i < _particlesBuffer.Count; i++)
        {
            var particle = _particlesBuffer[i];
            if (particle == null || particle.gameObject.name.Contains("door", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            particle.Stop();
            UnityEngine.Object.Destroy(particle);
        }
        _particlesBuffer.Clear();

        // Strip reflection probes, light probes, projectors, and LODGroups
        _probesBuffer.Clear();
        root.GetComponentsInChildren(true, _probesBuffer);
        for (var i = 0; i < _probesBuffer.Count; i++)
        {
            var probe = _probesBuffer[i];
            if (probe == null)
            {
                continue;
            }

            UnloadTexture(probe.bakedTexture);
            UnloadTexture(probe.customBakedTexture);
            UnityEngine.Object.Destroy(probe);
        }
        _probesBuffer.Clear();

        _lightProbeGroupsBuffer.Clear();
        root.GetComponentsInChildren(true, _lightProbeGroupsBuffer);
        for (var i = 0; i < _lightProbeGroupsBuffer.Count; i++)
        {
            if (_lightProbeGroupsBuffer[i] != null)
            {
                UnityEngine.Object.Destroy(_lightProbeGroupsBuffer[i]);
            }
        }
        _lightProbeGroupsBuffer.Clear();

        _projectorsBuffer.Clear();
        root.GetComponentsInChildren(true, _projectorsBuffer);
        for (var i = 0; i < _projectorsBuffer.Count; i++)
        {
            if (_projectorsBuffer[i] != null)
            {
                UnityEngine.Object.Destroy(_projectorsBuffer[i]);
            }
        }
        _projectorsBuffer.Clear();

        _lodGroupsBuffer.Clear();
        root.GetComponentsInChildren(true, _lodGroupsBuffer);
        for (var i = 0; i < _lodGroupsBuffer.Count; i++)
        {
            if (_lodGroupsBuffer[i] != null)
            {
                UnityEngine.Object.Destroy(_lodGroupsBuffer[i]);
            }
        }
        _lodGroupsBuffer.Clear();

        // Disable lights (keep component to avoid NREs in LampController/ControlledLampGroup)
        _lightsBuffer.Clear();
        root.GetComponentsInChildren(true, _lightsBuffer);
        for (var i = 0; i < _lightsBuffer.Count; i++)
        {
            var light = _lightsBuffer[i];
            if (light == null)
            {
                continue;
            }

            light.enabled = false;
            light.shadows = LightShadows.None;
            UnloadTexture(light.cookie);
            light.cookie = null;
        }
        _lightsBuffer.Clear();

        // Unload scene AudioClip PCM/Vorbis buffers
        _audioSourcesBuffer.Clear();
        root.GetComponentsInChildren(true, _audioSourcesBuffer);
        for (var i = 0; i < _audioSourcesBuffer.Count; i++)
        {
            var source = _audioSourcesBuffer[i];
            if (source == null)
            {
                continue;
            }

            var clip = source.clip;
            if (clip != null)
            {
                clip.UnloadAudioData();
                source.clip = null;
            }

            source.enabled = false;
        }
        _audioSourcesBuffer.Clear();

        // Collect all MeshCollider meshes so we never clear a mesh needed by physics
        _colliderMeshIdsBuffer.Clear();
        _meshCollidersBuffer.Clear();
        root.GetComponentsInChildren(true, _meshCollidersBuffer);
        for (var i = 0; i < _meshCollidersBuffer.Count; i++)
        {
            var sharedMesh = _meshCollidersBuffer[i]?.sharedMesh;
            if (sharedMesh != null)
            {
                _colliderMeshIdsBuffer.Add(sharedMesh.GetInstanceID());
            }
        }
        _meshCollidersBuffer.Clear();

        // Strip renderers, materials, textures, and visual-only meshes
        _renderersBuffer.Clear();
        root.GetComponentsInChildren(true, _renderersBuffer);
        for (var i = 0; i < _renderersBuffer.Count; i++)
        {
            var renderer = _renderersBuffer[i];
            if (renderer == null || renderer.GetComponent<TMP_Text>() != null)
            {
                continue;
            }

            var go = renderer.gameObject;
            var isProtected = go.name.Contains("door", StringComparison.OrdinalIgnoreCase) ||
                              go.name.Contains("glass", StringComparison.OrdinalIgnoreCase);

            if (!isProtected)
            {
                for (var j = 0; j < _protectedComponents.Length; j++)
                {
                    if (go.GetComponent(_protectedComponents[j].ToIl2Cpp()) != null)
                    {
                        isProtected = true;
                        break;
                    }
                }
            }

            var materials = renderer.sharedMaterials;
            for (var j = 0; j < materials.Length; j++)
            {
                var material = materials[j];
                if (material == null)
                {
                    continue;
                }

                if (material.name.Contains("glass", StringComparison.OrdinalIgnoreCase) ||
                    (material.shader != null && material.shader.name.StartsWith("TextMeshPro", StringComparison.Ordinal)))
                {
                    continue;
                }

                UnloadMaterialTextures(material);
                UnityEngine.Object.Destroy(material);
            }

            if (isProtected)
            {
                continue;
            }

            if (renderer.TryCast<SkinnedMeshRenderer>() is { } smr)
            {
                smr.enabled = false;
                smr.updateWhenOffscreen = false;
                continue;
            }

            var meshFilter = go.GetComponent<MeshFilter>();
            if (meshFilter != null)
            {
                var sharedMesh = meshFilter.sharedMesh;
                if (sharedMesh != null && !_colliderMeshIdsBuffer.Contains(sharedMesh.GetInstanceID()))
                {
                    meshFilter.sharedMesh = null;
                }
            }

#if DEBUG
            FikaHeadlessPlugin.FikaHeadlessLogger.LogDebug($"Removing Renderer: {go.name}");
#endif
            UnityEngine.Object.Destroy(renderer);
        }
        _renderersBuffer.Clear();
    }
}
