using EFT.Interactive;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Fika.Headless.Patches;

/// <summary>
/// Attempts to fix a nullref due to renders being disabled
/// </summary>
public class WindowBreaker_UpdateToFalling_Transpiler : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WindowBreaker)
            .GetMethod(nameof(WindowBreaker.UpdateToFalling));
    }
    
    [PatchPrefix]
    public static bool Prefix(WindowBreaker __instance, WindowBreaker.Piece piece, bool wasStuck, in Vector3 position, in Vector3 force, bool instantFall)
    {
        if (wasStuck)
        {
            var ballisticCollider = piece.Description.BallisticCollider;
            ballisticCollider.UnsubscribeHitAction();
            ballisticCollider.enabled = false;
        }

        if (instantFall)
        {
            WindowBreaker.DestroyPiece(piece);
            return false;
        }

        var destroyTime = Random.Range(__instance.TimeUntilPartDie * 0.5f, __instance.TimeUntilPartDie * 1.5f);
        __instance.PieceDestroyTask(piece, destroyTime, position, force.normalized).HandleExceptions();
        return false;
    }
}

/// <summary>
/// Returns broken window pieces to the pool without logging <c>Piece.MeshRenderer is null</c>
/// when renderers have been stripped on headless.
/// </summary>
public sealed class WindowBreakerManager_ReturnToPool_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WindowBreakerManager).GetMethod(
            nameof(WindowBreakerManager.ReturnToPool),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    [PatchPrefix]
    public static bool Prefix(WindowBreakerManager __instance, BrokenWindowPiece piece)
    {
        if (__instance == null)
        {
            return false;
        }

        if (piece.Transform != null && WindowBreakerManager.Instance != null)
        {
            piece.Transform.parent = WindowBreakerManager.Instance.transform;
            piece.Transform.localScale = Vector3.one;
        }

        if (piece.MeshRenderer != null)
        {
            piece.MeshRenderer.enabled = false;
            piece.MeshRenderer.sharedMaterial = null;
        }

        if (piece.MeshFilter != null)
        {
            piece.MeshFilter.sharedMesh = null;
        }

        if (piece.MeshCollider != null)
        {
            piece.MeshCollider.sharedMesh = null;
        }

        __instance._pieces?.Enqueue(piece);
        return false;
    }
}
