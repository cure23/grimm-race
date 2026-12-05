using Microsoft.Xna.Framework;

namespace GrimmRace;

// A wolf that patrols the top edge of walkArea, feet on FloorY.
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
        _x = _walkArea.Left + Tuning.WolfWidth / 2f;
        _facing = 1;
    }

    public void Update(float dt, Vector2 playerFeet)
    {
        float dx = playerFeet.X - _x;
        float distance = dx < 0f ? -dx : dx;

        bool chasing = distance < Tuning.SightRange && distance >= Tuning.ArriveDistance;

        if (chasing)
        {
            // Face Little Red and walk toward her at ChaseSpeed.
            _facing = dx > 0f ? 1 : -1;
            _x += _facing * Tuning.ChaseSpeed * dt;
        }
        else if (distance >= Tuning.ArriveDistance)
        {
            // Patrol as before.
            _x += _facing * Tuning.PatrolSpeed * dt;
        }
        // Otherwise: within ArriveDistance — stand still and keep facing.

        // Clamp to the walk area so the wolf never leaves it.
        // Only flip facing when patrolling (turning around at an end),
        // not when chasing (the clamp holds the wolf at the strip end).
        float minX = _walkArea.Left + Tuning.WolfWidth / 2f;
        float maxX = _walkArea.Right - Tuning.WolfWidth / 2f;

        if (_x < minX)
        {
            _x = minX;
            if (!chasing) _facing = 1;
        }
        else if (_x > maxX)
        {
            _x = maxX;
            if (!chasing) _facing = -1;
        }
    }
}
