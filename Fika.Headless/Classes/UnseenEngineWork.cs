using Fika.Headless.Classes.GameMode;
using System;
using UnityEngine.LowLevel;

namespace Fika.Headless.Classes;

/// <summary>
/// Takes engine updates that only end in a picture out of the player loop while a raid runs. <br/>
/// Loading and the menus wait for the UI, so they need to be back before the raid is cleaned up
/// </summary>
internal static class UnseenEngineWork
{
    // RendererNotifyInvisible has to stay, animation culling reads the visibility flags it updates
    private static readonly string[] _entryNames = [
        "UpdateAllRenderers",
        "PlayerUpdateCanvases",
        "UpdateCanvasRectTransform",
        "PlayerEmitCanvasGeometry",
        "SendMouseEvents"
    ];

    private static readonly IntPtr[] _updates = new IntPtr[_entryNames.Length];
    private static bool _isSkipped;

    public static void Skip(bool skip)
    {
        if (skip == _isSkipped)
        {
            return;
        }

        _isSkipped = skip;
        var playerLoop = PlayerLoop.GetCurrentPlayerLoop();
        for (var i = 0; i < _entryNames.Length; i++)
        {
            var entries = HeadlessGame.FindPlayerLoopEntry(playerLoop, _entryNames[i], out var index);
            if (entries == null)
            {
                FikaHeadlessPlugin.FikaHeadlessLogger.LogWarning($"Could not find {_entryNames[i]} in the player loop");
                continue;
            }

            if (skip)
            {
                _updates[i] = HeadlessGame.SetPlayerLoopUpdate(entries, index, IntPtr.Zero);
            }
            else
            {
                HeadlessGame.SetPlayerLoopUpdate(entries, index, _updates[i]);
            }
        }

        PlayerLoop.SetPlayerLoop(playerLoop);
    }
}
