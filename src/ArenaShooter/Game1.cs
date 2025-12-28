using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArenaShooter;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private InputSystem _input;
    private CollisionSystem _collision;
    private ShootingSystem _shooting;
    private EnemySystem _enemies;
    private Player _player;
    private HealthBar _healthBar;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _input = new InputSystem();
        _collision = new CollisionSystem();
        _shooting = new ShootingSystem(GraphicsDevice);
        _enemies = new EnemySystem(GraphicsDevice);
        _player = new Player(GraphicsDevice, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
        _healthBar = new HealthBar(_player, GraphicsDevice, new Vector2(20, 20), new Point(200, 20));
    }

    protected override void Update(GameTime gameTime)
    {
        _input.Update(_player.Position);

        if(_input.ExitRequested)
        {
            Exit();
        }

        // TODO: Add your update logic here

        if(_player.IsAlive)
            _player.Update(gameTime, _input.Movement);

        _enemies.Update(gameTime, _player.Position);

        _shooting.Update(
            gameTime,
            _player.Position,
            _input.AimDirection,
            _input.FireRequested
        );

        _collision.HandleBulletEnemyCollision(
            (IList<Bullet>)_shooting.Bullets,
            (IList<Enemy>)_enemies.Enemies
        );

        _collision.HandleEnemyPlayerCollisions(
            _player,
            (IList<Enemy>)_enemies.Enemies
        );

        _enemies.CleanupDead();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin();
        _player.Draw(_spriteBatch);
        _enemies.Draw(_spriteBatch);
        _shooting.Draw(_spriteBatch);
        _healthBar.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
