using BepInEx.Logging;
using System;
using System.Collections.Generic;
using UnityEngine.LowLevel;

namespace Fika.Headless.Patches.PlayerLoopSystems;

/// <summary>
/// Permanently disables visual-only Unity PlayerLoop subsystems on headless clients
/// (video playback, timeline director, VFX, and particle system ticks).
/// </summary>
public static class HeadlessPlayerLoopTrimmer
{
    private static readonly HashSet<string> _disabledSubsystems = new(StringComparer.Ordinal)
    {
        "UpdateVideo",
        "DirectorUpdate",
        "VFXUpdate",
        "ParticleSystemUpdate"
    };

    public static void Trim(ManualLogSource logger)
    {
        var root = PlayerLoop.GetCurrentPlayerLoop();
        var removed = TrimRecursive(ref root);
        if (removed > 0)
        {
            PlayerLoop.SetPlayerLoop(root);
            logger.LogInfo($"Trimmed {removed} visual-only Unity PlayerLoop subsystem(s)");
        }
    }

    private static int TrimRecursive(ref PlayerLoopSystem system)
    {
        var subs = system.subSystemList;
        if (subs == null || subs.Length == 0)
        {
            return 0;
        }

        var removed = 0;
        var kept = new List<PlayerLoopSystem>(subs.Length);

        for (var i = 0; i < subs.Length; i++)
        {
            var entry = subs[i];
            var typeName = entry.type?.Name;
            if (typeName != null && _disabledSubsystems.Contains(typeName))
            {
                removed++;
                continue;
            }

            removed += TrimRecursive(ref entry);
            kept.Add(entry);
        }

        if (kept.Count != subs.Length)
        {
            system.subSystemList = kept.ToArray();
        }

        return removed;
    }
}
