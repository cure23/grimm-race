using Microsoft.Xna.Framework;

namespace GrimmRace;

// A wolf that patrols the top edge of walkArea, feet on that edge.
// x is its centre, y is its feet.
public class Wolf
{
    private readonly Rectangle _walkArea;
    private float _x;
    private int _facing = 1;

    public Wolf(Rectangle walkArea)
    {
        _walkArea = walkArea;

        // Start at the left end so Bounds fits inside the area, facing right.
        _x = walkArea.Left + Tuning.WolfWidth / 2f;
    }

    public Vector2 Position => new(_x, Tuning.FloorY );

    public int Facing => _facing;

    public Rectangle Bounds => new(
        (int)(_x - Tuning.WolfWidth / 2f),
        (int)(Tuning.FloorY - Tuning.WolfHeight),
        Tuning.WolfWidth,
        Tuning.WolfHeight);

    public void Update(float dt)
    {
        _x += _facing * Tuning.PatrolSpeed * dt;

        // Clamp to the area so Bounds never leaves it; flip at either end.
        float minX = _walkArea.Left + Tuning.WolfWidth / 2f;
        float maxX = _walkArea.Right - Tuning.WolfWidth / 2f;

        if (_x < minX)
        {
            _x = minX;
            _facing = 1;
        }
        else if (_x > maxX)
        {
            _x = maxX;
            _facing = -1;
        }
    }
}