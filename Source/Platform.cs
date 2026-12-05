namespace GrimmRace;

public class Platform
{
    public const int Width = 128;
    public const int Height = 16;

    private static readonly Platform[] _all =
    {
        new Platform(300f, 360f),
        new Platform(520f, 290f),
        new Platform(740f, 360f),
    };

    public static Platform[] All => _all;

    public float X { get; }
    public float Y { get; }

    public float Top => Y;
    public float Bottom => Y + Height;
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