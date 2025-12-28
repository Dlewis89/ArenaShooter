using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ArenaShooter;

class HUD
{
    private HealthBar _healthBar;

    public HUD(Player player, GraphicsDevice graphicsDevice)
    {
        _healthBar = new HealthBar(
            player,
            graphicsDevice,
            new Vector2(20, 20),
            new Point(200, 20)
        );
    }

    public void Update(GameTime gameTime)
    {
        _healthBar.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _healthBar.Draw(spriteBatch);
    }
}