using Microsoft.Xna.Framework;
using System;
using Xunit;

namespace GrimmRace.Tests;

// Drives the real Wolf with a player position and checks patrol, chase and arrive behavior.
public class WolfTests
{
    [Fact]
    public void Patrols_Above_MinX_And_Turns_At_LeftBound()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + 200f, minX);

        // Face the wolf left by chasing a player to its left.
        var playerLeft = new Vector2(minX + 50f, Tuning.FloorY);
        for (int i = 0; i < 60; i++)
            wolf.Update(1f / 60f, playerLeft);

        // Player moves far left (out of sight); wolf patrols left until hitting minX.
        var farLeftPlayer = new Vector2(-10000f, Tuning.FloorY);

        bool turnedRight = false;
        for (int i = 0; i < 1000; i++)
        {
            wolf.Update(1f / 60f, farLeftPlayer);
            Assert.True(wolf.Bounds.Left >= minX - 0.001f, "Wolf should not go left of minX.");
            Assert.Equal(Tuning.FloorY, wolf.Bounds.Bottom);

            if (wolf.Facing == 1)
            {
                turnedRight = true;
                break;
            }
        }

        Assert.True(turnedRight, "Wolf should turn right at the left bound.");
    }

    [Fact]
    public void Follows_Player_Infinitely_Far_Right()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);

        // Player far to the right (out of sight); wolf patrols right with no right bound.
        var farRightPlayer = new Vector2(100000f, Tuning.FloorY);

        float previousX = wolf.Position.X;
        bool keptMovingRight = true;
        for (int i = 0; i < 600; i++)
        {
            wolf.Update(1f / 60f, farRightPlayer);
            if (wolf.Position.X <= previousX)
            {
                keptMovingRight = false;
                break;
            }
            previousX = wolf.Position.X;
        }

        Assert.True(keptMovingRight, "Wolf should keep moving right with no right bound.");
    }

    [Fact]
    public void Chases_Player_Within_SightRange_And_Stops_At_ArriveDistance()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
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
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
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
    public void In_Sight_But_Beyond_Any_Fixed_Right_Edge_Keeps_Following()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);

        // Player within sight range but beyond a fixed right edge; wolf chases past it.
        float fixedRightEdge = 200f;
        var playerFeet = new Vector2(fixedRightEdge + 30f, Tuning.FloorY);

        for (int i = 0; i < 200; i++)
        {
            wolf.Update(1f / 60f, playerFeet);
        }

        Assert.True(wolf.Position.X > fixedRightEdge, "Wolf should pass the fixed right edge.");
    }
}
