using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArenaShooter;

class Player
{
    private int _health;

    private Vector2 _position;
    private float _speed;

    private Texture2D _sprite;

    private int _screenWidth;
    private int _screenHeight;

    public int MaxHealth { get; private set; }
    public bool IsAlive { get; private set; } = true;

    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, 32, 32);


    public Player(GraphicsDevice graphicsDevice, int screenWidth, int screenHeight)
    {
        _sprite = new Texture2D(graphicsDevice, 1, 1);
        _sprite.SetData(
        [
            Color.AliceBlue
        ]);
        _position = new Vector2(100, 100);
        _speed = 100;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        MaxHealth = 5;
        _health = MaxHealth;
    }

    public void Update(GameTime gameTime, Vector2 movement)
    {
        _position += movement * _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;

        _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - 32);
        _position.Y = MathHelper.Clamp(_position.Y, 0, _screenHeight - 32);
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sprite, _position, new Rectangle(0, 0, 32, 32), Color.White);
    }

    public Vector2 Position => _position;

    public void TakeDamage(int amount)
    {
        if (!IsAlive)
            return;

        _health -= amount;

        if(_health <= 0)
            Die();
    }

    private void Die()
    {
        IsAlive = false;
    }

}