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
        _position += _velocity * elapsedSeconds;

        if (_position.Y + Height > Tuning.FloorY)
        {
            _position.Y = Tuning.FloorY - Height;
            _velocity.Y = 0f;
            IsOnGround = true;
        }
        else
        {
            IsOnGround = false;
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
