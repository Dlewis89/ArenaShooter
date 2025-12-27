using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ArenaShooter;

class Player
{
    private Vector2 _position;
    private float _speed;

    private Texture2D _sprite;

    private KeyboardState _currentKeyboardState;

    public Player(GraphicsDevice graphicsDevice)
    {
        _sprite = new Texture2D(graphicsDevice, 1, 1);
        _sprite.SetData(
        [
            Color.AliceBlue
        ]);
        _position = new Vector2(100, 100);
        _speed = 100;
    }

    public void Update(GameTime gameTime)
    {
        _currentKeyboardState = Keyboard.GetState();

        if (_currentKeyboardState.IsKeyDown(Keys.A))
        {
            _position.X -= _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;
        }

        if (_currentKeyboardState.IsKeyDown(Keys.D))
        {
            _position.X += _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;
        }

        if (_currentKeyboardState.IsKeyDown(Keys.W))
        {
            _position.Y -= _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;
        }

        if (_currentKeyboardState.IsKeyDown(Keys.S))
        {
            _position.Y += _speed * (float) gameTime.ElapsedGameTime.TotalSeconds;
        }
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sprite, _position, new Rectangle(0, 0, 32, 32), Color.White);
    }
}