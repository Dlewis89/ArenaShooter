using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Diagnostics;

namespace ArenaShooter;

class ShootingSystem
{
    private readonly List<Bullet> _bullets = new();
    private readonly GraphicsDevice _graphicsDevice;

    private Rectangle _screenBounds;
    private float _fireCooldown = 0.15f;
    private float _cooldownTimer = 0f;

    public IReadOnlyList<Bullet> Bullets => _bullets;

    public ShootingSystem(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
        _screenBounds = graphicsDevice.Viewport.Bounds;
    }

    public void Update(GameTime gameTime, Vector2 shooterPosition, Vector2 aimDirection, bool fireRequested)
    {
        _cooldownTimer -= (float) gameTime.ElapsedGameTime.TotalSeconds;

        if (fireRequested && _cooldownTimer <= 0f && aimDirection != Vector2.Zero)
        {
            _bullets.Add(new Bullet(
                _graphicsDevice,
                shooterPosition,
                aimDirection
            ));

            _cooldownTimer = _fireCooldown;

        }

        for( int i = _bullets.Count -1; i >= 0; i--)
        {
            _bullets[i].Update(gameTime, _screenBounds);

            if(!_bullets[i].IsAlive)
                _bullets.RemoveAt(i);
        }

        Debug.WriteLine(_bullets.Count);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var bullet in _bullets)
            bullet.Draw(spriteBatch);
    }

}