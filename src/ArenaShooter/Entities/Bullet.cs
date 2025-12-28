using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class Bullet
{
    private Vector2 _position;
    private Vector2 _direction;
    private float _speed;

    private int _size;

    private Texture2D _sprite;

    public bool IsAlive { get; private set; } = true;

    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, _size - 2, _size - 2);

    public Vector2 Position => _position;

    public Bullet(GraphicsDevice graphicsDevice, Vector2 position, Vector2 direction)
    {
        _position = position;
        _direction = direction;
        _speed = 400f;
        _size = 8;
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
        spriteBatch.Draw(_sprite, _position, new Rectangle(0, 0, _size, _size), Color.White);
    }

    public void Kill()
    {
        IsAlive = false;
    }
}