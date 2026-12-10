namespace GrimmRace;

// All game numbers live here. Units: pixels and seconds. Y points down.
// With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 96 px.
public static class Tuning
{
    public const float MoveSpeed = 220f;   // pixels per second
    public const float Gravity = 1800f;    // pixels per second, per second
    public const float JumpSpeed = 588f;   // pixels per second, upwards
    public const float FloorY = 440f;      // pixels from the top of the screen
    public const float PatrolSpeed = 60f;  // pixels per second
    public const float SightRange = 220f;  // pixels
    public const float ChaseSpeed = 110f;  // pixels per second
    public const float ArriveDistance = 12f;// pixels
    public const int WolfWidth = 48;       // pixels
    public const int WolfHeight = 48;      // pixels

    public const int CoinWidth = 300;       // pixels
    public const int CoinHeight = 16;      // pixels

    public const float MaxHealth = 100f;   // health points
    public const float HitDamage = 10f;    // health points lost when the wolf catches her
    public const float InvulnerableTime = 1f; // seconds she is invulnerable after a hit
    public const float DrainPerSecond = 0.5f; // health points lost per second

    public const float BarSmoothing = 8f;     // health bar ease rate, per second

}
