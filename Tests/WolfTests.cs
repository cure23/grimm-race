using Microsoft.Xna.Framework;
using Xunit;

namespace GrimmRace.Tests;

// Drives the real Wolf for 600 frames of 1/60 s on its own walkArea (~200 px wide)
// and checks it turns at both ends while Bounds never leaves the area.
public class WolfTests
{
    [Fact]
    public void Patrols_Within_WalkArea_And_Turns_At_Both_Ends()
    {
        var walkArea = new Rectangle(100, (int)Tuning.FloorY, 200, 32);
        var wolf = new Wolf(walkArea);

        bool turnedRight = false;
        bool turnedLeft = false;
        int lastFacing = wolf.Facing;

        for (int i = 0; i < 600; i++)
        {
            wolf.Update(1f / 60f);

            // Bounds never leaves the area, feet stay on FloorY.
            Assert.InRange(wolf.Bounds.Left, walkArea.Left, walkArea.Right);
            Assert.InRange(wolf.Bounds.Right, walkArea.Left, walkArea.Right);
            Assert.Equal(Tuning.FloorY, wolf.Bounds.Bottom);

            if (wolf.Facing != lastFacing)
            {
                if (wolf.Facing == -1) turnedRight = true; // hit right end
                if (wolf.Facing == 1) turnedLeft = true;   // hit left end
                lastFacing = wolf.Facing;
            }
        }

        Assert.True(turnedRight, "Wolf should turn at the right end.");
        Assert.True(turnedLeft, "Wolf should turn at the left end.");
    }
}