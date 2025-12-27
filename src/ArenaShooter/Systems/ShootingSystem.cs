using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace ArenaShooter;

class ShootingSystem
{
    private readonly List<Bullet> _bullets = new();
    private readonly GraphicsDevice _graphicsDevice;
    private float _fireCooldown = 0.15f;
    private float _cooldownTimer = 0f;

    public ShootingSystem(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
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

        foreach( var bullet in _bullets)
                bullet.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var bullet in _bullets)
            bullet.Draw(spriteBatch);
    }

}