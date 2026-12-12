using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GrimmRace;

public class Game1 : Microsoft.Xna.Framework.Game
{
    // Game state: gameplay runs only while Playing; GameOver/Victory show an
    // end screen until the player presses R to restart.
    private enum GameState { Playing, GameOver, Victory }

    private GameState _gameState = GameState.Playing;
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Player _player;
    private Wolf _wolf;
    private List<Coin> _coins;
    private int _coinsCollected;
    private Texture2D _pixel;
    private Texture2D _playerTexture;
    private Random _random;
    private SpriteFont _coinFont;
    private float _coinCursorX;
    private float _groundCursorX;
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

        // Font for the on-screen coin counter (Content/Assets/coins.spritefont).
        _coinFont = Content.Load<SpriteFont>("coins");

        StartNewGame();

        // TODO: use this.Content to load your game content here
    }

    // Start a completely fresh game: reset Little Red, the wolf, the camera,
    // the coins, the generated platforms and the game state.
    private void StartNewGame()
    {
        _gameState = GameState.Playing;
        _coinsCollected = 0;
        _cameraX = 0f;
        _playerFacingLeft = false;

        Platform.Reset();

        _player = new Player();
        _healthBarSmoother = new HealthBarSmoother();
        _healthBarSmoother.Snap(Tuning.MaxHealth);

        // One wolf following Little Red across the infinite level.
        // Walk area starts at the first platform's left edge and extends infinitely right.
        float wolfMinX = Platform.All[0].Left;
        float wolfStartX = wolfMinX + Tuning.WolfWidth / 2f;
        _wolf = new Wolf(wolfStartX, wolfMinX);

        // Coin collection state.
        _coins = new List<Coin>();
        _random = new Random();
        _coinCursorX = 0f;
        _groundCursorX = 0f;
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

        if (_gameState == GameState.Playing)
        {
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

            // Spawn, despawn and collect coins as the camera moves.
            UpdateCoins(_cameraX);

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

            // Collecting coins when Little Red touches them.
            foreach (var coin in _coins)
            {
                if (!coin.IsPickedUp && playerBounds.Intersects(coin.Bounds))
                {
                    coin.PickUp();
                    _coinsCollected++;
                }
            }

            // HP reaching 0 stops gameplay and shows Game Over.
            if (_player.JustDied)
            {
                _player.JustDied = false;
                _gameState = GameState.GameOver;
            }

            // Collecting enough coins stops gameplay and shows Victory.
            if (_gameState == GameState.Playing && _coinsCollected >= Tuning.VictoryCoinCount)
            {
                _gameState = GameState.Victory;
            }

            // Smooth the displayed health toward the actual health, frame-rate independently.
            _healthBarSmoother.Update(_player.Health, dt);
        }
        else
        {
            // End screen: restart the game on R.
            if (keyboard.IsKeyDown(Keys.R) && !_prevKeyboardState.IsKeyDown(Keys.R))
            {
                StartNewGame();
            }
            _prevKeyboardState = keyboard;
        }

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

        if (_gameState == GameState.Playing)
        {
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

            // Draw each coin while it is still on the ground (scrolls with the camera).
            foreach (var coin in _coins)
            {
                if (!coin.IsPickedUp)
                {
                    _spriteBatch.Draw(
                        _coinTexture,
                        new Rectangle((int)coin.Position.X, (int)coin.Position.Y, Tuning.CoinWidth, Tuning.CoinHeight),
                        null,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        SpriteEffects.None,
                        0f);
                }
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
        }

        _spriteBatch.End();

        // UI layer: health bar stays fixed on screen, not affected by camera.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: uiTransform);

        if (_gameState == GameState.Playing)
        {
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

            // Coin counter: icon followed by the live count, fixed on screen.
            var coinCounterText = _coinsCollected.ToString();
            var counterX = HealthBarMargin;
            var counterY = HealthBarMargin + HealthBarHeight + 12;
            _spriteBatch.Draw(
                _coinTexture,
                new Rectangle(counterX, counterY, Tuning.CoinWidth, Tuning.CoinHeight),
                Color.White);
            _spriteBatch.DrawString(
                _coinFont,
                coinCounterText,
                new Vector2(counterX + Tuning.CoinWidth + 8, counterY),
                Color.White);
        }
        else
        {
            DrawEndScreen();
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Spawn coins on platforms and on the ground ahead of the camera, and
    // remove coins the player has picked up or that are far behind the camera.
    private void UpdateCoins(float cameraX)
    {
        // Remove picked-up coins and coins far behind the camera.
        var despawnLimit = cameraX - Tuning.DespawnMarginX;
        _coins.RemoveAll(c => c.IsPickedUp || c.Bounds.Right < despawnLimit);

        var lookahead = cameraX + Tuning.CoinGenerationLookaheadX;

        // Coins on platforms: consider each platform ahead of the placement cursor.
        // Platform.All is sorted by X, so we can stop once we pass the lookahead.
        foreach (var platform in Platform.All)
        {
            if (platform.Right <= _coinCursorX)
            {
                continue; // already considered this platform
            }
            if (platform.X >= lookahead)
            {
                break; // nothing left within the lookahead window
            }

            if (_random.NextSingle() < Tuning.CoinSpawnChancePerPlatform)
            {
                PlaceCoinOnPlatform(platform);
            }
            _coinCursorX = platform.Right;
        }

        // Coins on the ground: step across the lookahead window.
        while (_groundCursorX < lookahead)
        {
            var x = _groundCursorX;
            _groundCursorX += RandomRange(
                Tuning.CoinGroundMinStepX,
                Tuning.CoinGroundMaxStepX);

            if (_random.NextSingle() >= Tuning.CoinGroundChance)
            {
                continue;
            }
            if (Coin.IsTooCloseTo(x, _coins))
            {
                continue;
            }

            _coins.Add(new Coin(new Vector2(x, Tuning.FloorY - Tuning.CoinHeight)));
        }
    }

    // Try to place one coin on `platform`, one coin-height above its surface,
    // without overlapping any already-placed coin.
    private void PlaceCoinOnPlatform(Platform platform)
    {
        var left = platform.Left;
        var right = platform.Right - Tuning.CoinWidth;
        if (right < left)
        {
            return;
        }

        for (int i = 0; i < Tuning.CoinPlacementAttempts; i++)
        {
            var x = RandomRange(left, right);
            if (Coin.IsTooCloseTo(x, _coins))
            {
                continue;
            }

            _coins.Add(new Coin(new Vector2(x, platform.Y - Tuning.CoinHeight)));
            return;
        }
    }

    // Draw `text` centred on `position` at the given scale.
    private void DrawCenteredString(string text, Vector2 position, Color color, float scale = 1f)
    {
        var size = _coinFont.MeasureString(text);
        _spriteBatch.DrawString(
            _coinFont,
            text,
            position - size / 2f,
            color,
            0f,
            Vector2.Zero,
            scale,
            SpriteEffects.None,
            0f);
    }

    // Draw the Game Over or Victory end screen, centred on the base resolution.
    private void DrawEndScreen()
    {
        var centerX = Tuning.BaseWidth / 2f;
        var centerY = Tuning.BaseHeight / 2f;
        var title = _gameState == GameState.Victory ? "VICTORY" : "GAME OVER";

        DrawCenteredString(title, new Vector2(centerX, centerY - 80f), Color.White, 2f);

        if (_gameState == GameState.Victory)
        {
            DrawCenteredString("Coins collected: " + _coinsCollected,
                new Vector2(centerX, centerY + 10f), Color.White, 1f);
        }

        DrawCenteredString("Press R to restart",
            new Vector2(centerX, centerY + 60f), Color.White, 1f);
    }

    private float RandomRange(float min, float max)
    {
        return min + (float)_random.NextDouble() * (max - min);
    }
}
