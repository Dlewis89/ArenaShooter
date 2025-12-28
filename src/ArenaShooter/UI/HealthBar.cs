using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class HealthBar
{
    private Player _player;
    private Texture2D _texture;
    private Vector2 _position;
    private Point _size;

    private float _flashTimer;
    private const float FlashInterval = 0.1f;
    private bool _flashOn = true;

    public HealthBar(Player player, GraphicsDevice graphicsDevice, Vector2 position, Point size)
    {
        _player = player;
        _position = position;
        _size = size;

        _texture = new Texture2D(graphicsDevice, 1, 1);
        _texture.SetData(new Color[] { Color. White });
    }

    public void Update(GameTime gameTime)
    {
        if (!_player.IsVulnerable)
        {
            _flashOn = true;
            _flashTimer = 0f;
            return;
        }

        _flashTimer += (float) gameTime.ElapsedGameTime.TotalSeconds;

        if (_flashTimer >= FlashInterval)
        {
            _flashTimer = 0f;
            _flashOn = !_flashOn;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!_flashOn)
            return;

        spriteBatch.Draw(_texture, new Rectangle((int)_position.X, (int)_position.Y, _size.X, _size.Y), Color.Black);

        float healthPercentage = (float)_player.Health / _player.MaxHealth;
        int healthWidth = (int)(_size.X * healthPercentage);

        spriteBatch.Draw(_texture, new Rectangle((int)_position.X, (int)_position.Y, healthWidth, _size.Y), Color.Green);
    }
}