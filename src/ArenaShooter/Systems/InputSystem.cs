using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace ArenaShooter;

class InputSystem
{
    public Vector2 Movement { get; private set; }
    public bool ExitRequested { get; private set; }

    public void Update()
    {
        var movement = Vector2.Zero;
        ExitRequested = false;

        var keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.A))
            movement.X -= 1;

        if (keyboard.IsKeyDown(Keys.D))
            movement.X += 1;

        if (keyboard.IsKeyDown(Keys.W))
            movement.Y -= 1;
        

        if (keyboard.IsKeyDown(Keys.S))
            movement.Y += 1;

        if (movement != Vector2.Zero)
            movement.Normalize();

        if (keyboard.IsKeyDown(Keys.Escape))
            ExitRequested = true;

        Movement = movement;
            
    }
}