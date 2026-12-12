# Grimm Race

A 2D platformer built with MonoGame and a coding agent. You play Little Red, running through an endless storybook forest, collecting bread rolls while a wolf hunts along the ground.

## How to play

**Goal:** collect **50 bread rolls** to win.

**You lose** if your health reaches 0:

- Your health drains slowly all the time (0.5 per second).
- Touching the wolf costs 10 health. You are then invulnerable for 1 second.

| Key | Action |
|---|---|
| Left / Right arrows | Move |
| Space | Jump |
| R | Restart (on the Game Over or Victory screen) |
| Esc | Quit |

You can toggle fullscreen
**Tip:** the wolf stays on the ground, so the branches are safe places.

## Packaged build (Apple Silicon Mac)

Unzip, open Terminal in the Build folder, then run:

    xattr -cr .
    chmod +x "Grimm Race"
    ./"Grimm Race"

## How to run (Mac)

Requirements: macOS and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```
git clone [REPOSITORY URL]
cd [FOLDER NAME]
dotnet build -warnaserror
dotnet test
dotnet run --project Platforms/DesktopVK
```

Run all commands from the folder that contains `GrimmRace.sln`. Build the whole solution before running the game. The first build is slow because it downloads packages and builds the content pipeline.

## Starting point

**Class mechanics, my theme.** I started from the class MonoGame starter and class prompts (player, platforms, patrolling guard), with my own characters, setting and art style.


## Agent-built system: the wolf

**Agent type: reflex agent.** The wolf picks its action from simple rules on Little Red's current horizontal distance, with no planning and no model of the world.

| Condition | Action |
|---|---|
| Within the arrive distance | Stand still |
| Within sight range | Face Little Red and run at 300 px/s, slower than she does (352 px/s) |
| Farther than sight range | Face Little Red and catch up at 420 px/s |

It cannot go left of the first platform. Code: `Source/Wolf.cs`. Numbers: `Source/Tuning.cs`.

### A test that can fail

Tests are in `Tests/` (wolf tests in `Tests/WolfTests.cs`).

To see one fail:

1. In `Source/Tuning.cs`, change `ChaseSpeed` from `300f` to `0f`.
2. Run `dotnet test`. `Chases_Player_Within_SightRange_And_Stops_At_ArriveDistance()` fails.
3. Restore the value and run the tests again. They pass.

## Project layout

| Path | Contents |
|---|---|
| `Source/Game1.cs` | Game loop, camera, coins, win and lose states, drawing |
| `Source/Player.cs` | Movement, jumping, collision, health |
| `Source/Wolf.cs` | Wolf behaviour |
| `Source/Platform.cs` | Platforms and random level generation |
| `Source/Coin.cs` | Collectible bread rolls |
| `Source/HealthBarSmoother.cs` | Smooth health bar animation |
| `Source/Tuning.cs` | Game numbers |
| `Tests/` | xUnit tests |
| `Content/Assets/` | Images and font (registered in `Content/Builder/Builder.cs`) |
| `AGENTS.md` | Instructions for the coding agent |

## Art

The game images were generated with Gemini Nano Banana: background, Little Red, wolf, branch platform and bread roll. 

## Prompt Logs
Prompts and decisions are in `Image_log.pdf`. Coding prompts are in `Vibe_coding_log.pdf`.

## Placeholders and known limits

- **UI is placeholder:** the health bar is two flat rectangles, and the coin counter uses a basic font.
- **Game Over and Victory screens are placeholders:** plain text on the background.
- **No start screen or main menu:** the game starts straight away.
- No character animation. Little Red and the wolf are single still images, flipped to face left or right.
- No sound or music.
- One endless level with no difficulty progression.