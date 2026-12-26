using Comfort.Common;
using Diz.Resources;
using EFT;
using EFT.Communications;
using EFT.InputSystem;
using EFT.UI;
using EFT.Utilities;
using Fika.Core.Main.GameMode;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Headless.Classes.GameMode;
using JsonType;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace Fika.Headless.Patches.GameMode;

internal class Headless_LocalGameCreator_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TarkovApplication)
            .GetMethod(nameof(TarkovApplication.LocalGameCreate));
    }

    [PatchPrefix]
    public static bool Prefix(ref Il2CppSystem.Threading.Tasks.Task __result, TarkovApplication __instance, TimeAndWeatherSettings timeAndWeather,
        ClientMetricsEvents metricsEvents, ClientMetricsConfig metricsConfig, GameWorld gameWorld)
    {
#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger.LogInfo("Headless_LocalGameCreator_Patch:Prefix");
#endif
        __result = CreateFikaGame(__instance, timeAndWeather, __instance._raidSettings, __instance._localGameDateTime,
            __instance._fixedDeltaTime, metricsEvents, gameWorld, __instance._menuOperation,
            __instance._unsubscriber, __instance.BundleLock).ToIl2Cpp();
        return false;
    }

    public static async Task CreateFikaGame(TarkovApplication instance, TimeAndWeatherSettings timeAndWeather,
        RaidSettings raidSettings, GameDateTime localGameDateTime, float fixedDeltaTime, ClientMetricsEvents metricsEvents,
        GameWorld gameWorld, MainMenuShowOperation menuOperation, CompositeDisposable unsubscriber, BundleLock bundleLock)
    {
        var isTransit = FikaBackendUtils.IsTransit;

        if (!isTransit)
        {
            FikaBackendUtils.CachedRaidSettings = raidSettings;
        }
        else if (isTransit && FikaBackendUtils.CachedRaidSettings != null)
        {
            FikaHeadlessPlugin.FikaHeadlessLogger.LogInfo("Applying cached raid settings from previous raid");
            var cachedSettings = FikaBackendUtils.CachedRaidSettings;
            raidSettings.WavesSettings = cachedSettings.WavesSettings;
            raidSettings.BotSettings = cachedSettings.BotSettings;
            raidSettings.MetabolismDisabled = cachedSettings.MetabolismDisabled;
            raidSettings.PlayersSpawnPlace = cachedSettings.PlayersSpawnPlace;
        }

        metricsEvents.SetGamePrepared();

        if (Singleton<NotificationManager>.Instantiated)
        {
            Singleton<NotificationManager>.Instance.Deactivate();
        }

        var session = instance.Session;
        if (session == null)
        {
            throw new NullReferenceException("Backend session was null when initializing game!");
        }

        var profile = session.GetProfileBySide(raidSettings.Side);

        profile.Inventory.Stash = null;
        profile.Inventory.QuestStashItems = null;
        profile.Inventory.DiscardLimits = Singleton<ItemFactory>.Instance.GetDiscardLimits();

#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger.LogInfo($"RaidSettings TransitType: {raidSettings.transitionType}");
#endif

        if (!raidSettings.isInTransition)
        {
            await session.SendRaidSettings(raidSettings);
        }
        LocalRaidSettings localRaidSettings = new()
        {
            location = raidSettings.LocationId,
            timeVariant = raidSettings.SelectedDateTime,
            mode = ELocalMode.PVE_OFFLINE,
            playerSide = raidSettings.Side,
            transitionType = raidSettings.transitionType
        };
        instance._localRaidSettings = localRaidSettings;

        var localSettings = await instance.Session.LocalRaidStarted(localRaidSettings);
        var botControllerSettings = raidSettings.BotSettings;
        botControllerSettings.ExcludedBosses = localSettings.excludedBosses;
        raidSettings.BotSettings = botControllerSettings;
        var raidSettingsToUpdate = instance._localRaidSettings;
        var escapeTimeLimit = raidSettings.SelectedLocation.EscapeTimeLimit;
        raidSettings.SelectedLocation = localSettings.locationLoot;
        raidSettings.SelectedLocation.EscapeTimeLimit = escapeTimeLimit;
        raidSettingsToUpdate.serverId = localSettings.serverId;
        raidSettingsToUpdate.selectedLocation = localSettings.locationLoot;
        raidSettingsToUpdate.selectedLocation.EscapeTimeLimit = escapeTimeLimit;

        var transitData = FikaBackendUtils.TransitData;
        transitData.transitionType = raidSettings.transitionType;
        raidSettingsToUpdate.transition = FikaBackendUtils.TransitData;

        instance.Matchmaker.UpdateMatchingStatus(instance.Matchmaker.MatchingProgress.CurrentStage, new Il2CppSystem.Nullable<float>());
        Singleton<FikaServer>.Instance.LocationReceived = true;

        StartHandler startHandler = new(instance, session.Profile, session.ProfileOfPet, raidSettings.SelectedLocation);

        var raidLimits = GetRaidMinutes(raidSettings.SelectedLocation.EscapeTimeLimit);

        var headlessGame = HeadlessGame.Create(gameWorld, localGameDateTime, raidSettings.SelectedLocation, timeAndWeather,
            raidSettings.WavesSettings, raidSettings.SelectedDateTime, new Action<Result<ExitStatus, Il2CppSystem.TimeSpan, ClientMetrics>>(startHandler.HandleStop),
            fixedDeltaTime, instance.PlayerUpdateQueue, instance.Session, raidLimits, localRaidSettings, raidSettings);

        startHandler.HeadlessGame = headlessGame;

        Singleton<AbstractGame>.Create(headlessGame);
        unsubscriber.AddDisposable(headlessGame.Cast<AbstractGame>());
        Il2CppSystem.Action releaseSingleton = new Action(startHandler.ReleaseSingleton);
        unsubscriber.AddDisposable(releaseSingleton);
        metricsEvents.SetGameCreated();
        FikaEventDispatcher.DispatchEvent(new AbstractGameCreatedEvent(headlessGame));

        headlessGame.SetMatchmakerStatus("Headless game created");

        try
        {
            await headlessGame.Init(raidSettings.BotSettings);
        }
        catch (Exception ex)
        {
            FikaHeadlessPlugin.FikaHeadlessLogger.LogError(ex.Message);
            throw;
        }
        UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
        menuOperation?.Unsubscribe();
        bundleLock.MaxConcurrentOperations = 1;
        gameWorld.OnGameStarted();

        FikaEventDispatcher.DispatchEvent(new GameWorldStartedEvent(gameWorld));
    }

    private static TimeSpan GetRaidMinutes(int defaultMinutes)
    {
        return TimeSpan.FromSeconds(60 * defaultMinutes);
    }

    private class StartHandler(TarkovApplication tarkovApplication, Profile pmcProfile, Profile scavProfile,
        LocationSettings.Location location)
    {
        private readonly TarkovApplication _tarkovApplication = tarkovApplication;
        // The callback made of this object is never collected, so it must not hold on to the profiles
        private readonly string _pmcProfileId = pmcProfile.Id;
        private Profile _scavProfile = scavProfile;
        private readonly LocationSettings.Location _location = location;
        public HeadlessGame HeadlessGame;

        public void HandleStop(Result<ExitStatus, Il2CppSystem.TimeSpan, ClientMetrics> result)
        {
            var profile = _scavProfile;
            _scavProfile = null;
            _tarkovApplication.OnGameEnd(_pmcProfileId, profile, _location, result);
        }

        public void ReleaseSingleton()
        {
            Singleton<AbstractGame>.Release(HeadlessGame);
            FikaGlobals.FikaGame = null;
        }
    }
}
