using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArenaShooter;

class Player
{
    private KnockbackReceiver _knockback = new KnockbackReceiver();
    private int _health;
    private bool _isInvulnerable;
    private float _invulnerabilityTimer;
    private const float InvulnerabilityDuration = 0.5f;
    private Vector2 _position;
    private float _speed;

    private Texture2D _sprite;

    private int _screenWidth;
    private int _screenHeight;

    public int Health => _health;

    public int MaxHealth { get; private set; }
    public bool IsAlive { get; private set; } = true;

    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, 32, 32);

    public bool IsVulnerable => _isInvulnerable;


    public Player(GraphicsDevice graphicsDevice, int screenWidth, int screenHeight)
    {
        _sprite = new Texture2D(graphicsDevice, 1, 1);
        _sprite.SetData(new Color[] { Color.AliceBlue });
        _position = new Vector2(100, 100);
        _speed = 100;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        MaxHealth = 5;
        _health = MaxHealth;
    }

    public void Update(GameTime gameTime, Vector2 movement)
    {
        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;

        _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - 32);
        _position.Y = MathHelper.Clamp(_position.Y, 0, _screenHeight - 32);

        if (_isInvulnerable)
        {
            _invulnerabilityTimer -= dt;

            if (_invulnerabilityTimer <= 0)
                _isInvulnerable = false;
        }

        _position += _knockback.Update(dt);

        _position += movement * _speed * dt;

    }
    public void Draw(SpriteBatch spriteBatch)
    {
        Color drawColor = _isInvulnerable ? Color.Red * 0.6f : Color.White;
        spriteBatch.Draw(_sprite, _position, new Rectangle(0, 0, 32, 32), drawColor);
    }

    public Vector2 Position => _position;

    public void TakeDamage(int amount, Vector2 hitDirection)
    {
        TakeDamage(amount, hitDirection, _knockback.Strength);
    }

    public void TakeDamage(int amount, Vector2 hitDirection, float knockbackStrength)
    {
        if (!IsAlive || _isInvulnerable)
            return;

        _health -= amount;

        _isInvulnerable = true;
        _invulnerabilityTimer = InvulnerabilityDuration;

        _knockback.Apply(hitDirection, knockbackStrength);

        if(_health <= 0)
            Die();
    }

    private void Die()
    {
        IsAlive = false;
    }

}