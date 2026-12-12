using Microsoft.Xna.Framework;

namespace GrimmRace;

// A wolf that starts at minX and follows Little Red across the infinite level.
// x is its centre, y is its feet. Clamped to minX on the left, unbounded on the right.
public class Wolf
{
    private readonly float _minX;
    private float _x;
    private int _facing = 1;

    public Wolf(float startX, float minX)
    {
        _minX = minX;

        // Start so Bounds fits inside the area, facing right.
        _x = startX;
    }

    public Vector2 Position => new(_x, Tuning.FloorY);

    public int Facing => _facing;

    public Rectangle Bounds => new(
        (int)(_x - Tuning.WolfWidth / 2f),
        (int)(Tuning.FloorY - Tuning.WolfHeight),
        Tuning.WolfWidth,
        Tuning.WolfHeight);

    // Return the wolf to its start position so it cannot catch Little Red
    // again the moment she respawns.
    public void Reset()
    {
        _x = _minX + Tuning.WolfWidth / 2f;
        _facing = 1;
    }

    public void Update(float dt, Vector2 playerFeet)
    {
        float dx = playerFeet.X - _x;
        float distance = dx < 0f ? -dx : dx;

        bool chasing = distance < Tuning.SightRange && distance >= Tuning.ArriveDistance;

        if (chasing)
        {
            // Face Little Red and walk toward her at MoveSpeed (matching Little Red's speed),
            // so the wolf keeps a consistent following distance instead of falling behind.
            _facing = dx > 0f ? 1 : -1;
            _x += _facing * Tuning.MoveSpeed * dt;
        }
        else if (distance >= Tuning.ArriveDistance)
        {
            // Patrol as before.
            _x += _facing * Tuning.PatrolSpeed * dt;
        }
        // Otherwise: within ArriveDistance — stand still and keep facing.

        // Clamp to the left boundary so the wolf never leaves the level.
        // There is no right boundary — the walk area extends infinitely to the right.
        float minX = _minX + Tuning.WolfWidth / 2f;

        if (_x < minX)
        {
            _x = minX;
            if (!chasing) _facing = 1;
        }
    }
}
