using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class Enemy
{
    private int _health;
    public int MaxHealth { get; private set; }
    private Vector2 _position;
    private float _speed;
    private Texture2D _sprite;
    public bool IsAlive { get; private set; } = true;
    public Vector2 Position => _position;

    public Rectangle Bounds => new Rectangle((int)_position.X, (int) _position.Y, 28, 28);

    public Enemy(GraphicsDevice graphicsDevice, Vector2 spawnPosition)
    {
        _position = spawnPosition;
        _speed = 80f;

        MaxHealth = 3;
        _health = MaxHealth;

        _sprite = new Texture2D(graphicsDevice, 1, 1);
        _sprite.SetData([
            Color.Red
        ]);
    }

    public void Update(GameTime gameTime, Vector2 targetPosition)
    {
        var direction = targetPosition - _position;

        if (direction != Vector2.Zero)
            direction.Normalize();

        _position += direction * _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        float healthPercentage = (float)_health / MaxHealth;
        Color drawColor = Color.Lerp(Color.Black, Color.Red, healthPercentage);

        spriteBatch.Draw(_sprite, _position, new Rectangle(0, 0, 28, 28), drawColor);
    }

    public void TakeDamage(int amount)
    {
        _health -= amount;

        if(_health <= 0)
            Kill();
    }

    private void Kill()
    {
        IsAlive = false;
    }
}