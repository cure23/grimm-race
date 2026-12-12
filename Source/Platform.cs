using System;
using System.Collections.Generic;

namespace GrimmRace;

public class Platform
{
    public const int Width = Tuning.PlatformWidth;
    public const int Height = Tuning.PlatformHeight;

    private static readonly List<Platform> _all =
    [
        new Platform(480f, 540f),
        new Platform(832f, 435f),
        new Platform(1184f, 540f),
    ];

    public static IReadOnlyList<Platform> All => _all;

    // Reset the generated level to its initial state so a fresh game has no
    // leftover platforms, cursors or generator state.
    public static void Reset()
    {
        _all.Clear();
        _all.Add(new Platform(480f, 540f));
        _all.Add(new Platform(832f, 435f));
        _all.Add(new Platform(1184f, 540f));
        _isInitialized = false;
        _tierIndex = 0;
        _previousTop = 0f;
        _spawnX = 0f;
        _groundRunEndX = -1f;
        _postGroundRun = false;
    }

    public float X { get; }
    public float Y { get; }

    // Collision uses a hitbox inset from the top of the draw rectangle.
    public float Top => Y + Tuning.PlatformHitboxTopOffset;
    public float Bottom => Y + Tuning.PlatformHitboxTopOffset + Tuning.PlatformHitboxHeight;
    public float Left => X;
    public float Right => X + Width;

    public Platform(float x, float y)
    {
        X = x;
        Y = y;
    }

    public bool Overlaps(float x, float y, float width, float height)
    {
        return x + width > Left
            && x < Right
            && y + height > Top
            && y < Bottom;
    }

    // ------------------------------------------------------------------
    // Infinite platform generation
    // ------------------------------------------------------------------
    private static readonly Random _random = new();
    private static int _tierIndex;
    private static float _previousTop;
    private static float _spawnX;               // cursor: next X at which a platform may be placed
    private static float _groundRunEndX = -1f;  // X where the current empty ground section ends (-1 = none)
    private static bool _postGroundRun;         // true when the next platform is the first after a ground run
    private static bool _isInitialized;

    public static void UpdateGeneration(float cameraX)
    {
        EnsureInitialized(cameraX);

        // Remove platforms far behind the camera so memory stays bounded.
        var despawnLimit = cameraX - Tuning.DespawnMarginX;
        _all.RemoveAll(p => p.Right < despawnLimit);

        // Always keep at least one platform so the cursor has a previous platform.
        if (_all.Count == 0)
        {
            _all.Add(new Platform(_spawnX, Tuning.PlatformTopMaxY));
            _previousTop = Tuning.PlatformTopMaxY;
        }

        // Keep spawning until we cover the lookahead window ahead of the camera.
        var lookahead = cameraX + Tuning.GenerationLookaheadX;
        while (_spawnX < lookahead)
        {
            SpawnNext();
        }
    }

    private static void EnsureInitialized(float cameraX)
    {
        if (_isInitialized)
        {
            return;
        }

        _isInitialized = true;

        var last = _all[_all.Count - 1];
        _previousTop = last.Y;
        _spawnX = last.Right + Tuning.MinPlatformGapX;
        _tierIndex = TierOf(last.Y);
        _groundRunEndX = -1f;
        _postGroundRun = false;
    }

    private static int TierOf(float top)
    {
        var bandHeight = (Tuning.PlatformTopMaxY - Tuning.PlatformTopMinY) / (float)Tuning.PlatformTierCount;
        var tier = (int)((top - Tuning.PlatformTopMinY) / bandHeight);
        return Math.Clamp(tier, 0, Tuning.PlatformTierCount - 1);
    }

    private static void SpawnNext()
    {
        // If we are inside an empty ground-run section, skip straight to its end.
        // The player runs on the ground here; no platforms are placed.
        if (_groundRunEndX > _spawnX)
        {
            _spawnX = _groundRunEndX;
            _groundRunEndX = -1f;
            _postGroundRun = true;
        }

        var previous = _all[_all.Count - 1];

        float x;
        float top;

        if (_postGroundRun)
        {
            // First platform after a ground run: the player jumps from the ground,
            // so place it within a single standing jump (reachable from FloorY).
            _postGroundRun = false;
            x = _spawnX;
            top = ChoosePostGroundRunTop();
        }
        else
        {
            // Normal placement: choose a gap and height reachable in one jump.
            var gap = ChooseGapAndTop(previous.Top, out top);
            x = previous.Right + gap;
        }

        _all.Add(new Platform(x, top));
        _previousTop = top;
        _spawnX = x + Width + Tuning.MinPlatformGapX;

        // Occasionally start a large empty section so the player runs on the ground.
        if (_random.NextSingle() < Tuning.GroundRunChance)
        {
            _groundRunEndX = _spawnX + RandomRange(
                Tuning.GroundRunMinLengthX,
                Tuning.GroundRunMaxLengthX);
        }
    }

    private static float ChoosePostGroundRunTop()
    {
        // The first platform after a ground-only section: place it within a
        // single standing jump from the floor (FloorY - Top must be below the
        // JumpSpeed^2 / (2 * Gravity) jump peak).
        return Tuning.PostGroundRunTop;
    }

    // Chooses a horizontal gap and platform top reachable from the previous
    // platform with a single jump (landing on top, never hitting the underside),
    // and returns the gap.
    private static float ChooseGapAndTop(float previousTop, out float top)
    {
        var bandHeight = (Tuning.PlatformTopMaxY - Tuning.PlatformTopMinY) / (float)Tuning.PlatformTierCount;

        // Move up/down at most one tier per spawn, clamped to the valid tiers.
        if (_random.NextSingle() < Tuning.TierChangeChance)
        {
            _tierIndex += _random.Next(0, 2) == 0 ? -1 : 1;
            _tierIndex = Math.Clamp(_tierIndex, 0, Tuning.PlatformTierCount - 1);
        }

        var tierMin = Tuning.PlatformTopMinY + _tierIndex * bandHeight;
        var tierMax = tierMin + bandHeight;

        // The platform may be at most MaxPlatformStepUp higher than the previous
        // one (below the jump peak), but can be any distance lower (falling).
        var minTopByStep = previousTop - Tuning.MaxPlatformStepUp;
        var effectiveMin = MathF.Max(tierMin, minTopByStep);
        var effectiveMax = tierMax;
        if (effectiveMax < effectiveMin)
        {
            effectiveMax = effectiveMin;
        }

        top = RandomRange(effectiveMin, effectiveMax);
        top = Math.Clamp(top, Tuning.PlatformTopMinY, Tuning.PlatformTopMaxY);

        // Horizontal distance the player travels while descending through the
        // new platform's top height. Landing there means touching down on top.
        var delta = previousTop - top; // > 0: new platform is higher
        var underRoot = Tuning.JumpSpeed * Tuning.JumpSpeed - 2f * Tuning.Gravity * delta;
        var landTime = (Tuning.JumpSpeed + MathF.Sqrt(underRoot)) / Tuning.Gravity;
        var gapTarget = Tuning.MoveSpeed * landTime;

        var gapMin = MathF.Max(Tuning.MinPlatformGapX, gapTarget - Width);
        // When stepping up, cross the platform's horizontal span only after the
        // jump apex, so the player lands on top instead of hitting the underside.
        if (delta > 0f)
        {
            gapMin = MathF.Max(gapMin, Tuning.MoveSpeed * (Tuning.JumpSpeed / Tuning.Gravity));
        }

        var gapMax = MathF.Min(gapTarget, Tuning.MaxPlatformGapX);
        if (gapMax < gapMin)
        {
            gapMax = gapMin;
        }

        return RandomRange(gapMin, gapMax);
    }

    private static float RandomRange(float min, float max)
    {
        return min + (float)_random.NextDouble() * (max - min);
    }
}