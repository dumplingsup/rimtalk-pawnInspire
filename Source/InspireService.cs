using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace PawnInspire;

/// <summary>
/// Core service for processing pawn inspiration from player dialogue.
/// Handles keyword matching, sentiment analysis, and effect application.
/// </summary>
public static class InspireService
{
    /// <summary>Cached list of all inspiration effect definitions.</summary>
    private static List<InspireEffectDef> _allEffects;

    /// <summary>Simple positive words for sentiment analysis fallback.</summary>
    private static readonly HashSet<string> PositiveWords = new()
    {
        "good", "great", "awesome", "excellent", "amazing", "wonderful",
        "nice", "perfect", "fantastic", "brilliant", "outstanding",
        "love", "like", "happy", "proud", "best", "well done", "good job",
        "keep it up", "cheer", "celebrate", "congratulations", "congrats"
    };

    /// <summary>Simple negative words for sentiment analysis fallback.</summary>
    private static readonly HashSet<string> NegativeWords = new()
    {
        "bad", "terrible", "awful", "horrible", "worst", "hate", "dislike",
        "sad", "angry", "fail", "failure", "useless", "pathetic",
        "die", "death", "kill", "stupid", "idiot", "wrong"
    };

    /// <summary>
    /// Initialize the service by loading all effect definitions.
    /// Call this after defs are loaded.
    /// </summary>
    public static void Initialize()
    {
        try
        {
            // Check if DefDatabase is available
            var allDefs = DefDatabase<InspireEffectDef>.AllDefsListForReading;
            _allEffects = allDefs;

            Log.Message($"[PawnInspire] Loaded {_allEffects?.Count ?? 0} inspiration effect definitions");

            if (_allEffects != null)
            {
                foreach (var effect in _allEffects)
                {
                    Log.Message($"[PawnInspire]   - {effect.defName}: {effect.keywords?.Count ?? 0} keywords");
                }
            }
            else
            {
                Log.Warning("[PawnInspire] _allEffects is null after loading from DefDatabase");
                _allEffects = new List<InspireEffectDef>();
            }
        }
        catch (System.Exception ex)
        {
            Log.Error($"[PawnInspire] Failed to load InspireEffectDefs: {ex}");
            _allEffects = new List<InspireEffectDef>();
        }
    }

    /// <summary>
    /// Process a player dialogue message and apply inspiration effects to the recipient pawn.
    /// </summary>
    /// <param name="pawn">The pawn receiving the dialogue.</param>
    /// <param name="message">The player's dialogue message.</param>
    public static void ProcessInspire(Pawn pawn, string message)
    {
        Log.Message($"[PawnInspire] ProcessInspire called for {pawn.LabelShort}, message: '{message}'");

        if (pawn == null || message == null) return;

        // Try keyword matching first
        foreach (var effect in _allEffects)
        {
            Log.Message($"[PawnInspire] Checking effect: {effect.defName}, keywords: {string.Join(", ", effect.keywords)}");
            if (effect.MatchesMessage(message))
            {
                Log.Message($"[PawnInspire] Matched effect: {effect.defName}");
                ApplyEffect(pawn, effect);
                return; // Only apply first matching effect
            }
        }

        Log.Message($"[PawnInspire] No keyword match, trying sentiment analysis...");
        // Fallback to sentiment analysis
        ApplySentimentEffect(pawn, message);
    }

    /// <summary>
    /// Apply an inspiration effect to a pawn.
    /// </summary>
    /// <param name="pawn">The pawn to apply the effect to.</param>
    /// <param name="effect">The effect to apply.</param>
    public static void ApplyEffect(Pawn pawn, InspireEffectDef effect)
    {
        try
        {
            switch (effect.effectType)
            {
                case EffectType.Buff:
                    ApplyStatBuff(pawn, effect);
                    break;
                case EffectType.Thought:
                    ApplyThought(pawn, effect);
                    break;
                case EffectType.Hediff:
                    ApplyHediff(pawn, effect);
                    break;
            }

            Log.Message($"[PawnInspire] Applied effect '{effect.defName}' ({effect.GetEffectLabel()}) to {pawn.LabelShort}");
        }
        catch (Exception ex)
        {
            Log.Error($"[PawnInspire] Failed to apply effect '{effect.defName}' to {pawn.LabelShort}: {ex}");
        }
    }

    /// <summary>
    /// Apply a stat modifier buff to a pawn.
    /// </summary>
    private static void ApplyStatBuff(Pawn pawn, InspireEffectDef effect)
    {
        if (effect.stat == null) return;

        // For stat buffs, we apply a temporary hediff with the buff
        var buffDef = HediffDef.Named("Inspire_TempBuff");
        if (buffDef != null)
        {
            // Remove any existing temp buff
            var existingHediff = pawn.health.hediffSet?.hediffs.FirstOrDefault(
                h => h.def == buffDef);

            if (existingHediff != null)
            {
                pawn.health.RemoveHediff(existingHediff);
            }

            var hediff = HediffMaker.MakeHediff(buffDef, pawn);
            var comp = hediff.TryGetComp<HediffComp_Disappears>();
            if (comp != null)
            {
                comp.ticksToDisappear = (int)effect.duration;
            }

            pawn.health.AddHediff(hediff);
        }

        // Also apply the thought if defined (for stat offsets)
        if (effect.thoughtDef != null)
        {
            ApplyThought(pawn, effect);
        }
    }

    /// <summary>
    /// Apply a thought to a pawn's mood.
    /// </summary>
    private static void ApplyThought(Pawn pawn, InspireEffectDef effect)
    {
        if (effect.thoughtDef == null) return;

        // Check if pawn can have thoughts
        if (pawn.needs?.mood?.thoughts?.memories == null) return;

        // Try to gain the memory thought
        pawn.needs.mood.thoughts.memories.TryGainMemory(effect.thoughtDef);
    }

    /// <summary>
    /// Apply a hediff to a pawn.
    /// </summary>
    private static void ApplyHediff(Pawn pawn, InspireEffectDef effect)
    {
        if (effect.hediffDef == null) return;

        // Remove existing instance of the same hediff
        var existing = pawn.health.hediffSet?.hediffs.FirstOrDefault(h => h.def == effect.hediffDef);
        if (existing != null)
        {
            pawn.health.RemoveHediff(existing);
        }

        // Add the new hediff
        var hediff = HediffMaker.MakeHediff(effect.hediffDef, pawn);
        if (effect.severity > 0)
        {
            hediff.Severity = effect.severity;
        }

        pawn.health.AddHediff(hediff);
    }

    /// <summary>
    /// Analyze sentiment of a message and apply appropriate effect.
    /// </summary>
    /// <param name="pawn">The pawn to affect.</param>
    /// <param name="message">The message to analyze.</param>
    private static void ApplySentimentEffect(Pawn pawn, string message)
    {
        var sentiment = AnalyzeSentiment(message);

        if (sentiment > 0.6f)
        {
            // Positive sentiment - apply mood boost
            var positiveThought = InspireDefOf.Thoughts.Inspire_Motivated;
            if (positiveThought != null)
            {
                pawn.needs?.mood?.thoughts?.memories?.TryGainMemory(positiveThought);
            }
        }
        else if (sentiment < 0.3f)
        {
            // Negative sentiment - apply demoralized thought
            var negativeThought = InspireDefOf.Thoughts.Inspire_Demoralized;
            if (negativeThought != null)
            {
                pawn.needs?.mood?.thoughts?.memories?.TryGainMemory(negativeThought);
            }
        }
    }

    /// <summary>
    /// Simple sentiment analysis based on keyword counting.
    /// Returns a value between 0 (very negative) and 1 (very positive).
    /// </summary>
    /// <param name="message">The message to analyze.</param>
    /// <returns>Sentiment score from 0 to 1.</returns>
    public static float AnalyzeSentiment(string message)
    {
        if (message.NullOrEmpty()) return 0.5f;

        var words = message.ToLowerInvariant()
            .Split(new[] { ' ', '.', '!', '?', ',', ';', ':' }, StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet();

        var positiveCount = words.Count(w => PositiveWords.Contains(w));
        var negativeCount = words.Count(w => NegativeWords.Contains(w));

        var total = positiveCount + negativeCount;
        if (total == 0) return 0.5f; // Neutral

        return (float)positiveCount / total;
    }

    /// <summary>
    /// Get all matching effects for a message (for preview/debug).
    /// </summary>
    /// <param name="message">The message to check.</param>
    /// <returns>List of matching effect definitions.</returns>
    public static List<InspireEffectDef> GetMatchingEffects(string message)
    {
        return _allEffects.Where(e => e.MatchesMessage(message)).ToList();
    }
}
