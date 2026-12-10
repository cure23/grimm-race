using Xunit;

namespace GrimmRace.Tests;

// Drives the real Player for 90 frames of 1/60 s and checks the jump peak
// against Tuning. Fails if JumpSpeed (or Gravity) is wrong.
public class PlayerTests
{
    [Fact]
    public void Jump_Peaks_Around_96_Pixels()
    {
        var player = new Player();

        player.Jump();

        float startY = player.Position.Y;
        float highestY = startY; // Y points down: smaller Y is higher

        for (int i = 0; i < 90; i++)
        {
            player.Update(1f / 60f);

            if (player.Position.Y < highestY)
            {
                highestY = player.Position.Y;
            }
        }

        float peakRise = startY - highestY;

        // Analytic peak = JumpSpeed^2 / (2 * Gravity) = 882^2 / (2 * 2700) = 144 px.
        Assert.InRange(peakRise, 128f, 148f);
    }

    [Fact]
    public void Lands_On_Platform_When_Falling_Onto_It()
    {
        var player = new Player();
        var platform = Platform.All[0]; // (300, 360), 128 x 16

        // Move onto the floor to the left of platform 1. The player stays clear of
        // platform 1 horizontally (right edge 279 < 300) while on the floor.
        for (int i = 0; i < 40; i++)
        {
            player.Move(1f, 1f / 60f);
        }

        player.Jump();

        // Rise to the peak without moving horizontally. At the peak (Y ~ 296) the
        // player is above platform 1 (feet 344 < top 360) and still clear of it
        // horizontally, so there is no head bump on the way up.
        for (int i = 0; i < 22 && !player.IsOnGround; i++)
        {
            player.Update(1f / 60f);
        }

        // Falling now: move right over platform 1 and land on top of it.
        for (int i = 0; i < 120 && !player.IsOnGround; i++)
        {
            player.Update(1f / 60f);
            player.Move(1f, 1f / 60f);
        }

        Assert.True(player.IsOnGround);
        Assert.Equal(platform.Top - Player.Height, player.Position.Y);
    }

    [Fact]
    public void Does_Not_Pass_Through_Platform_When_Jumping_Up_Into_It()
    {
        var player = new Player();
        var platform = Platform.All[1]; // (520, 290), 128 x 16

        // Move onto the floor beneath platform 2's horizontal span.
        for (int i = 0; i < 130; i++)
        {
            player.Move(1f, 1f / 60f);
        }

        player.Jump();

        float lowestY = player.Position.Y;

        for (int i = 0; i < 120; i++)
        {
            player.Update(1f / 60f);

            if (player.Position.Y < lowestY)
            {
                lowestY = player.Position.Y;
            }

            if (player.IsOnGround)
            {
                break;
            }
        }

        // The player may touch the platform's underside but never rise above it.
        Assert.True(lowestY >= platform.Bottom);
    }

    [Fact]
    public void New_Player_Has_Max_Health()
    {
        var player = new Player();

        Assert.Equal(Tuning.MaxHealth, player.Health);
    }

    [Fact]
    public void First_TakeHit_Lowers_Health_And_Sets_Invulnerable()
    {
        var player = new Player();

        player.TakeHit();

        Assert.Equal(90f, player.Health, 0.01);
        Assert.True(player.IsInvulnerable);
    }

    [Fact]
    public void Second_TakeHit_Straight_Away_Does_Nothing()
    {
        var player = new Player();

        player.TakeHit();
        player.TakeHit();

        Assert.Equal(90f, player.Health, 0.01);
        Assert.True(player.IsInvulnerable);
    }

    [Fact]
    public void TakeHit_Works_Again_After_Invulnerable_Expires()
    {
        var player = new Player();

        player.TakeHit(); // 100 -> 90

        // Wait past the invulnerability window. Drain also runs during this time.
        player.Update(Tuning.InvulnerableTime + 0.1f);

        player.TakeHit();

        // 100 - 10 - 0.55 - 10 = 79.45
        Assert.Equal(79.45f, player.Health, 0.01);
        Assert.True(player.IsInvulnerable);
    }

    [Fact]
    public void Update_Lowers_Health_By_Drain_Per_Second()
    {
        var player = new Player();

        player.Update(1f);

        Assert.Equal(Tuning.MaxHealth - Tuning.DrainPerSecond, player.Health, 0.01);
    }

    [Fact]
    public void Repeated_TakeHit_With_Invulnerability_Ends_At_Respawn()
    {
        var player = new Player();
        var start = player.Position;

        int iterations = 0;
        while (iterations++ < 20)
        {
            player.TakeHit();
            if (player.JustRespawned)
            {
                break;
            }

            player.Update(Tuning.InvulnerableTime + 0.1f);
        }

        Assert.True(player.JustRespawned);
        Assert.Equal(start, player.Position);
        Assert.Equal(Tuning.MaxHealth, player.Health, 0.01);
        Assert.False(player.IsInvulnerable);
    }

    [Fact]
    public void Update_Past_Empty_Health_Ends_At_Respawn()
    {
        var player = new Player();
        var start = player.Position;

        player.Update(Tuning.MaxHealth / Tuning.DrainPerSecond + 1f);

        Assert.Equal(start, player.Position);
        Assert.Equal(Tuning.MaxHealth, player.Health, 0.01);
        Assert.False(player.IsInvulnerable);
    }
}
