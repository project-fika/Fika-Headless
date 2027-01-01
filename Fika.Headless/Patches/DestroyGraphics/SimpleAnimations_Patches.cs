using EFT;
using SPTushonka.Reflection.Patching;
using System;
#if DEBUG
using System.Collections.Generic;
#endif
using System.Reflection;

namespace Fika.Headless.Patches.DestroyGraphics;

/// <summary>
/// Switches the headless client from full client animation/weapon bundles to EFT's built-in
/// dedicated-server "simple" animation tier:
/// 1. Replaces the EasyAssets bundle exclusion filter to allow simple_* animation bundles
///    while excluding full character_animations.bundle, spirit_* bundles, and weapon /client_assets.bundle.
/// 2. Points InGameBundles character controller ResourceKeys to their *_simple.generated controllers.
/// 3. Swaps WeaponPrefab to _animatorSimple and _weaponObjectSimple before instantiation.
/// </summary>
public sealed class AssetsEnvironment_CreateEasyAssets_Patch : ModulePatch
{
    private const string WeaponsPrefix = "assets/content/weapons/";
    private const string ClientAssetsSuffix = "/client_assets.bundle";
    private const string AudioVoicePrefix = "assets/content/audio/voice/";
    private const string AudioPhrasesPrefix = "assets/content/audio/phrases/";
    private const string AudioBanksPrefix = "assets/content/audio/banks/";
    private const string AudioWeaponsPrefix = "assets/content/audio/weapons/";
    private const string AudioIntroPrefix = "assets/content/audio/intro/";
    private const string AudioStartMissionPrefix = "assets/content/audio/startmission/";
    private const string PocketMapPrefix = "assets/content/pocketmap/";
    private const string TraderLipSyncBundle = "assets/scripts/traderlipsyncscriptableobject.bundle";
    private const string HandsPrefix = "assets/content/hands/";

#if DEBUG
    private static readonly HashSet<string> _excludedBundles = new(StringComparer.OrdinalIgnoreCase);
    private static int _excludedCharacterAnimCount;
    private static int _excludedSpiritCount;
    private static int _excludedWeaponClientAssetsCount;
    private static int _excludedAudioCount;
    private static int _excludedMiscVisualCount;
    private static bool _loggedExclusionSummary;
#endif

    protected override MethodBase GetTargetMethod()
    {
        return typeof(AssetsEnvironment).GetMethod(nameof(AssetsEnvironment.CreateEasyAssets));
    }

    [PatchPrefix]
    public static void Prefix(ref Il2CppSystem.Func<string, bool> shouldExclude)
    {
#if DEBUG
        _excludedBundles.Clear();
        _excludedCharacterAnimCount = 0;
        _excludedSpiritCount = 0;
        _excludedWeaponClientAssetsCount = 0;
        _excludedAudioCount = 0;
        _excludedMiscVisualCount = 0;
        _loggedExclusionSummary = false;
#endif

        ApplySimpleCharacterControllers();
        StripFirstPersonHandsPreload();
        shouldExclude = (Il2CppSystem.Func<string, bool>)ShouldExcludeBundle;
#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo("[SimpleAnim] Enabled headless simple animations and bundle exclusion filter.");
#endif
    }

#if DEBUG
    internal static void LogExclusionSummaryOnce()
    {
        if (_loggedExclusionSummary || _excludedBundles.Count == 0)
        {
            return;
        }

        _loggedExclusionSummary = true;
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo(
            $"[SimpleAnim] Excluded {_excludedBundles.Count} unique bundle(s) from EasyAssets " +
            $"(character_animations: {_excludedCharacterAnimCount}, weapon client_assets: {_excludedWeaponClientAssetsCount}, " +
            $"spirit: {_excludedSpiritCount}, audio: {_excludedAudioCount}, pocketmap/lipsync: {_excludedMiscVisualCount}).");
    }
#endif

    private static bool ShouldExcludeBundle(string bundlePath)
    {
        if (string.IsNullOrEmpty(bundlePath))
        {
            return false;
        }

        // Exclude full client character animations (replaced by simple_character_animations.bundle)
        if (bundlePath.Contains(InGameBundles.CharacterAnimationsBundle, StringComparison.OrdinalIgnoreCase))
        {
#if DEBUG
            if (_excludedBundles.Add(bundlePath))
            {
                _excludedCharacterAnimCount++;
            }
#endif
            return true;
        }

        // Exclude unused spirit animation & controller bundles (UseSpiritPlayer is false on headless)
        if (bundlePath.Contains(InGameBundles.SpiritCharacterAnimationsBundle, StringComparison.OrdinalIgnoreCase)
            || bundlePath.Contains(InGameBundles.SpiritWeaponAnimationsBundle, StringComparison.OrdinalIgnoreCase)
            || bundlePath.Contains(InGameBundles.ZombieSpiritControllersBundle, StringComparison.OrdinalIgnoreCase))
        {
#if DEBUG
            if (_excludedBundles.Add(bundlePath))
            {
                _excludedSpiritCount++;
            }
#endif
            return true;
        }

        // Exclude weapon client_assets.bundle (weapon textures, high-poly FBX models, and full weapon clips;
        // replaced by _weaponObjectSimple + _animatorSimple -> simple_animations.bundle).
        // Scoped to assets/content/weapons/ so non-weapon bundles are untouched.
        if (bundlePath.StartsWith(WeaponsPrefix, StringComparison.OrdinalIgnoreCase)
            && bundlePath.EndsWith(ClientAssetsSuffix, StringComparison.OrdinalIgnoreCase))
        {
#if DEBUG
            if (_excludedBundles.Add(bundlePath))
            {
                _excludedWeaponClientAssetsCount++;
            }
#endif
            return true;
        }

        // Exclude pure audio clip dependency bundles (voice, phrases, sound banks, weapon clips, intro/startmission).
        // TagBank/SoundBank metadata (NetId, ClipLength) lives in the parent prefab/bank bundles so bot voice
        // triggers and SoundBank lookups remain intact without decompressing ~2.1 GB of AudioClips.
        if (bundlePath.StartsWith(AudioVoicePrefix, StringComparison.OrdinalIgnoreCase)
            || bundlePath.StartsWith(AudioPhrasesPrefix, StringComparison.OrdinalIgnoreCase)
            || bundlePath.StartsWith(AudioBanksPrefix, StringComparison.OrdinalIgnoreCase)
            || bundlePath.StartsWith(AudioWeaponsPrefix, StringComparison.OrdinalIgnoreCase)
            || bundlePath.StartsWith(AudioIntroPrefix, StringComparison.OrdinalIgnoreCase)
            || bundlePath.StartsWith(AudioStartMissionPrefix, StringComparison.OrdinalIgnoreCase))
        {
#if DEBUG
            if (_excludedBundles.Add(bundlePath))
            {
                _excludedAudioCount++;
            }
#endif
            return true;
        }

        // Exclude 2D UI pocket map tiles (~593 MB), 3D trader lip-sync data (~2.16 GB),
        // and first-person hands/watch dependency bundles (~2.44 GB on disk).
        if (bundlePath.StartsWith(PocketMapPrefix, StringComparison.OrdinalIgnoreCase)
            || bundlePath.Equals(TraderLipSyncBundle, StringComparison.OrdinalIgnoreCase)
            || bundlePath.StartsWith(HandsPrefix, StringComparison.OrdinalIgnoreCase))
        {
#if DEBUG
            if (_excludedBundles.Add(bundlePath))
            {
                _excludedMiscVisualCount++;
            }
#endif
            return true;
        }

        return false;
    }

    private static void ApplySimpleCharacterControllers()
    {
#if DEBUG
        int swapped = 0;
        swapped += SetRcid(InGameBundles.CLIENT_PLAYER_ANIMATOR_CONTROLLER, "PlayerAnimController_simple.generated");
        swapped += SetRcid(InGameBundles.CLIENT_BASE_BOT_ANIMATOR_CONTROLLER, "BaseBotAnimController_simple.generated");
        swapped += SetRcid(InGameBundles.CLIENT_TAGILLA_BOT_ANIMATOR_CONTROLLER, "TagillaBotAnimController_simple.generated");
        swapped += SetRcid(InGameBundles.CLIENT_BOAR_BOT_ANIMATOR_CONTROLLER, "BoarBotAnimController_simple.generated");
        swapped += SetRcid(InGameBundles._CIVILLIAN_ANIMATOR_CONTROLLER, "Civilian_anim_controller_simple.generated");
#else
        SetRcid(InGameBundles.CLIENT_PLAYER_ANIMATOR_CONTROLLER, "PlayerAnimController_simple.generated");
        SetRcid(InGameBundles.CLIENT_BASE_BOT_ANIMATOR_CONTROLLER, "BaseBotAnimController_simple.generated");
        SetRcid(InGameBundles.CLIENT_TAGILLA_BOT_ANIMATOR_CONTROLLER, "TagillaBotAnimController_simple.generated");
        SetRcid(InGameBundles.CLIENT_BOAR_BOT_ANIMATOR_CONTROLLER, "BoarBotAnimController_simple.generated");
        SetRcid(InGameBundles._CIVILLIAN_ANIMATOR_CONTROLLER, "Civilian_anim_controller_simple.generated");
#endif

        ResourceKey zombieController = InGameBundles._ZOMBIE_DEFAULT_ANIMATOR_CONTROLLER;
        if (zombieController != null)
        {
            zombieController.path = InGameBundles.ZombieSimpleControllersBundle;
            zombieController.rcid = "Zombie_anim_controller_clean_simple.generated";
#if DEBUG
            swapped++;
#endif
        }

#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo($"[SimpleAnim] Swapped {swapped}/6 character animator controller ResourceKeys to *_simple.generated.");
#endif
    }

    private static int SetRcid(ResourceKey key, string rcid)
    {
        if (key == null)
        {
            return 0;
        }

        key.rcid = rcid;
        return 1;
    }

    private static void StripFirstPersonHandsPreload()
    {
        var preload = InGameBundles.ADDITIONAL_BUNDLES_TO_PRELOAD;
        if (preload == null || preload.Length == 0)
        {
            return;
        }

        int keepCount = 0;
        for (int i = 0; i < preload.Length; i++)
        {
            string entry = preload[i];
            if (string.IsNullOrEmpty(entry) || !entry.StartsWith(HandsPrefix, StringComparison.OrdinalIgnoreCase))
            {
                keepCount++;
            }
        }

        if (keepCount == preload.Length)
        {
            return;
        }

        var filtered = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray(keepCount);
        int idx = 0;
        for (int i = 0; i < preload.Length; i++)
        {
            string entry = preload[i];
            if (string.IsNullOrEmpty(entry) || !entry.StartsWith(HandsPrefix, StringComparison.OrdinalIgnoreCase))
            {
                filtered[idx++] = entry;
            }
        }

        InGameBundles.ADDITIONAL_BUNDLES_TO_PRELOAD = filtered;
#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo(
            $"[SimpleAnim] Stripped {preload.Length - keepCount} first-person hands bundle(s) from ADDITIONAL_BUNDLES_TO_PRELOAD.");
#endif
    }
}

public sealed class WeaponPrefab_CreateObjectInstance_Patch : ModulePatch
{
#if DEBUG
    private static readonly HashSet<string> _loggedWeapons = new(StringComparer.OrdinalIgnoreCase);
#endif

    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponPrefab).GetMethod(nameof(WeaponPrefab.CreateObjectInstance));
    }

    [PatchPrefix]
    public static void Prefix(WeaponPrefab __instance)
    {
        if (__instance == null || __instance._objectInstance != null)
        {
            return;
        }

#if DEBUG
        AssetsEnvironment_CreateEasyAssets_Patch.LogExclusionSummaryOnce();

        bool swappedAnim = false;
        bool swappedPrefab = false;
#endif

        RuntimeAnimatorController simpleAnim = __instance._animatorSimple;
        if (simpleAnim != null)
        {
            AnimatorOverrideController overrideController = simpleAnim.TryCast<AnimatorOverrideController>();
            if (overrideController == null || overrideController.runtimeAnimatorController != null)
            {
                __instance._originalAnimatorController = simpleAnim;
#if DEBUG
                swappedAnim = true;
#endif
            }
        }

        if (__instance._weaponObjectSimple != null)
        {
            __instance._weaponObject = __instance._weaponObjectSimple;
#if DEBUG
            swappedPrefab = true;
#endif
        }

#if DEBUG
        string weaponName = __instance.name ?? "<unnamed>";
        if (_loggedWeapons.Add(weaponName))
        {
            if (swappedAnim && swappedPrefab)
            {
                FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo($"[SimpleAnim] Swapped weapon '{weaponName}' (animator + simple prefab).");
            }
            else
            {
                FikaHeadlessPlugin.FikaHeadlessLogger?.LogWarning(
                    $"[SimpleAnim] Partial/no swap for weapon '{weaponName}' (swappedAnim={swappedAnim}, swappedPrefab={swappedPrefab}).");
            }
        }
#endif
    }
}
