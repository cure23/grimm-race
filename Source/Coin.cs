using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GrimmRace;

// A coin the player can pick up.
public class Coin
{
    public bool IsPickedUp { get; private set; }

    public Vector2 Position { get; }

    public Rectangle Bounds => new(
        (int)Position.X,
        (int)Position.Y,
        Tuning.CoinWidth,
        Tuning.CoinHeight);

    public Coin(Vector2 position)
    {
        Position = position;
    }

    public void PickUp()
    {
        IsPickedUp = true;
    }

    // True when a coin centred at `x` would sit closer than one coin width
    // (edge gap) to any already-placed coin. Used so coins never overlap.
    public static bool IsTooCloseTo(float x, IEnumerable<Coin> existing)
    {
        foreach (var other in existing)
        {
            if (MathF.Abs(x - other.Position.X) < Tuning.CoinMinSpacingX)
            {
                return true;
            }
        }
        return false;
    }
}
