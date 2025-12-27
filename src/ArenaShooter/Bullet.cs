using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class Bullet
{
    private Vector2 _position;
    private Vector2 _direction;
    private float _speed;

    private Texture2D _sprite;

    public bool IsAlive { get; private set; } = true;

    public Bullet(GraphicsDevice graphicsDevice, Vector2 position, Vector2 direction)
    {
        _position = position;
        _direction = direction;
        _speed = 400f;

        _sprite = new Texture2D(graphicsDevice, 1, 1);
        _sprite.SetData([
            Color.White
        ]);
    }

    public void Update(GameTime gameTime, Rectangle bounds)
    {
        _position += _direction * _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;

        if (!bounds.Contains(_position))
            IsAlive = false;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sprite, _position, new Rectangle(0, 0, 8, 8), Color.White);
    }
}