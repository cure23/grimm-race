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

        // Analytic peak = JumpSpeed^2 / (2 * Gravity) = 588^2 / (2 * 1800) = 96 px.
        Assert.InRange(peakRise, 88f, 104f);
    }
}
