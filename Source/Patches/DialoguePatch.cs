using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace PawnInspire.Patches;

/// <summary>
/// Harmony patch to intercept player dialogue execution and apply inspiration effects.
/// Hooks into CustomDialogueService.ExecuteDialogue to process player messages.
/// </summary>
[HarmonyPatch]
public static class DialoguePatch
{
    /// <summary>Cached reference to RimTalk's Cache.GetPlayer() method.</summary>
    private static MethodInfo _getPlayerMethod;

    /// <summary>
    /// Target the ExecuteDialogue method in CustomDialogueService.
    /// </summary>
    private static MethodBase TargetMethod()
    {
        // Find the CustomDialogueService type from RimTalk
        var rimTalkAssembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "RimTalk");

        if (rimTalkAssembly == null)
        {
            Log.Warning("[PawnInspire] Could not find RimTalk assembly. PawnInspire will not function.");
            return null;
        }

        // CustomDialogueService is in RimTalk.Service namespace
        var serviceType = rimTalkAssembly.GetType("RimTalk.Service.CustomDialogueService");
        if (serviceType == null)
        {
            Log.Warning("[PawnInspire] Could not find CustomDialogueService type in RimTalk.");
            return null;
        }

        var method = serviceType.GetMethod("ExecuteDialogue", BindingFlags.Public | BindingFlags.Static);
        if (method == null)
        {
            Log.Warning("[PawnInspire] Could not find ExecuteDialogue method in CustomDialogueService.");
            return null;
        }

        // Also get Cache.GetPlayer method for player detection
        var cacheType = rimTalkAssembly.GetType("RimTalk.Data.Cache");
        if (cacheType != null)
        {
            _getPlayerMethod = cacheType.GetMethod("GetPlayer", BindingFlags.Public | BindingFlags.Static);
        }

        Log.Message($"[PawnInspire] Found target method: {method.FullDescription()}");
        return method;
    }

    /// <summary>
    /// Check if a pawn is the player pawn using RimTalk's Cache.
    /// </summary>
    private static bool IsPlayerPawn(Pawn pawn)
    {
        if (pawn == null) return false;

        // Use RimTalk's Cache.GetPlayer() if available
        if (_getPlayerMethod != null)
        {
            try
            {
                var playerPawn = _getPlayerMethod.Invoke(null, null) as Pawn;
                if (playerPawn != null && pawn == playerPawn)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Warning($"[PawnInspire] Error calling Cache.GetPlayer(): {ex}");
            }
        }

        // Fallback: check by faction
        if (Faction.OfPlayer != null && pawn.Faction == Faction.OfPlayer)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Postfix to process inspiration after dialogue is executed.
    /// </summary>
    [HarmonyPostfix]
    public static void Postfix(Pawn initiator, Pawn recipient, string message)
    {
        Log.Message($"[PawnInspire] DialoguePatch.Postfix called: {initiator?.LabelShort} -> {recipient?.LabelShort}, msg: '{message}'");

        // Only process player-initiated dialogue
        if (initiator == null || !IsPlayerPawn(initiator))
        {
            Log.Message($"[PawnInspire] Skipping: initiator is not player pawn");
            return;
        }

        // Only process if there's a valid recipient
        if (recipient == null)
        {
            Log.Message($"[PawnInspire] Skipping: recipient is null");
            return;
        }

        // Skip empty messages
        if (message.NullOrEmpty())
        {
            Log.Message($"[PawnInspire] Skipping: message is empty");
            return;
        }

        try
        {
            Log.Message($"[PawnInspire] Processing inspiration for {recipient.LabelShort}...");
            // Process inspiration effect
            InspireService.ProcessInspire(recipient, message);
        }
        catch (System.Exception ex)
        {
            Log.Error($"[PawnInspire] Error in DialoguePatch.Postfix: {ex}");
        }
    }
}
