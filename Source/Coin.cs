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
}
