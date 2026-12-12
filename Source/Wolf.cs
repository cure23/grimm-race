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

        if (distance >= Tuning.ArriveDistance)
        {
            // Always face Little Red and run toward her, so she can never leave it behind.
            _facing = dx > 0f ? 1 : -1;

            // Up close she can outrun it: within SightRange run at ChaseSpeed
            // (slower than Little Red's MoveSpeed). Farther away run at
            // CatchUpSpeed (faster than MoveSpeed) so it keeps closing in.
            float speed = distance < Tuning.SightRange ? Tuning.ChaseSpeed : Tuning.CatchUpSpeed;
            _x += _facing * speed * dt;
        }
        // Otherwise: within ArriveDistance — stand still and keep facing.

        // Clamp to the left boundary so the wolf never leaves the level.
        // There is no right boundary — the walk area extends infinitely to the right.
        float minX = _minX + Tuning.WolfWidth / 2f;

        if (_x < minX) _x = minX;
    }
}
