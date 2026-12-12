namespace GrimmRace;

// All game numbers live here. Units: pixels and seconds. Y points down.
// With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 144 px.
public static class Tuning
{
    public const float MoveSpeed = 352f;   // pixels per second
    public const float Gravity = 2700f;    // pixels per second, per second
    public const float JumpSpeed = 882f;   // pixels per second, upwards
    public const float FloorY = 660f;      // pixels from the top of the screen

    // Internal (base) resolution used for all game logic and drawing.
    // The window/fullscreen size can differ; the game is letterboxed to keep
    // this aspect ratio and avoid stretching assets.
    public const int BaseWidth = 1280;     // pixels
    public const int BaseHeight = 720;     // pixels
    public const float SightRange = 352f;  // pixels
    public const float ChaseSpeed = 300f;  // pixels per second, slower than MoveSpeed 352
    public const float CatchUpSpeed = 420f;// pixels per second, faster than MoveSpeed 352
    public const float ArriveDistance = 19f;// pixels
    public const int PlayerWidth = 51;      // pixels
    public const int PlayerHeight = 102;    // pixels

    public const int WolfWidth = 99;        // pixels
    public const int WolfHeight = 72;       // pixels

    public const int CoinWidth = 26;        // pixels
    public const int CoinHeight = 18;       // pixels

    public const int PlatformWidth = 205;   // pixels
    public const int PlatformHeight = 62;   // pixels
    public const int PlatformHitboxTopOffset = 15; // pixels from top of draw rect
    public const int PlatformHitboxHeight = 20;    // pixels

    public const float MaxHealth = 100f;   // health points
    public const float HitDamage = 10f;    // health points lost when the wolf catches her
    public const float InvulnerableTime = 1f; // seconds she is invulnerable after a hit
    public const float DrainPerSecond = 0.5f; // health points lost per second

    public const float BarSmoothing = 8f;     // health bar ease rate, per second

    // Camera: once the player's screen position passes this threshold (the
    // rightmost third of the base-resolution width), the camera starts
    // following horizontally. Units: base-resolution pixels.
    public const float CameraDeadzoneRight = BaseWidth * 2f / 3f;

    // Infinite platform generation. All sizes in pixels, Y points down.
    // Generated platforms sit on up to three vertical tiers. The player's jump
    // peak is JumpSpeed^2 / (2 * Gravity) = 144 px (see comment at top), so any
    // upward step below that height is reachable with a single jump.
    public const float MinPlatformGapX = 1.5f * PlayerWidth;      // 76.5 px, at least 1.5 player widths
    public const float MaxPlatformGapX = 3f * PlatformWidth;      // 615 px, at most 3 platform widths
    public const float MaxPlatformStepUp = 100f;                  // max upward step, below the 144 px jump peak

    public const float PlatformTopMinY = BaseHeight / 3f;        // 240 px draw-Y, no platform in top third of screen
    public const float PlatformTopMaxY = 540f;                   // 540 px draw-Y, near floor level (matches seed platforms)

    public const int PlatformTierCount = 3;                       // max number of vertical tiers

    public const float GenerationLookaheadX = BaseWidth;          // spawn two screens ahead

    // Randomly generated collectible coins. All sizes in pixels, Y points down.
    // Coins sit one coin-height above the surface they are placed on.
    public const float CoinSpawnChancePerPlatform = 0.7f;          // chance a platform gets a coin
    public const float CoinGroundChance = 0.5f;                    // chance per ground coin attempt
    public const float CoinGroundMinStepX = 120f;                  // min X step between ground coin attempts
    public const float CoinGroundMaxStepX = 300f;                  // max X step between ground coin attempts
    public const float CoinGenerationLookaheadX = BaseWidth;       // spawn one screen ahead of camera
    public const int CoinPlacementAttempts = 10;                   // max random X tries per platform
    public const float CoinMinSpacingX = 2f * CoinWidth;           // centre-to-centre spacing (one coin-width edge gap)
    public const int CoinCounterFontSize = 32;                     // on-screen counter font size, pixels

    public const int VictoryCoinCount = 50;                        // coins Little Red must collect to win

    public const float DespawnMarginX = BaseWidth;                // remove platforms two screens behind

    public const float GroundRunChance = 0.1f;                    // 10% chance to skip platforms and force a ground run
    public const float GroundRunMinLengthX = 800f;                // minimum length of a ground-only section
    public const float GroundRunMaxLengthX = 1200f;               // maximum length of a ground-only section
    public const float TierChangeChance = 0.3f;                   // chance to move up/down one tier per spawn

    // Draw-Y of the first platform after a ground-only section. With the
    // 15 px hitbox offset the solid top is 555, i.e. FloorY - Top = 105 px,
    // which is below the 144 px jump peak, so it is reachable with one jump.
    public const float PostGroundRunTop = 540f;

}
