using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GrimmRace;

public class Player
{
    public const int Width = 32;
    public const int Height = 48;

    private Vector2 _position;
    private Vector2 _velocity;

    public Vector2 Position => _position;
    public Vector2 Velocity => _velocity;
    public bool IsOnGround { get; private set; }

    public Player(float startX = 100f)
    {
        _position = new Vector2(startX, Tuning.FloorY - Height);
        _velocity = Vector2.Zero;
        IsOnGround = true;
    }

    public void Update(GameTime gameTime) =>
        Update((float)gameTime.ElapsedGameTime.TotalSeconds);

    public void Update(float elapsedSeconds)
    {
        _velocity.Y += Tuning.Gravity * elapsedSeconds;

        var previousPosition = _position;

        // Move X and Y separately so landings and head bumps can be resolved cleanly.
        _position.X += _velocity.X * elapsedSeconds;
        _position.Y += _velocity.Y * elapsedSeconds;

        if (_position.Y + Height > Tuning.FloorY)
        {
            _position.Y = Tuning.FloorY - Height;
            _velocity.Y = 0f;
            IsOnGround = true;
            return;
        }

        IsOnGround = false;

        foreach (var platform in Platform.All)
        {
            if (!platform.Overlaps(_position.X, _position.Y, Width, Height))
            {
                continue;
            }

            // Land on top when falling onto it and the player was above the platform
            // last frame. Because X and Y move separately, the feet may have already
            // crossed the top before the player is horizontally over the platform.
            if (_velocity.Y > 0f && previousPosition.Y <= platform.Top)
            {
                _position.Y = platform.Top - Height;
                _velocity.Y = 0f;
                IsOnGround = true;
                return;
            }

            // Stop at the underside when jumping up into it: never pass through.
            if (_velocity.Y < 0f && previousPosition.Y + Height >= platform.Bottom)
            {
                _position.Y = platform.Bottom;
                _velocity.Y = 0f;
                return;
            }
        }
    }

    public void Move(float direction, float elapsedSeconds)
    {
        _position.X += direction * Tuning.MoveSpeed * elapsedSeconds;
    }

    public void Jump()
    {
        if (!IsOnGround)
        {
            return;
        }

        _velocity.Y = -Tuning.JumpSpeed;
        IsOnGround = false;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(
            pixel,
            new Rectangle((int)Position.X, (int)Position.Y, Width, Height),
            Color.Red);
    }
}
