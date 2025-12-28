using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace ArenaShooter;

class EnemySystem
{
    private readonly List<Enemy> _enemies = new();
    private readonly GraphicsDevice _graphicsDevice;
    private readonly Random _random = new();

    private float _spawnTimer = 0f;
    private float _spawnInterval = 1.5f;

    private Rectangle _screenBounds;

    public IReadOnlyList<Enemy> Enemies => _enemies;

    public EnemySystem(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
        _screenBounds = _graphicsDevice.Viewport.Bounds;
    }

    public void CleanupDead()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            if (!_enemies[i].IsAlive)
                _enemies.RemoveAt(i);
        }
    }

    public void Update(GameTime gameTime, Vector2 playerPosition)
    {
        _spawnTimer -= (float) gameTime.ElapsedGameTime.TotalSeconds;

        if (_spawnTimer <= 0f)
        {
            SpawnEnemy();
            _spawnTimer = _spawnInterval;
        }

        foreach (var enemy in _enemies)
            enemy.Update(gameTime, playerPosition);

        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            if (!_enemies[i].IsAlive)
            {
                _enemies.RemoveAt(i);
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var enemy in _enemies)
            enemy.Draw(spriteBatch);
    }

    private void SpawnEnemy()
    {
        Vector2 spawnPosition;

        int side = _random.Next(4);

        switch (side)
        {
            case 0:
                spawnPosition = new Vector2(_random.Next(_screenBounds.Width), - 30);
                break;
            case 1:
                spawnPosition = new Vector2(_random.Next(_screenBounds.Width),  _screenBounds.Height + 30);
                break;
            case 2:
                spawnPosition = new Vector2(-30, _random.Next(_screenBounds.Height));
                break;
            default:
                spawnPosition = new Vector2(_screenBounds.Width + 30, _random.Next(_screenBounds.Height));
                break;
        }

        _enemies.Add( new Enemy(_graphicsDevice, spawnPosition));
    }
}