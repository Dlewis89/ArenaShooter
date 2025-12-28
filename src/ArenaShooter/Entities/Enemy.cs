using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class Enemy
{
    private int _health;
    public int MaxHealth { get; private set; }

    private Vector2 _knockbackVelocity;
    private const float _knockbackStrength = 300f;
    private const float _minVelocitySquared = 1f;
    private float _speed;
    private Texture2D _sprite;
    public bool IsAlive { get; private set; } = true;
    public Vector2 Position { get; private set; }

    public Rectangle Bounds => new Rectangle((int)Position.X, (int) Position.Y, 28, 28);

    public Enemy(GraphicsDevice graphicsDevice, Vector2 spawnPosition)
    {
        Position = spawnPosition;
        _speed = 80f;

        MaxHealth = 3;
        _health = MaxHealth;

        _sprite = new Texture2D(graphicsDevice, 1, 1);
        _sprite.SetData(new Color[] { Color. Red });
    }

    public void Update(GameTime gameTime, Vector2 targetPosition)
    {
        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;

        Position += _knockbackVelocity * dt;

        _knockbackVelocity *= 0.85f;

        if (_knockbackVelocity.LengthSquared() < _minVelocitySquared)
            _knockbackVelocity = Vector2.Zero;

        Vector2 direction = targetPosition - Position;

        if (direction != Vector2.Zero)
            direction.Normalize();

        Position += direction * _speed * dt;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        float healthPercentage = (float)_health / MaxHealth;
        Color drawColor = Color.Lerp(Color.Black, Color.Red, healthPercentage);

        spriteBatch.Draw(_sprite, Position, new Rectangle(0, 0, 28, 28), drawColor);
    }

    public void TakeDamage(int amount, Vector2 hitDirection)
    {
        if (!IsAlive)
            return;
        
        _health -= amount;

        if (hitDirection != Vector2.Zero)
            _knockbackVelocity = hitDirection * _knockbackStrength;

        if(_health <= 0)
            Kill();
    }

    public void Kill()
    {
        IsAlive = false;
    }
}