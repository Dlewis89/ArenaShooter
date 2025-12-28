using System.Collections.Generic;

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
                    bullets[j].Kill();
                    enemies[i].TakeDamage(1);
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
                player.TakeDamage(1);
                enemy.Kill();
                break;
            }
        }
    }
}