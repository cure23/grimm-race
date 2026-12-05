using Microsoft.Xna.Framework;
using System;
using Xunit;

namespace GrimmRace.Tests;

// Drives the real Wolf with a player position and checks patrol, chase and arrive behavior.
public class WolfTests
{
    [Fact]
    public void Patrols_Within_WalkArea_And_Turns_At_Both_Ends()
    {
        var walkArea = new Rectangle(100, (int)Tuning.FloorY, 200, 32);
        var wolf = new Wolf(walkArea);
        var farPlayer = new Vector2(10000f, Tuning.FloorY); // out of sight

        bool turnedRight = false;
        bool turnedLeft = false;
        int lastFacing = wolf.Facing;

        for (int i = 0; i < 600; i++)
        {
            wolf.Update(1f / 60f, farPlayer);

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

    [Fact]
    public void Chases_Player_Within_SightRange_And_Stops_At_ArriveDistance()
    {
        var walkArea = new Rectangle(100, (int)Tuning.FloorY, 400, 32);
        var wolf = new Wolf(walkArea);
        var playerFeet = new Vector2(wolf.Position.X + 40f, Tuning.FloorY);

        int lastFacing = wolf.Facing;
        bool facingFlipped = false;

        for (int i = 0; i < 120; i++)
        {
            wolf.Update(1f / 60f, playerFeet);

            if (wolf.Facing != lastFacing)
            {
                facingFlipped = true;
            }

            lastFacing = wolf.Facing;
        }

        float distance = MathF.Abs(playerFeet.X - wolf.Position.X);

        Assert.True(distance <= Tuning.ArriveDistance, "Wolf should end within ArriveDistance of Little Red.");
        Assert.False(facingFlipped, "Facing should not flip while standing still.");
    }

    [Fact]
    public void Out_Of_Sight_Moves_At_Most_PatrolSpeed_Per_Frame()
    {
        var walkArea = new Rectangle(100, (int)Tuning.FloorY, 400, 32);
        var wolf = new Wolf(walkArea);
        var farPlayer = new Vector2(10000f, Tuning.FloorY); // out of sight

        float maxStep = Tuning.PatrolSpeed * (1f / 60f);
        float previousX = wolf.Position.X;

        for (int i = 0; i < 600; i++)
        {
            wolf.Update(1f / 60f, farPlayer);

            float delta = MathF.Abs(wolf.Position.X - previousX);
            Assert.True(delta <= maxStep + 0.001f, "Wolf should move at most PatrolSpeed * dt per frame.");

            previousX = wolf.Position.X;
        }
    }

    [Fact]
    public void In_Sight_But_Beyond_Strip_End_Stops_At_Strip_End()
    {
        var walkArea = new Rectangle(100, (int)Tuning.FloorY, 200, 32);
        var wolf = new Wolf(walkArea);
        float maxX = walkArea.Right - Tuning.WolfWidth / 2f;
        var playerFeet = new Vector2(maxX + 30f, Tuning.FloorY); // in sight, beyond the strip end

        for (int i = 0; i < 200; i++)
        {
            wolf.Update(1f / 60f, playerFeet);
        }

        // The wolf stops at the end of the strip and never leaves it.
        Assert.True(wolf.Position.X >= maxX - 0.001f, "Wolf should reach the end of the strip.");
        Assert.True(wolf.Bounds.Right <= walkArea.Right + 0.001f, "Wolf should stay inside the strip.");
    }
}
