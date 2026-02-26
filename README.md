# Pawn Inspire - RimTalk Submod

A RimWorld submod that allows players to inspire pawns through dialogue. Speak to your pawns with encouraging words to grant them buffs, or warn them of danger to increase their combat effectiveness.

## Requirements

- RimWorld 1.6
- RimTalk (required dependency)
- Harmony (required by RimTalk)

## Features

- **Keyword Detection**: Automatically detects inspiring words in player dialogue
- **Mood Boosts**: Praise your pawns to improve their mood
- **Combat Buffs**: Warn pawns of danger to increase their dodge chance
- **Sentiment Analysis**: Fallback system that analyzes the emotional tone of your words
- **Customizable**: Add your own keywords and effects via XML definitions

## Usage

1. Enable both RimTalk and Pawn Inspire in your mod load order
2. Right-click a colonist → Talk
3. Enter inspiring words:
   - "做得好" / "Good job!" / "Well done!" → Mood boost (+8)
   - "快躲开" / "Dodge!" / "Watch out!" → Tactical alert (+15% dodge chance)
   - "加油" / "Fight!" / "Attack!" → Combat motivation (+5 mood, +5% melee hit)
   - "继续努力" / "Keep going!" / "Work hard!" → Work motivation (+5 mood, +10% work speed)

4. Positive or negative sentiment that doesn't match keywords will still apply mood effects

## Keyword List (Chinese & English)

### 战术提醒 (Tactical Warning)
- 快躲开，躲开，闪避，躲避, dodge, move, watch out, careful, duck

### 赞美 (Praise)
- 做得好，太棒了，厉害，干得好，不错, good job, well done, nice, great, awesome, excellent, perfect, brilliant, outstanding

### 战斗激励 (Combat Motivation)
- 加油，战斗，打败他们，击败他们，反击, fight, attack, beat them, get them, show them

### 工作鼓励 (Work Encouragement)
- 继续努力，加油干，坚持，工作, keep going, work hard, don't give up, keep it up, persevere

## Adding Custom Effects

Edit `Defs/InspireEffectDefs.xml` to add new keyword-effect pairs:

```xml
<PawnInspire.InspireEffectDef>
    <defName>YourDefName</defName>
    <label>your label</label>
    <keywords>
        <li>keyword1</li>
        <li>keyword2</li>
    </keywords>
    <effectType>Thought</effectType>
    <thoughtDef>YourThoughtDef</thoughtDef>
</PawnInspire.InspireEffectDef>
```

## Effect Types

- **Thought**: Applies a mood thought with optional stat offsets
- **Buff**: Applies a temporary hediff buff
- **Hediff**: Applies a custom hediff effect

## File Structure

```
PawnInspire/
├── About/
│   └── About.xml              # Mod metadata
├── Source/
│   ├── PawnInspire.cs         # Main mod entry (GameComponent)
│   ├── InspireService.cs      # Core inspiration logic
│   ├── InspireDefOf.cs        # Def references
│   ├── InspireEffectDef.cs    # Effect definition class
│   └── Patches/
│       └── DialoguePatch.cs   # Harmony patch for dialogue
├── Defs/
│   ├── InspireEffectDefs.xml  # Keyword-effect mappings
│   ├── ThoughtDefs.xml        # Mood effect definitions
│   └── HediffDefs.xml         # Temporary buff definitions
└── PawnInspire.csproj         # Project file
```

## Building

```bash
# Build (requires RIMWORLD_DIR environment variable)
dotnet build -c Release -p:EnableBubbles=false

# Build for specific game version
dotnet build -c Release -p:GameVersion=1.6 -p:EnableBubbles=false
```

## License

This mod is open source and available under the MIT License.

## Credits

- Built on top of the RimTalk mod framework
- Uses Harmony for runtime patching
