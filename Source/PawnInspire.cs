using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace PawnInspire;

/// <summary>
/// Main mod entry point for Pawn Inspire.
/// Initializes Harmony patches and services when the game loads.
/// </summary>
public class PawnInspire : GameComponent
{
    /// <summary>Harmony instance for patching.</summary>
    public static Harmony HarmonyInstance { get; private set; }

    /// <summary>Mod instance for accessing saved data.</summary>
    public static PawnInspire Instance { get; private set; }

    /// <summary>Whether RimTalk is detected as loaded.</summary>
    public static bool RimTalkLoaded { get; private set; }

    /// <summary>
    /// Static constructor - called when assembly is loaded.
    /// </summary>
    static PawnInspire()
    {
        Log.Message("[PawnInspire] Assembly loaded - static constructor called");
    }

    /// <summary>
    /// Constructor - called by RimWorld on mod load.
    /// </summary>
    public PawnInspire(Game game)
    {
        Instance = this;
        Log.Message("[PawnInspire] GameComponent constructor called");
    }

    /// <summary>
    /// Called when starting a new game.
    /// </summary>
    public override void StartedNewGame()
    {
        base.StartedNewGame();
        Log.Message("[PawnInspire] StartedNewGame called");
        Initialize();
    }

    /// <summary>
    /// Called when loading a game.
    /// </summary>
    public override void LoadedGame()
    {
        base.LoadedGame();
        Log.Message("[PawnInspire] LoadedGame called");
        Initialize();
    }

    /// <summary>
    /// Initialize the mod - apply patches and initialize services.
    /// </summary>
    private void Initialize()
    {
        Log.Message("[PawnInspire] Initialize() started");

        // Check if RimTalk is loaded
        RimTalkLoaded = false;
        foreach (var mod in LoadedModManager.RunningMods)
        {
            Log.Message($"[PawnInspire] Checking mod: {mod.Name} ({mod.PackageId})");
            if (mod.PackageId == "cj.rimtalk")
            {
                RimTalkLoaded = true;
                Log.Message("[PawnInspire] RimTalk found in running mods!");
                break;
            }
        }

        if (!RimTalkLoaded)
        {
            Log.Warning("[PawnInspire] RimTalk not detected! PawnInspire requires RimTalk to function.");
            return;
        }

        Log.Message("[PawnInspire] RimTalk detected, initializing...");

        // Apply Harmony patches
        if (HarmonyInstance == null)
        {
            HarmonyInstance = new Harmony("cj.pawninspire");

            try
            {
                HarmonyInstance.PatchAll(Assembly.GetExecutingAssembly());
                Log.Message($"[PawnInspire] Harmony patches applied successfully");
            }
            catch (System.Exception ex)
            {
                Log.Error($"[PawnInspire] Failed to apply Harmony patches: {ex}");
            }
        }

        // Initialize the inspire service
        try
        {
            InspireService.Initialize();
        }
        catch (System.Exception ex)
        {
            Log.Error($"[PawnInspire] Failed to initialize InspireService: {ex}");
        }
    }

    /// <summary>
    /// Write mod data to save file.
    /// </summary>
    public override void ExposeData()
    {
        base.ExposeData();
        // No persistent data needed for this mod
    }
}
