using System.Collections.Generic;
using RimWorld;
using Verse;

namespace PawnInspire;

/// <summary>
/// Effect type for inspiration effects.
/// </summary>
public enum EffectType
{
    /// <summary>Apply a stat modifier buff.</summary>
    Buff,
    /// <summary>Apply a thought/mood effect.</summary>
    Thought,
    /// <summary>Apply a hediff (custom buff/debuff).</summary>
    Hediff
}

/// <summary>
/// Definition for pawn inspiration effects.
/// Maps keywords to buffs/thoughts that are applied when player dialogue matches.
/// </summary>
public class InspireEffectDef : Def
{
    /// <summary>Keywords that trigger this effect (case-insensitive matching).</summary>
    public List<string> keywords = new();

    /// <summary>Type of effect to apply.</summary>
    public EffectType effectType = EffectType.Thought;

    // For Buff type
    /// <summary>Stat to modify (for Buff effect type).</summary>
    public StatDef stat;
    /// <summary>Stat value offset (for Buff effect type).</summary>
    public float offset = 1f;
    /// <summary>Stat value multiplier (for Buff effect type).</summary>
    public float multiplier = 1f;
    /// <summary>Duration in ticks (60000 = 1 game day) for buff effects.</summary>
    public long duration = 60000;

    // For Thought type
    /// <summary>ThoughtDef to apply (for Thought effect type).</summary>
    public ThoughtDef thoughtDef;

    // For Hediff type
    /// <summary>HediffDef to apply (for Hediff effect type).</summary>
    public HediffDef hediffDef;
    /// <summary>Severity for hediff effects.</summary>
    public float severity = 1f;

    static InspireEffectDef()
    {
        // Log when the Def type is loaded
        Log.Message("[PawnInspire] InspireEffectDef class loaded - Def type registered");
    }

    /// <summary>
    /// Check if a message contains any of the keywords for this effect.
    /// </summary>
    /// <param name="message">The message to check.</param>
    /// <returns>True if any keyword matches.</returns>
    public bool MatchesMessage(string message)
    {
        if (keywords.NullOrEmpty()) return false;

        var lowerMessage = message.ToLowerInvariant();
        foreach (var keyword in keywords)
        {
            if (!keyword.NullOrEmpty() && lowerMessage.Contains(keyword.ToLowerInvariant()))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Get the label for this effect (for logging/debug).
    /// </summary>
    public string GetEffectLabel()
    {
        return effectType switch
        {
            EffectType.Buff => $"Buff: {stat?.LabelCap} +{offset}/{multiplier}x",
            EffectType.Thought => $"Thought: {thoughtDef?.LabelCap}",
            EffectType.Hediff => $"Hediff: {hediffDef?.LabelCap}",
            _ => effectType.ToString()
        };
    }
}
