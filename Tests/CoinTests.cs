using Microsoft.Xna.Framework;
using Xunit;

namespace GrimmRace.Tests;

// Drives the real Coin to check its bounds and pickup behaviour.
public class CoinTests
{
    [Fact]
    public void Bounds_Match_Position_And_Coin_Size()
    {
        var coin = new Coin(new Vector2(100f, 200f));

        Assert.Equal(new Rectangle(100, 200, Tuning.CoinWidth, Tuning.CoinHeight), coin.Bounds);
    }

    [Fact]
    public void PickUp_Marks_Coin_As_Picked_Up()
    {
        var coin = new Coin(new Vector2(100f, 200f));

        Assert.False(coin.IsPickedUp);

        coin.PickUp();

        Assert.True(coin.IsPickedUp);
    }

    [Fact]
    public void Coin_Overlapping_Player_Is_Pickup_Candidate()
    {
        // Coin sits at the centre of Little Red on the floor.
        var coin = new Coin(new Vector2(Player.Width / 2f, Tuning.FloorY - Player.Height));

        var playerBounds = new Rectangle(
            0,
            (int)(Tuning.FloorY - Player.Height),
            Player.Width,
            Player.Height);

        Assert.True(playerBounds.Intersects(coin.Bounds));
    }

    [Fact]
    public void Coin_Far_Away_Does_Not_Overlap_Player()
    {
        var coin = new Coin(new Vector2(9000f, Tuning.FloorY - Player.Height));

        var playerBounds = new Rectangle(
            0,
            (int)(Tuning.FloorY - Player.Height),
            Player.Width,
            Player.Height);

        Assert.False(playerBounds.Intersects(coin.Bounds));
    }
}
