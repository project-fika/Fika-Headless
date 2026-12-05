using System;
using System.Reflection;
using CommonAssets.Scripts.Cutscenes;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace Fika.Headless.Patches.Cutscenes;

internal static class CutsceneCameraAction_Patches
{
    internal abstract class Skip(Type type, string method) : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(type, method);
        }
    }

    internal class CameraShakeDeinit() : Skip(typeof(CutsceneActionCameraShakeReference), nameof(CutsceneActionCameraShakeReference.Deinit))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class CameraShakeLateUpdate() : Skip(typeof(CutsceneActionCameraShakeReference), nameof(CutsceneActionCameraShakeReference.LateUpdate))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class CameraShakeOnDestroy() : Skip(typeof(CutsceneActionCameraShakeReference), nameof(CutsceneActionCameraShakeReference.OnDestroy))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class CameraToOriginalRootInit() : Skip(typeof(CutsceneActionCameraToOriginalRoot), nameof(CutsceneActionCameraToOriginalRoot.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class CameraToTimelineRootInit() : Skip(typeof(CutsceneActionCameraToTimelineRoot), nameof(CutsceneActionCameraToTimelineRoot.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class ChangeCameraSettingsInit() : Skip(typeof(CutsceneActionChangeCameraSettings), nameof(CutsceneActionChangeCameraSettings.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class ChangeCameraSettingsDeinit() : Skip(typeof(CutsceneActionChangeCameraSettings), nameof(CutsceneActionChangeCameraSettings.Deinit))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class ChangeCameraSettingsSet() : Skip(typeof(CutsceneActionChangeCameraSettings), nameof(CutsceneActionChangeCameraSettings.SetCameraSettings))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class DamageEffectInit() : Skip(typeof(CutsceneActionDamageEffect), nameof(CutsceneActionDamageEffect.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class DisableHeadEffectsDisable() : Skip(typeof(CutsceneActionDisableHeadEffects), nameof(CutsceneActionDisableHeadEffects.DisableHeadEffects))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class DisableHeadEffectsEnable() : Skip(typeof(CutsceneActionDisableHeadEffects), nameof(CutsceneActionDisableHeadEffects.EnableHeadEffects))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class DynamicCameraSettingsSet() : Skip(typeof(CutsceneActionDynamicCameraSettingsByReference), nameof(CutsceneActionDynamicCameraSettingsByReference.SetCameraSettings))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class DynamicCameraSettingsUpdate() : Skip(typeof(CutsceneActionDynamicCameraSettingsByReference), nameof(CutsceneActionDynamicCameraSettingsByReference.Update))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class PainEffectActivateInit() : Skip(typeof(CutsceneActionPainEffectActivate), nameof(CutsceneActionPainEffectActivate.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class PainEffectActivateDeinit() : Skip(typeof(CutsceneActionPainEffectActivate), nameof(CutsceneActionPainEffectActivate.Deinit))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class PainEffectDeactivateInit() : Skip(typeof(CutsceneActionPainEffectDeactivate), nameof(CutsceneActionPainEffectDeactivate.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class WaterEffectActivateInit() : Skip(typeof(CutsceneActionWaterEffectActivate), nameof(CutsceneActionWaterEffectActivate.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class WaterEffectActivateDeinit() : Skip(typeof(CutsceneActionWaterEffectActivate), nameof(CutsceneActionWaterEffectActivate.Deinit))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }

    internal class WaterEffectDeactivateInit() : Skip(typeof(CutsceneActionWaterEffectDeactivate), nameof(CutsceneActionWaterEffectDeactivate.Init))
    {
        [PatchPrefix]
        public static bool Prefix() => false;
    }
}
