using Microsoft.Xna.Framework;
using System;
using Xunit;

namespace GrimmRace.Tests;

// Drives the real Wolf with a player position and checks chase and arrive behavior.
// The wolf no longer patrols: out of sight it runs toward Little Red at CatchUpSpeed,
// within SightRange it chases at ChaseSpeed, and within ArriveDistance it stands still.
public class WolfTests
{
    [Fact]
    public void WithinArriveDistance_StandsStillKeepingFacing()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
        var playerFeet = new Vector2(wolf.Position.X + 5f, Tuning.FloorY); // within ArriveDistance

        float startX = wolf.Position.X;
        int startFacing = wolf.Facing;

        for (int i = 0; i < 60; i++)
            wolf.Update(1f / 60f, playerFeet);

        Assert.Equal(startX, wolf.Position.X);
        Assert.Equal(startFacing, wolf.Facing);
        Assert.True(MathF.Abs(playerFeet.X - wolf.Position.X) <= Tuning.ArriveDistance);
    }

    [Fact]
    public void TurnsAroundWhenPlayerIsBehind()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + 200f, minX); // starts facing right
        var playerBehind = new Vector2(minX + 50f, Tuning.FloorY); // within sight, to the left

        wolf.Update(1f / 60f, playerBehind);

        Assert.Equal(-1, wolf.Facing);
        Assert.True(wolf.Position.X < minX + 200f, "Wolf should run left toward the player behind it.");
    }

    [Fact]
    public void Chases_Player_Within_SightRange_And_Stops_At_ArriveDistance()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
        var playerFeet = new Vector2(wolf.Position.X + 40f, Tuning.FloorY);

        float startX = wolf.Position.X;

        // First step must be exactly ChaseSpeed * dt to the right.
        wolf.Update(1f / 60f, playerFeet);
        Assert.Equal(startX + Tuning.ChaseSpeed * (1f / 60f), wolf.Position.X, 1f);

        int lastFacing = wolf.Facing;
        bool facingFlipped = false;
        for (int i = 1; i < 120; i++)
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
    public void OutOfSight_RunsTowardPlayerAtCatchUpSpeed()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
        var farPlayer = new Vector2(100000f, Tuning.FloorY); // out of sight

        float startX = wolf.Position.X;
        wolf.Update(1f / 60f, farPlayer);

        Assert.Equal(1, wolf.Facing);
        Assert.Equal(startX + Tuning.CatchUpSpeed * (1f / 60f), wolf.Position.X, 1f);
    }

    [Fact]
    public void Follows_Player_Infinitely_Far_Right()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);

        // Player far to the right (out of sight); wolf runs toward her at CatchUpSpeed
        // with no right bound, so she can never leave it behind for good.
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
    public void StaysAtLeftBoundaryFacingPlayerWhenOutOfSight()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
        var farLeftPlayer = new Vector2(-10000f, Tuning.FloorY); // out of sight, to the left

        for (int i = 0; i < 1000; i++)
        {
            wolf.Update(1f / 60f, farLeftPlayer);
            Assert.True(wolf.Bounds.Left >= minX - 0.001f, "Wolf should not go left of minX.");
            Assert.Equal(Tuning.FloorY, wolf.Bounds.Bottom);
        }

        // Clamped at the left edge, still facing the player to its left.
        Assert.Equal(minX + Tuning.WolfWidth / 2f, wolf.Position.X, 1f);
        Assert.Equal(-1, wolf.Facing);
    }

    [Fact]
    public void CatchesUpWithASprintingPlayer()
    {
        float minX = 100f;
        var wolf = new Wolf(minX + Tuning.WolfWidth / 2f, minX);
        var playerFeet = new Vector2(wolf.Position.X + 2000f, Tuning.FloorY);

        // Little Red sprints right at MoveSpeed for a long time; the wolf must never
        // let her get arbitrarily far away (CatchUpSpeed > MoveSpeed).
        for (int i = 0; i < 6000; i++)
        {
            playerFeet.X += Tuning.MoveSpeed * (1f / 60f);
            wolf.Update(1f / 60f, playerFeet);

            Assert.True(wolf.Bounds.Left >= minX - 0.001f, "Wolf should not go left of minX.");
            Assert.Equal(Tuning.FloorY, wolf.Bounds.Bottom);
        }

        float distance = MathF.Abs(playerFeet.X - wolf.Position.X);
        Assert.True(distance <= Tuning.SightRange + Tuning.CatchUpSpeed * (1f / 60f) + 0.001f,
            "Wolf should stay within sight range of a sprinting player.");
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
