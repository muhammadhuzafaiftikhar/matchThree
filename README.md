# Match 3 Puzzle Game

A complete Match 3 puzzle game (Candy Crush-style) built in Unity with C#. Features gem swapping, cascading matches, special gems (Striped, Wrapped, Color Bomb), combo effects, shaped boards (Diamond, Cross), themed levels, score tracking, star ratings, and a one-click Editor setup tool. Includes 20 levels with progressive difficulty.

## Demo

https://github.com/muhammadhuzafaiftikhar/matchThree/raw/main/setup-demo.mp4

> *See `setup-demo.mp4` in the repository root for a full setup walkthrough.*

---

## Table of Contents

- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [How to Set Up](#how-to-set-up)
- [Architecture Overview](#architecture-overview)
- [System Documentation](#system-documentation)
  - [Board System](#board-system)
  - [Gem System](#gem-system)
  - [Matching System](#matching-system)
  - [Special Gems System](#special-gems-system)
  - [State Machine](#state-machine)
  - [Scoring System](#scoring-system)
  - [Input System](#input-system)
  - [UI System](#ui-system)
  - [Audio System](#audio-system)
  - [Visual Effects System](#visual-effects-system)
  - [Level System](#level-system)
  - [Editor Tools](#editor-tools)
- [ScriptableObject Configuration](#scriptableobject-configuration)
- [How to Scale & Extend](#how-to-scale--extend)
- [Tech Stack](#tech-stack)

---

## Getting Started

### Prerequisites

- **Unity 6.3 LTS** (6000.3.9f1) or compatible version
- **TextMeshPro** package (included by default in Unity)
- **Input System** package (new Unity Input System)

### Quick Start

1. Clone this repository:
   ```bash
   git clone https://github.com/muhammadhuzafaiftikhar/matchThree.git
   ```
2. Open the project in Unity Hub
3. Go to **Tools > Match3 > Scene Setup** in the Unity menu bar
4. Click **Setup Scene** — this generates all ScriptableObjects, prefabs, sprites, and wires up all three scenes automatically
5. Open `Assets/Scenes/MainMenu.unity`
6. Press **Play**

> **Note:** If scenes already exist and you want to regenerate, delete the `Assets/ScriptableObjects/`, `Assets/Prefabs/`, `Assets/Scenes/`, and `Assets/GeneratedSprites/` folders first, then run Scene Setup again.

---

## Project Structure

```
Assets/
├── Editor/                          # Unity Editor tools
│   ├── Match3SceneSetup.cs          # One-click scene builder (Editor Window)
│   ├── Match3MenuItems.cs           # Menu registration (Tools > Match3)
│   ├── GemDefinitionEditor.cs       # Custom inspector for GemDefinition
│   └── LevelDataEditor.cs          # Custom inspector for LevelData
│
├── Scripts/
│   ├── Abstract/                    # Base classes
│   │   ├── BaseGem.cs              # Abstract gem with position, color, visuals
│   │   ├── BaseSpecialGem.cs       # Abstract special gem with activation
│   │   ├── BaseGameState.cs        # Abstract game state (Enter/Execute/Exit)
│   │   └── BaseUIPanel.cs          # Abstract UI panel (Show/Hide/Fade)
│   │
│   ├── Interfaces/                  # Contracts
│   │   ├── IMatchable.cs           # Gem can be part of a match
│   │   ├── ISwappable.cs           # Gem can be swapped
│   │   ├── IDestructible.cs        # Gem can be destroyed
│   │   ├── ISpecialActivatable.cs  # Special gem activation behavior
│   │   ├── IAnimatable.cs          # Supports move/scale/fade animations
│   │   ├── IInputReceiver.cs       # Receives player input events
│   │   └── IBoardOperation.cs      # Operations that modify the board
│   │
│   ├── Gems/                        # Gem implementations
│   │   ├── NormalGem.cs            # Standard matchable gem
│   │   ├── StripedGem.cs           # Clears entire row or column
│   │   ├── WrappedGem.cs           # Clears 3x3 area
│   │   └── ColorBombGem.cs         # Clears all gems of one color
│   │
│   ├── Board/                       # Board management
│   │   ├── Board.cs                # Grid array, coordinate conversion, gem access
│   │   ├── BoardInitializer.cs     # Fills board avoiding pre-matches
│   │   ├── BoardGravity.cs         # Column collapse + refill from top
│   │   └── BoardShuffler.cs        # Deadlock detection + Fisher-Yates shuffle
│   │
│   ├── Matching/                    # Match detection & resolution
│   │   ├── MatchDetector.cs        # Scan for horizontal/vertical runs, merge L/T
│   │   ├── MatchResult.cs          # Data: matched positions, shape, pivot, color
│   │   └── MatchResolver.cs        # Cascade engine: match→destroy→fall→refill→repeat
│   │
│   ├── SpecialGems/                 # Special gem logic
│   │   ├── SpecialGemFactory.cs    # Create specials from match shapes
│   │   ├── SpecialGemActivator.cs  # Activate special gem effects
│   │   └── SpecialGemComboResolver.cs # Two-special swap combo handling
│   │
│   ├── Input/                       # Player input
│   │   ├── TouchInputHandler.cs    # Mouse/touch: click detection, swipe direction
│   │   └── SwapCommand.cs          # Data: fromX, fromY, toX, toY
│   │
│   ├── StateMachine/                # Game flow control
│   │   ├── GameStateMachine.cs     # Manages current state and transitions
│   │   ├── GameStateIdle.cs        # Accepts input, runs hint timer
│   │   ├── GameStateSwapping.cs    # Animate swap, validate match or revert
│   │   ├── GameStateMatching.cs    # Destroy matches, create specials, score
│   │   ├── GameStateFalling.cs     # Gravity + refill animations
│   │   ├── GameStateChecking.cs    # Cascade check, win/loss, deadlock
│   │   ├── GameStateGameOver.cs    # Show game over UI
│   │   └── GameStateLevelComplete.cs # Show level complete UI
│   │
│   ├── Scoring/                     # Score & objectives
│   │   ├── ScoreTracker.cs         # Score tracking with cascade multiplier
│   │   ├── MoveTracker.cs          # Remaining moves tracking
│   │   └── ObjectiveChecker.cs     # Check target score, calculate stars
│   │
│   ├── UI/                          # User interface
│   │   ├── GameHUD.cs              # In-game: score, moves, target, progress bar
│   │   ├── GameOverPanel.cs        # Retry and menu buttons
│   │   ├── LevelCompletePanel.cs   # Stars, score, next level button
│   │   ├── MainMenuPanel.cs        # Play button
│   │   ├── LevelSelectPanel.cs     # Level grid with lock/unlock
│   │   └── FloatingScorePopup.cs   # World-space animated score text
│   │
│   ├── Visual/                      # Graphics & animation
│   │   ├── DefaultSpriteGenerator.cs # Procedural circle/striped/wrapped/bomb textures
│   │   ├── GemAnimator.cs          # Coroutine animations: move, scale, fade, punch
│   │   ├── MatchEffectPlayer.cs    # Particle bursts on gem destruction
│   │   ├── SpecialEffectPlayer.cs  # Row/col beam, area pulse, rainbow burst
│   │   ├── BoardBackground.cs      # Board backing + cell grid with themes
│   │   └── CameraFramer.cs         # Size orthographic camera to fit board
│   │
│   ├── Audio/                       # Sound
│   │   ├── AudioPlayer.cs          # Singleton: null-safe clip playback
│   │   └── GameAudioEvents.cs      # Subscribe to game events, trigger sounds
│   │
│   ├── Level/                       # Level management
│   │   ├── LevelLoader.cs          # Load LevelData, configure all systems
│   │   └── LevelProgressSaver.cs   # PlayerPrefs: unlocked levels, high scores, stars
│   │
│   ├── Utility/                     # Shared helpers
│   │   ├── Singleton.cs            # Generic Singleton<T> with DontDestroyOnLoad
│   │   ├── GridHelper.cs           # Coordinate math, adjacency, bounds checks
│   │   ├── AnimationHelper.cs      # Coroutine lerp helpers, easing functions
│   │   └── ObjectPooler.cs         # Generic object pool for gems & effects
│   │
│   └── GameBootstrapper.cs         # Entry point: scene flow, DontDestroyOnLoad
│
├── ScriptableObjects/
│   ├── Definitions/                 # 6x GemDefinition + 4x SpecialGemDefinition
│   ├── Config/                      # BoardConfig, GameConfig, AudioConfig
│   └── Levels/                      # Level_01 through Level_20
│
├── Prefabs/                         # Gem, FloatingScore, MatchParticle
├── Scenes/                          # MainMenu, LevelSelect, Game
└── GeneratedSprites/                # Auto-generated gem textures
```

**Total: ~70 C# scripts** (including Editor scripts)

---

## How to Set Up

### First-Time Setup

1. Open the project in Unity
2. If prompted, install the **Input System** package from Package Manager
3. When asked about input handling, select **"Both"** (old + new) or **"New"** only
4. Go to **Tools > Match3 > Scene Setup**
5. The Editor Window will appear with configuration options:
   - **Board Config** — grid size, cell size, active gem types
   - **Game Config** — animation speeds, scoring values, hint delay
   - **Audio Config** — sound clip references (all optional)
   - **Gem Sprites** — leave empty for auto-generated colored circles
   - **Checkboxes** — Create Default SOs, Generate Sprites, Setup All Scenes
6. Click **Setup Scene**
7. The tool will automatically:
   - Create all folder structure
   - Generate 6 GemDefinition assets (Red, Blue, Green, Yellow, Purple, Orange)
   - Generate 4 SpecialGemDefinition assets
   - Create BoardConfig, GameConfig, AudioConfig
   - Create 4 board configs (Classic 8x8, Diamond 9x9, Cross 9x9, Candy 7x7)
   - Create 20 LevelData assets with progressive difficulty
   - Generate procedural gem sprites (circles, striped, wrapped, bomb)
   - Build Gem, FloatingScore, and MatchParticle prefabs
   - Build all 3 scenes (MainMenu, LevelSelect, Game) with full hierarchy
   - Wire all Inspector references between components
   - Add scenes to Build Settings

### Running the Game

1. Open `Assets/Scenes/MainMenu.unity`
2. Press Play
3. Click **Play** → **Select a Level** → **Swap gems to match!**

### Using Custom Assets

- **Custom gem sprites**: Assign your sprites to the `GemDefinition` ScriptableObjects in `Assets/ScriptableObjects/Definitions/`. If left empty, procedural circles are used.
- **Custom audio**: Assign audio clips to `AudioConfig` in `Assets/ScriptableObjects/Config/`. The game runs silently if no clips are assigned.
- **Custom backgrounds**: Set sprites on `BoardConfig.backgroundSprite` or change theme colors.

---

## Architecture Overview

The game follows **OOP, SOLID, DRY, KISS** principles with a clean separation of concerns:

```
┌─────────────────────────────────────────────────────────┐
│                    GameBootstrapper                       │
│              (Scene flow, DontDestroyOnLoad)              │
└────────────────────────┬────────────────────────────────┘
                         │
                    ┌────▼────┐
                    │LevelLoader│ ← Initializes everything from LevelData SO
                    └────┬────┘
                         │
        ┌────────────────┼────────────────┐
        │                │                │
   ┌────▼────┐    ┌─────▼─────┐    ┌────▼────┐
   │  Board   │    │  State    │    │   UI    │
   │ System   │    │ Machine   │    │ System  │
   └────┬────┘    └─────┬─────┘    └────┬────┘
        │               │               │
   ┌────▼────┐    ┌─────▼─────┐    ┌────▼────┐
   │ Matching │    │  Scoring  │    │ Visual  │
   │ System   │    │  System   │    │ Effects │
   └─────────┘    └───────────┘    └─────────┘
```

### Design Patterns Used

| Pattern | Where | Purpose |
|---------|-------|---------|
| **Singleton** | `GameBootstrapper`, `AudioPlayer` | Global access, persist across scenes |
| **State Machine** | `GameStateMachine` + 7 states | Clean game flow management |
| **Factory** | `SpecialGemFactory` | Create special gems from match patterns |
| **Strategy** | `ISpecialActivatable` implementations | Different activation behaviors per gem type |
| **Observer** | Events on `ScoreTracker`, `MoveTracker`, `MatchResolver` | Decoupled communication |
| **Template Method** | `BaseGem.OnDestroyEffect()`, `BaseGameState.OnEnter()` | Shared behavior with custom hooks |
| **Object Pool** | `ObjectPooler` | Reuse gems and effects to reduce GC |
| **ScriptableObject Config** | All `*Config` and `*Definition` assets | Data-driven design, Inspector tuning |

---

## System Documentation

### Board System

**Files:** `Board.cs`, `BoardInitializer.cs`, `BoardGravity.cs`, `BoardShuffler.cs`

The board is a 2D grid (`BaseGem[width, height]`) with coordinate conversion between grid positions and world space.

- **`Board.cs`** — Owns the grid array. Provides `GetGem()`, `SetGem()`, `ClearGem()`, `SwapGems()`, `GridToWorld()`, `WorldToGrid()`. Tracks cell playability via `bool[,] _cellPlayable` for shaped boards.
- **`BoardInitializer.cs`** — Fills the board left-to-right, bottom-to-top, avoiding pre-matches by excluding colors that would form 3-in-a-row with already-placed gems. Skips non-playable cells on shaped boards.
- **`BoardGravity.cs`** — After matches are destroyed, collapses existing gems downward within each column (skipping non-playable cells), then refills empty spaces by spawning new gems from above with drop animations.
- **`BoardShuffler.cs`** — Detects deadlocks by trying every possible swap. If no valid move exists, performs a Fisher-Yates shuffle of gem colors and repeats until the board has valid moves without pre-existing matches.

**Shaped Boards:** `BoardConfig.cellMask` is a `bool[]` array flattened from a 2D grid. `Board.IsCellPlayable(x, y)` checks this mask. Preset shapes include `SetDiamondShape()` (Manhattan distance), `SetCrossShape()`, and `SetFullRectangle()`.

### Gem System

**Files:** `BaseGem.cs`, `NormalGem.cs`, `BaseSpecialGem.cs`, `StripedGem.cs`, `WrappedGem.cs`, `ColorBombGem.cs`

```
BaseGem (abstract)
├── NormalGem              — Standard gem, simple destruction
└── BaseSpecialGem (abstract)
    ├── StripedGem         — Clears entire row (horizontal) or column (vertical)
    ├── WrappedGem         — Clears 3x3 area around itself
    └── ColorBombGem       — Clears all gems of the target color
```

- Each gem stores its grid position (`GridX`, `GridY`), color (`GemColor`), and visual reference (`SpriteRenderer`)
- `Initialize(GemDefinition, x, y)` sets up the gem with its ScriptableObject data
- `BaseSpecialGem` adds `GetAffectedPositions(Board)` and `Activate(Board, onComplete)`
- All `GetAffectedPositions()` methods respect `IsCellPlayable()` for shaped boards

### Matching System

**Files:** `MatchDetector.cs`, `MatchResult.cs`, `MatchResolver.cs`

**Match Detection Algorithm:**
1. **Horizontal scan** — Per row, find consecutive same-color runs of 3+
2. **Vertical scan** — Per column, find consecutive same-color runs of 3+
3. **Merge overlapping** — If horizontal and vertical matches share a position with the same color, merge them into L/T shapes
4. **Classify shape** — `Line3`, `Line4`, `Line5`, `LShape`, `TShape`

**Cascade Loop (`MatchResolver`):**
```
while matches exist:
    cascade_level++
    → fire OnMatchesResolved event (for scoring)
    → create special gems from match shapes (4-match → Striped, L/T → Wrapped, 5-match → ColorBomb)
    → collect all positions to destroy (including special gem affected areas)
    → animate destruction
    → apply gravity (collapse columns + refill from top)
    → check for new matches
```

**`MatchResult`** stores: `List<Vector2Int> Positions`, `GemColor Color`, `MatchShape Shape`, `Vector2Int Pivot`, `bool IsHorizontal`. Supports `Overlaps()` and `Merge()` for combining matches.

### Special Gems System

**Files:** `SpecialGemFactory.cs`, `SpecialGemActivator.cs`, `SpecialGemComboResolver.cs`

**Creation Rules:**

| Match Pattern | Special Created | Direction |
|---|---|---|
| 3 in a row | None | — |
| 4 horizontal | Striped Vertical | Clears column |
| 4 vertical | Striped Horizontal | Clears row |
| L-shape / T-shape | Wrapped | Clears 3x3 |
| 5 in a row | Color Bomb | Clears all of one color |

**Combo Rules (swapping two specials together):**

| Combo | Effect |
|---|---|
| Striped + Striped | Cross: clears row AND column at intersection |
| Striped + Wrapped | Giant cross: 3 rows + 3 columns |
| Wrapped + Wrapped | 5x5 area destruction |
| Color Bomb + Colored Gem | All gems of that color are destroyed |
| Color Bomb + Color Bomb | Entire board cleared |

All combo effects respect shaped board boundaries (`IsCellPlayable`).

### State Machine

**Files:** `GameStateMachine.cs`, `GameStateIdle.cs`, `GameStateSwapping.cs`, `GameStateMatching.cs`, `GameStateFalling.cs`, `GameStateChecking.cs`, `GameStateGameOver.cs`, `GameStateLevelComplete.cs`

```
                    ┌──────────┐
                    │   Idle   │ ← Accepts input, shows hints after timeout
                    └────┬─────┘
                         │ (player swaps two gems)
                    ┌────▼─────┐
                    │ Swapping │ ← Animates swap, checks for match
                    └────┬─────┘
                    ┌────┴────┐
               match found?   no match
                    │         │
              ┌─────▼──┐   revert swap
              │Matching │   → back to Idle
              └────┬───┘
                   │ (destroy gems, create specials)
              ┌────▼───┐
              │Falling  │ ← Gravity collapse + refill
              └────┬───┘
                   │
              ┌────▼────┐
              │Checking  │ ← Check cascades, win/loss, deadlock
              └────┬────┘
         ┌─────────┼──────────┐
    more matches   │    no moves left
         │         │          │
    → Matching  objective  ┌──▼───────┐
    (cascade)    met?      │Game Over  │
                   │       └──────────┘
            ┌──────▼────────┐
            │Level Complete  │
            └───────────────┘
```

Each state extends `BaseGameState` with `OnEnter()`, `OnExecute()`, `OnExit()` methods.

### Scoring System

**Files:** `ScoreTracker.cs`, `MoveTracker.cs`, `ObjectiveChecker.cs`

- **`ScoreTracker`** — Tracks total score. Applies cascade multiplier (configurable, default 1.5x) for each consecutive cascade level. Fires `OnScoreChanged` event.
- **`MoveTracker`** — Counts down from `totalMoves`. Fires `OnMovesChanged` event. `UseMove()` decrements.
- **`ObjectiveChecker`** — Checks if `currentScore >= targetScore`. Calculates star rating (1-3) based on score thresholds defined in `LevelData`.

### Input System

**Files:** `TouchInputHandler.cs`, `SwapCommand.cs`

Uses Unity's **new Input System** (`UnityEngine.InputSystem`):
- `Mouse.current` for desktop
- `Touchscreen.current` for mobile
- Detects pointer down → drag → release
- Calculates swipe direction (up/down/left/right) from drag delta
- Validates both source and target cells are playable (for shaped boards)
- Fires `OnSwapRequested(SwapCommand)` event

### UI System

**Files:** `BaseUIPanel.cs`, `GameHUD.cs`, `GameOverPanel.cs`, `LevelCompletePanel.cs`, `MainMenuPanel.cs`, `LevelSelectPanel.cs`, `FloatingScorePopup.cs`

All panels extend `BaseUIPanel`:
- `Show()` / `Hide()` — Animated fade via `CanvasGroup`
- `ShowImmediate()` / `HideImmediate()` — Instant visibility
- `EnsureReferences()` — Lazy initialization (handles panels that start disabled)

**Navigation flow:**
```
MainMenu (Play button)
    → LevelSelect (level grid, back button)
        → Game (HUD, GameOver panel, LevelComplete panel)
            → retry/next → Game
            → menu → MainMenu
```

Navigation is handled by `GameBootstrapper.Instance` singleton methods: `GoToMainMenu()`, `GoToLevelSelect()`, `GoToGame(levelNumber)`, `RetryCurrentLevel()`, `NextLevel()`.

### Audio System

**Files:** `AudioPlayer.cs`, `GameAudioEvents.cs`

- **`AudioPlayer`** — Singleton with `PlaySound(AudioClip)`. All clip references are nullable — the game runs silently if no audio is assigned.
- **`GameAudioEvents`** — Subscribes to game events (`OnMatchesResolved`, `OnSwap`, etc.) and triggers appropriate sounds from `AudioConfig`.
- **`AudioConfig`** ScriptableObject holds all clip references: swap, match, cascade, special activation, button click, game over, level complete.

### Visual Effects System

**Files:** `DefaultSpriteGenerator.cs`, `GemAnimator.cs`, `MatchEffectPlayer.cs`, `SpecialEffectPlayer.cs`, `BoardBackground.cs`, `CameraFramer.cs`

- **`DefaultSpriteGenerator`** — Static methods to procedurally generate:
  - Circular gem sprites (one per color)
  - Striped gem sprites (horizontal/vertical lines)
  - Wrapped gem sprites (diamond overlay)
  - Color bomb sprites (rainbow gradient)
- **`GemAnimator`** — Coroutine-based animations: `AnimateSwap`, `AnimateDestroy`, `AnimateFall`, `AnimateSpawnDrop`, `AnimateHint`
- **`BoardBackground`** — Creates a checkerboard grid of cell tiles using theme colors. Supports 6 themes: Classic, Forest, Ocean, Candy, Night, Desert. Only renders playable cells.
- **`CameraFramer`** — Sizes the orthographic camera to fit the board with padding, leaving room for the HUD at the top.

### Level System

**Files:** `LevelLoader.cs`, `LevelProgressSaver.cs`, `LevelData.cs`

- **`LevelLoader`** — The central initializer. When `LoadLevel(LevelData)` is called, it:
  1. Initializes the Board with the level's `BoardConfig`
  2. Sets up all gameplay systems (matching, gravity, specials, scoring)
  3. Configures animations from `GameConfig`
  4. Creates the board background
  5. Frames the camera
  6. Initializes the state machine
  7. Wires UI events (game over, level complete)
  8. Fills the board with gems
  9. Starts the game
- **`LevelProgressSaver`** — Uses `PlayerPrefs` to persist: unlocked level number, high score per level, star rating per level.

### Editor Tools

**Files:** `Match3SceneSetup.cs`, `Match3MenuItems.cs`, `GemDefinitionEditor.cs`, `LevelDataEditor.cs`

- **`Match3SceneSetup`** — Editor Window accessible via **Tools > Match3 > Scene Setup**. One click generates the entire project: folders, ScriptableObjects, sprites, prefabs, scene hierarchies, and wires all references. Creates 4 different board configurations with unique shapes and themes.
- **`GemDefinitionEditor`** — Custom inspector showing a preview of the gem sprite and color.
- **`LevelDataEditor`** — Custom inspector with level preview and validation.

---

## ScriptableObject Configuration

All game tuning is done through ScriptableObjects in the Inspector — no code changes needed for balancing:

### GemDefinition
| Field | Type | Description |
|---|---|---|
| `gemColor` | `GemColor` enum | Unique color identifier (Red, Blue, Green, Yellow, Purple, Orange) |
| `gemSprite` | `Sprite` | Visual sprite (leave empty for auto-generated) |
| `defaultColor` | `Color32` | Fallback color for procedural sprite |
| `matchSound` | `AudioClip` | Sound on match (optional) |

### BoardConfig
| Field | Type | Description |
|---|---|---|
| `width` | `int` (5-12) | Grid width |
| `height` | `int` (5-12) | Grid height |
| `cellSize` | `float` (0.5-2) | World-space size of each cell |
| `activeGems` | `GemDefinition[]` | Which gem colors appear on this board |
| `cellMask` | `bool[]` | Shaped board mask (null = all playable) |
| `theme` | `BoardTheme` | Visual theme (Classic, Forest, Ocean, Candy, Night, Desert) |
| `cellColorA/B` | `Color` | Checkerboard cell colors |

### GameConfig
| Field | Type | Description |
|---|---|---|
| `baseGemScore` | `int` | Points per gem destroyed (default: 50) |
| `cascadeMultiplier` | `float` | Score multiplier per cascade level (default: 1.5x) |
| `swapDuration` | `float` | Swap animation time in seconds |
| `destroyDuration` | `float` | Destruction animation time |
| `fallDurationPerCell` | `float` | Fall speed per cell distance |
| `hintDelay` | `float` | Seconds before hint appears |

### LevelData
| Field | Type | Description |
|---|---|---|
| `levelNumber` | `int` | Level identifier |
| `boardConfig` | `BoardConfig` | Which board configuration to use |
| `totalMoves` | `int` | Maximum moves allowed |
| `targetScore` | `int` | Score needed to complete level |
| `oneStarScore` | `int` | Threshold for 1 star |
| `twoStarScore` | `int` | Threshold for 2 stars |
| `threeStarScore` | `int` | Threshold for 3 stars |

---

## How to Scale & Extend

### Adding a New Gem Color

1. Add to the `GemColor` enum in `Scripts/ScriptableObjects/GemDefinition.cs`
2. Create a new `GemDefinition` ScriptableObject asset
3. Add it to the `activeGems` array in your `BoardConfig`

### Adding a New Special Gem Type

1. Add to the `SpecialGemType` enum
2. Create a new class extending `BaseSpecialGem`:
   ```csharp
   public class MySpecialGem : BaseSpecialGem
   {
       public override SpecialGemType SpecialType => SpecialGemType.MyType;

       public override List<Vector2Int> GetAffectedPositions(Board.Board board)
       {
           // Define which cells this gem affects
       }

       public override void Activate(Board.Board board, Action onComplete)
       {
           // Play activation animation, then call onComplete
       }
   }
   ```
3. Add creation logic in `SpecialGemFactory.DetermineSpecialType()`
4. Add combo rules in `SpecialGemComboResolver.GetComboAffectedPositions()`

### Adding a New Board Shape

1. Add a method to `BoardConfig`:
   ```csharp
   public void SetHeartShape()
   {
       cellMask = new bool[width * height];
       // Define your shape by setting cellMask[y * width + x] = true
   }
   ```
2. Call it when creating board configs in `Match3SceneSetup.cs` or at runtime

### Adding a New Board Theme

1. Add to the `BoardTheme` enum in `BoardConfig.cs`
2. Add a case in `BoardConfig.GetThemeColors()`:
   ```csharp
   case BoardTheme.Lava:
       return new[] { new Color(0.4f, 0.1f, 0.0f), new Color(0.3f, 0.08f, 0.0f), new Color(0.15f, 0.05f, 0.0f) };
   ```

### Adding a New Game State

1. Create a class extending `BaseGameState`:
   ```csharp
   public class GameStatePowerUp : BaseGameState
   {
       protected override void OnEnter() { /* Setup */ }
       protected override void OnExecute() { /* Per-frame logic */ }
       protected override void OnExit() { /* Cleanup */ }
   }
   ```
2. Register it in `GameStateMachine.Initialize()`
3. Add transitions from other states

### Adding New Objectives

Currently the game uses score-based objectives. To add new types:
1. Create an enum `ObjectiveType { Score, CollectColor, ClearBlockers, ... }`
2. Extend `ObjectiveChecker` to handle different objective types
3. Add objective fields to `LevelData`
4. Update `GameHUD` to display the new objective

### Adding Blockers/Obstacles (Ice, Chains, etc.)

1. Create a `BlockerType` enum and a `BaseBlocker` MonoBehaviour
2. Add a `Blocker[,]` grid to `Board.cs` alongside the gem grid
3. Modify `MatchResolver` to damage/destroy blockers when adjacent gems match
4. Add blocker placement data to `LevelData`

### Adding Power-Ups (Hammer, Shuffle, etc.)

1. Create a `PowerUp` base class with `Activate(Board)` method
2. Add power-up buttons to `GameHUD`
3. Create a `GameStatePowerUp` state for activation animations
4. Manage power-up inventory in `LevelProgressSaver`

### Multiplayer / Online Features

1. Replace `PlayerPrefs` saving with a backend service
2. Add leaderboard UI panel
3. Implement daily challenges via `LevelData` assets loaded from server

---

## Tech Stack

| Technology | Usage |
|---|---|
| **Unity 6.3 LTS** | Game engine |
| **C# 9** | Programming language |
| **New Input System** | Touch & mouse handling |
| **TextMeshPro** | UI text rendering |
| **ScriptableObjects** | Data-driven configuration |
| **Coroutines** | Animation & async game flow |
| **PlayerPrefs** | Local progress persistence |

---

## License

MIT License — feel free to use, modify, and distribute.
