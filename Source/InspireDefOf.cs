using RimWorld;
using Verse;

namespace PawnInspire;

/// <summary>
/// DefOf references for PawnInspire defs.
/// </summary>
[DefOf]
public static class InspireDefOf
{
    /// <summary>
    /// All InspireEffectDefs loaded from XML.
    /// Accessed via DefDatabase for iteration.
    /// </summary>
    public static class EffectDefs
    {
        public static InspireEffectDef Inspire_DodgeUp => DefDatabase<InspireEffectDef>.GetNamed("Inspire_DodgeUp");
        public static InspireEffectDef Inspire_MoodBoost => DefDatabase<InspireEffectDef>.GetNamed("Inspire_MoodBoost");
        public static InspireEffectDef Inspire_CombatRush => DefDatabase<InspireEffectDef>.GetNamed("Inspire_CombatRush");
        public static InspireEffectDef Inspire_WorkHard => DefDatabase<InspireEffectDef>.GetNamed("Inspire_WorkHard");
    }

    /// <summary>
    /// Thought defs for inspiration effects.
    /// </summary>
    public static class Thoughts
    {
        public static ThoughtDef Inspire_Praised => DefDatabase<ThoughtDef>.GetNamed("Inspire_Praised");
        public static ThoughtDef Inspire_TacticalAlert => DefDatabase<ThoughtDef>.GetNamed("Inspire_TacticalAlert");
        public static ThoughtDef Inspire_Motivated => DefDatabase<ThoughtDef>.GetNamed("Inspire_Motivated");
        public static ThoughtDef Inspire_Demoralized => DefDatabase<ThoughtDef>.GetNamed("Inspire_Demoralized");
    }

    /// <summary>
    /// Hediff defs for inspiration effects.
    /// </summary>
    public static class Hediffs
    {
        public static HediffDef Inspire_CombatFocus => DefDatabase<HediffDef>.GetNamed("Inspire_CombatFocus");
    }

    static InspireDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(InspireDefOf));
    }
}
