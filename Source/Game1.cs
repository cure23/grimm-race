using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GrimmRace;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Player _player;
    private Wolf _wolf;
    private Coin _coin;
    private int _coinsCollected;
    private Texture2D _pixel;
    private Texture2D _playerTexture;
    private Texture2D _wolfTexture;
    private Texture2D _platformTexture;
    private Texture2D _coinTexture;
    private Texture2D _backgroundTexture;
    private KeyboardState _prevKeyboardState;
    private bool _playerFacingLeft;
    private HealthBarSmoother _healthBarSmoother;
    private float _cameraX;

    // Health bar layout, all sizes in pixels inside the 1280 x 720 base resolution.
    private const int HealthBarMargin = 64;
    private const int HealthBarWidth = 544;
    private const int HealthBarHeight = 42;

    // Muted palette.
    private static readonly Color HealthBarBackgroundColor = new Color(64, 64, 64); // dark grey
    private static readonly Color HealthBarFillColor = new Color(238, 238, 238);   // off-white

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        // Render at the base resolution; the window/fullscreen size can differ.
        _graphics.PreferredBackBufferWidth = Tuning.BaseWidth;
        _graphics.PreferredBackBufferHeight = Tuning.BaseHeight;
        _graphics.ApplyChanges();
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // 1x1 white texture used to draw platforms, the wolf, the coin and health bars.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        // Little Red player sprite (Content/Assets/player.png, registered in Content/Builder/Builder.cs).
        _playerTexture = Content.Load<Texture2D>("player");

        // Wolf sprite (Content/Assets/wolf.png, registered in Content/Builder/Builder.cs).
        _wolfTexture = Content.Load<Texture2D>("wolf");

        // Platform sprite (Content/Assets/platform.png, registered in Content/Builder/Builder.cs).
        _platformTexture = Content.Load<Texture2D>("platform");

        // Coin sprite (Content/Assets/bread.png, registered in Content/Builder/Builder.cs).
        _coinTexture = Content.Load<Texture2D>("bread");

        // Background picture (Content/Assets/background.jpg, registered in Content/Builder/Builder.cs).
        _backgroundTexture = Content.Load<Texture2D>("background");

        _player = new Player();

        _healthBarSmoother = new HealthBarSmoother();
        _healthBarSmoother.Snap(Tuning.MaxHealth);

        // One wolf patrolling the ground from platform 1 to platform 3.
        float walkLeft = Platform.All[0].Left;
        float walkRight = Platform.All[2].Right;
        var walkArea = new Rectangle((int)walkLeft, (int)Tuning.FloorY, (int)(walkRight - walkLeft), Platform.Height);
        _wolf = new Wolf(walkArea);

        // One coin sitting on platform 1, reachable by jumping.
        _coin = new Coin(
            new Vector2(
                Platform.All[0].X + (Platform.Width - Tuning.CoinWidth) / 2f,
                Platform.All[0].Y - Tuning.CoinHeight));

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // Toggle fullscreen with F11.
        var currentKeyboard = Keyboard.GetState();
        if (currentKeyboard.IsKeyDown(Keys.F11) && !_prevKeyboardState.IsKeyDown(Keys.F11))
        {
            _graphics.IsFullScreen = !_graphics.IsFullScreen;
            _graphics.ApplyChanges();
        }
#endif

        // TODO: Add your update logic here

        var dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        var keyboard = Keyboard.GetState();
        if (keyboard.IsKeyDown(Keys.Left))
        {
            _player.Move(-1f, dt);
            _playerFacingLeft = true;
        }

        if (keyboard.IsKeyDown(Keys.Right))
        {
            _player.Move(1f, dt);
            _playerFacingLeft = false;
        }

        if (keyboard.IsKeyDown(Keys.Space) && !_prevKeyboardState.IsKeyDown(Keys.Space))
        {
            _player.Jump();
        }

        _prevKeyboardState = keyboard;

        _player.Update(dt);

        // Camera follows the player horizontally once past the deadzone.
        var playerScreenX = _player.Position.X - _cameraX;
        if (playerScreenX > Tuning.CameraDeadzoneRight)
        {
            _cameraX = _player.Position.X - Tuning.CameraDeadzoneRight;
        }
        _cameraX = Math.Max(0f, _cameraX);

        // Generate platforms ahead of the player and remove ones far behind.
        Platform.UpdateGeneration(_cameraX);

        // The wolf chases Little Red when she is close, otherwise patrols.
        var playerFeet = new Vector2(
            _player.Position.X + Player.Width / 2f,
            _player.Position.Y + Player.Height);
        _wolf.Update(dt, playerFeet);

        // The wolf catching Little Red deals damage (invulnerability prevents repeat hits).
        var playerBounds = new Rectangle(
            (int)_player.Position.X,
            (int)_player.Position.Y,
            Player.Width,
            Player.Height);
        if (playerBounds.Intersects(_wolf.Bounds))
        {
            _player.TakeHit();
        }

        // Collecting the coin when Little Red touches it.
        if (!_coin.IsPickedUp && playerBounds.Intersects(_coin.Bounds))
        {
            _coin.PickUp();
            _coinsCollected++;
        }

        // When Little Red respawns, reset the wolf so it does not catch her again at once.
        if (_player.JustRespawned)
        {
            _player.JustRespawned = false;
            _wolf.Reset();
            // Snap the bar so it refills instantly rather than slowly animating up.
            _healthBarSmoother.Snap(_player.Health);
        }

        // Smooth the displayed health toward the actual health, frame-rate independently.
        _healthBarSmoother.Update(_player.Health, dt);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Fit the base resolution inside the current window while preserving
        // aspect ratio. The rest of the window becomes letterbox bars.
        var windowWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
        var windowHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;
        var scale = MathF.Min(
            windowWidth / (float)Tuning.BaseWidth,
            windowHeight / (float)Tuning.BaseHeight);
        var scaledWidth = (int)(Tuning.BaseWidth * scale);
        var scaledHeight = (int)(Tuning.BaseHeight * scale);
        var offsetX = (windowWidth - scaledWidth) / 2;
        var offsetY = (windowHeight - scaledHeight) / 2;

        // Clear the whole back buffer black so letterbox bars show outside the game area.
        GraphicsDevice.Clear(Color.Black);

        // Clamp rendering to the letterboxed area so nothing draws in the bars.
        GraphicsDevice.Viewport = new Viewport(offsetX, offsetY, scaledWidth, scaledHeight);

        // Map base-resolution coordinates into screen space.
        // The world transform shifts everything left by the camera offset so
        // gameplay objects stay in world coordinates while rendering scrolls.
        var worldTransform = Matrix.CreateScale(scale) *
            Matrix.CreateTranslation(offsetX - _cameraX, offsetY, 0);
        // The UI transform keeps interface elements fixed on screen.
        var uiTransform = Matrix.CreateScale(scale) *
            Matrix.CreateTranslation(offsetX, offsetY, 0);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: worldTransform);

        // Background: tile horizontally at original scale so it loops seamlessly
        // as the camera moves. Each tile is drawn at the texture's native size.
        var bgWidth = _backgroundTexture.Width;
        var bgHeight = _backgroundTexture.Height;
        var startX = (int)MathF.Floor(_cameraX / bgWidth) * bgWidth;
        for (var x = startX; x < _cameraX + Tuning.BaseWidth; x += bgWidth)
        {
            for (var y = 0; y < Tuning.BaseHeight; y += bgHeight)
            {
                _spriteBatch.Draw(
                    _backgroundTexture,
                    new Rectangle(x, y, bgWidth, bgHeight),
                    null,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    SpriteEffects.None,
                    0f);
            }
        }

        // Little Red: her own picture, scaled into her bounds rectangle, flipped when moving left.
        var playerBounds = new Rectangle(
            (int)_player.Position.X,
            (int)_player.Position.Y,
            Player.Width,
            Player.Height);
        var spriteEffect = _playerFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        _spriteBatch.Draw(
            _playerTexture,
            playerBounds,
            null,
            Color.White,
            0f,
            Vector2.Zero,
            spriteEffect,
            0f);

        foreach (var platform in Platform.All)
        {
            _spriteBatch.Draw(
                _platformTexture,
                new Rectangle((int)platform.X, (int)platform.Y, Platform.Width, Platform.Height),
                null,
                Color.White,
                0f,
                Vector2.Zero,
                SpriteEffects.None,
                0f);
        }

        // Draw the coin as a picture while it is still on the ground.
        if (!_coin.IsPickedUp)
        {
            _spriteBatch.Draw(
                _coinTexture,
                new Rectangle((int)_coin.Position.X, (int)_coin.Position.Y, Tuning.CoinWidth, Tuning.CoinHeight),
                null,
                Color.White,
                0f,
                Vector2.Zero,
                SpriteEffects.None,
                0f);
        }

        // Draw the wolf as a picture scaled into its bounds, flipped when moving left.
        var wolfSpriteEffect = _wolf.Facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        _spriteBatch.Draw(
            _wolfTexture,
            _wolf.Bounds,
            null,
            Color.White,
            0f,
            Vector2.Zero,
            wolfSpriteEffect,
            0f);

        _spriteBatch.End();

        // UI layer: health bar stays fixed on screen, not affected by camera.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: uiTransform);

        // Health bar: background rectangle with a fill rectangle on top.
        var healthBarBackground = new Rectangle(
            HealthBarMargin,
            HealthBarMargin,
            HealthBarWidth,
            HealthBarHeight);
        _spriteBatch.Draw(_pixel, healthBarBackground, HealthBarBackgroundColor);

        var displayedHealth = Math.Clamp(_healthBarSmoother.Displayed / Tuning.MaxHealth, 0f, 1f);
        var healthBarFill = new Rectangle(
            HealthBarMargin,
            HealthBarMargin,
            (int)(HealthBarWidth * displayedHealth),
            HealthBarHeight);
        _spriteBatch.Draw(_pixel, healthBarFill, HealthBarFillColor);

        _spriteBatch.End();

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
