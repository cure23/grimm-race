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
    public const float PatrolSpeed = 96f;  // pixels per second
    public const float SightRange = 352f;  // pixels
    public const float ChaseSpeed = 176f;  // pixels per second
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

}
