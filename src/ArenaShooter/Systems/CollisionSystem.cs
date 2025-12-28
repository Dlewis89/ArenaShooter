using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Security.Cryptography;


namespace ArenaShooter;

class CollisionSystem
{
    public void HandleBulletEnemyCollision(IList<Bullet> bullets, IList<Enemy> enemies)
    {
        for (int j = bullets.Count - 1; j >= 0; j--)
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                if (bullets[j].Bounds.Intersects(enemies[i].Bounds))
                {
                    Vector2 direction = enemies[i].Position - bullets[j].Position;

                    if (direction != Vector2.Zero)
                        direction.Normalize();

                    bullets[j].Kill();
                    enemies[i].TakeDamage(1, direction);
                    break;
                }
            }
        }
    }

    public void HandleEnemyPlayerCollisions(Player player, IList<Enemy> enemies)
    {
        if (!player.IsAlive)
            return;

        foreach(var enemy in enemies)
        {
            if (enemy.Bounds.Intersects(player.Bounds))
            {
                Vector2 direction = player.Position - enemy.Position;

                if (direction != Vector2.Zero)
                    direction.Normalize();

                player.TakeDamage(1, direction);
                enemy.Kill();
                break;
            }
        }
    }
}