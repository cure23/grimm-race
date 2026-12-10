namespace GrimmRace;

public class Platform
{
    public const int Width = Tuning.PlatformWidth;
    public const int Height = Tuning.PlatformHeight;

    private static readonly Platform[] _all =
    {
        new Platform(480f, 540f),
        new Platform(832f, 435f),
        new Platform(1184f, 540f),
    };

    public static Platform[] All => _all;

    public float X { get; }
    public float Y { get; }

    // Collision uses a hitbox inset from the top of the draw rectangle.
    public float Top => Y + Tuning.PlatformHitboxTopOffset;
    public float Bottom => Y + Tuning.PlatformHitboxTopOffset + Tuning.PlatformHitboxHeight;
    public float Left => X;
    public float Right => X + Width;

    public Platform(float x, float y)
    {
        X = x;
        Y = y;
    }

    public bool Overlaps(float x, float y, float width, float height)
    {
        return x + width > Left
            && x < Right
            && y + height > Top
            && y < Bottom;
    }
}