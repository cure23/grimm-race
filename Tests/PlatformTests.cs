using System.Collections.Generic;
using Xunit;

namespace GrimmRace.Tests;

// Drives the real Platform.UpdateGeneration and checks that the first platform
// after a ground-only section is reachable from the floor with one jump.
// Fails if PostGroundRunTop is 440: that puts the solid top 205 px above the
// floor (FloorY - Top = 660 - (440 + 15)), above the 144 px jump peak.
public class PlatformTests
{
    [Fact]
    public void First_Platform_After_Ground_Run_Is_Reachable_With_One_Jump()
    {
        // Restore the seed level so other tests (which read Platform.All[0]
        // without resetting) see a fresh list regardless of test order.
        Platform.Reset();
        try
        {
            var jumpPeak = Tuning.JumpSpeed * Tuning.JumpSpeed / (2f * Tuning.Gravity);

        // Collect every platform before despawn removes it, as the camera moves
        // across the level.
        var collected = new List<Platform>();
        var seen = new HashSet<Platform>();
        for (float cameraX = 0f; cameraX <= 200000f; cameraX += Tuning.BaseWidth)
        {
            Platform.UpdateGeneration(cameraX);
            foreach (var p in Platform.All)
            {
                if (seen.Add(p))
                {
                    collected.Add(p);
                }
            }
        }

        collected.Sort((a, b) => a.X.CompareTo(b.X));

        // A platform follows a ground run when its X is at least
        // GroundRunMinLengthX past the previous platform's Right. Normal gaps
        // are capped at MaxPlatformGapX (615 px) < GroundRunMinLengthX (800
        // px), so this picks out exactly the post-ground-run platforms.
        var postGroundRun = new List<Platform>();
        for (int i = 1; i < collected.Count; i++)
        {
            var previous = collected[i - 1];
            var p = collected[i];
            if (p.X - previous.Right >= Tuning.GroundRunMinLengthX)
            {
                postGroundRun.Add(p);
            }
        }

        Assert.NotEmpty(postGroundRun);

        foreach (var p in postGroundRun)
        {
            var rise = Tuning.FloorY - p.Top;
            Assert.True(rise < jumpPeak,
                $"Platform at X={p.X}: FloorY - Top = {rise:F2} px is not below the {jumpPeak:F2} px jump peak.");
        }
    }
    finally
    {
        Platform.Reset();
    }
}
}
