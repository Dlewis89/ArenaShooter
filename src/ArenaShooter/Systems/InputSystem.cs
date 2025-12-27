using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace ArenaShooter;

class InputSystem
{
    public Vector2 Movement { get; private set; }
    public Vector2 AimDirection { get; private set; }
    public bool FireRequested { get; private set; }
    public bool ExitRequested { get; private set; }

    public void Update(Vector2 playerPosition)
    {
        var movement = Vector2.Zero;
        FireRequested = false;
        ExitRequested = false;

        var keyboard = Keyboard.GetState();
        var mouse = Mouse.GetState();

        if (keyboard.IsKeyDown(Keys.A)) movement.X -= 1;

        if (keyboard.IsKeyDown(Keys.D)) movement.X += 1;

        if (keyboard.IsKeyDown(Keys.W)) movement.Y -= 1;

        if (keyboard.IsKeyDown(Keys.S)) movement.Y += 1;

        if (movement != Vector2.Zero) movement.Normalize();

        var mousePosition = new Vector2(mouse.X, mouse.Y);
        var aim = mousePosition - playerPosition;

        if (aim != Vector2.Zero) aim.Normalize();

        if (mouse.LeftButton == ButtonState.Pressed) FireRequested = true;

        if (keyboard.IsKeyDown(Keys.Escape)) ExitRequested = true;

        Movement = movement;
        AimDirection = aim;
            
    }
}