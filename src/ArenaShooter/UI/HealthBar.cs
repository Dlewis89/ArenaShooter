using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class HealthBar
{
    private Player _player;
    private Texture2D _texture;
    private Vector2 _position;
    private Point _size;

    public HealthBar(Player player, GraphicsDevice graphicsDevice, Vector2 position, Point size)
    {
        _player = player;
        _position = position;
        _size = size;

        _texture = new Texture2D(graphicsDevice, 1, 1);
        _texture.SetData(new Color[] { Color. White });
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, new Rectangle((int)_position.X, (int)_position.Y, _size.X, _size.Y), Color.Black);

        float healthPercentage = (float)_player.Health / _player.MaxHealth;
        int healthWidth = (int)(_size.X * healthPercentage);
        spriteBatch.Draw(_texture, new Rectangle((int)_position.X, (int)_position.Y, healthWidth, _size.Y), Color.Green);
    }
}