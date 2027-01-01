using System;
using System.Reflection;
using EFT;
using EFT.AssetsManager;
using SPTushonka.Reflection.Patching;

namespace Fika.Headless.Patches.LoadingPatches;

/// <summary>
/// Shrinks initial <see cref="ObjectsFactory"/> asset pool sizes on headless so raid startup
/// does not pre-instantiate dozens of extra ammo, magazine, weapon, and loot prefabs in RAM.
/// Pools still expand on demand via <c>PopOrCreate</c> whenever more instances are needed.
/// </summary>
public sealed class ObjectsFactory_RegisterLoadBundlesAndCreatePools_Patch : ModulePatch
{
    private const int MaxAmmoPoolSize = 1;
    private const int MaxWeaponsPoolSize = 2;
    private const int MaxMagsPoolSize = 2;
    private const int MaxItemsPoolSize = 1;

    protected override MethodBase GetTargetMethod()
    {
        return typeof(ObjectsFactory).GetMethod(
            nameof(ObjectsFactory.RegisterLoadBundlesAndCreatePools),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static void Prefix(ref ObjectsFactoryConfig config)
    {
        if (config == null)
        {
            return;
        }

        var ammo = Math.Min(config.AmmoPoolSize, MaxAmmoPoolSize);
        var weapons = Math.Min(config.WeaponsPoolSize, MaxWeaponsPoolSize);
        var mags = Math.Min(config.MagsPoolSize, MaxMagsPoolSize);
        var items = Math.Min(config.ItemsPoolSize, MaxItemsPoolSize);
        var players = config.PlayersPoolSize;

        if (ammo == config.AmmoPoolSize
            && weapons == config.WeaponsPoolSize
            && mags == config.MagsPoolSize
            && items == config.ItemsPoolSize)
        {
            return;
        }

#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo(
            $"[PoolTrim] Clamping ObjectsFactoryConfig: Ammo {config.AmmoPoolSize}->{ammo}, Weapons {config.WeaponsPoolSize}->{weapons}, Mags {config.MagsPoolSize}->{mags}, Items {config.ItemsPoolSize}->{items}, Players {players}");
#endif

        config = new ObjectsFactoryConfig(ammo, weapons, mags, items, players);
    }
}

/// <summary>
/// Sets the initial <see cref="PlayerZombieAssetPool"/> size to 0 on headless so raids do not
/// pre-instantiate 20-40 unused zombie player prefabs. If zombies are spawned, the pool still
/// creates instances on demand via <c>PopOrCreate</c>.
/// </summary>
public sealed class PlayerZombieAssetPool_Create_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PlayerZombieAssetPool).GetMethod(
            nameof(PlayerZombieAssetPool.Create),
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static void Prefix(ref int poolSize)
    {
        if (poolSize <= 0)
        {
            return;
        }

#if DEBUG
        FikaHeadlessPlugin.FikaHeadlessLogger?.LogInfo(
            $"[PoolTrim] Clamping PlayerZombieAssetPool initial size: {poolSize}->0");
#endif
        poolSize = 0;
    }
}
