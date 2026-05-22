using System;
using System.Collections.Generic;

namespace PackMan
{
    class Enemy
    {
        private readonly List<Enemy> _enemies;
        public int enemyX;
        public int enemyY;
        public EnemyType type;

        private static (int x, int y) _runnerScatter = (30, 1);

        public Enemy(int x, int y, EnemyType type)
        {
            enemyX = x;
            enemyY = y;
            this.type = type;
        }

        private (int x, int y) GetTarget(Map map, Player player)
        {
            int pX = player.packManX;
            int pY = player.packManY;

            switch (type)
            {
                //Moves directly towards packman
                case EnemyType.Chaser:
                    return (pX, pY);

                //Moves towards a point 4 units to the right of packman
                case EnemyType.Pointer:
                    return Clamp(map, pX + 4, pY);

                //Moves towards the midpoint between packman and the enemy
                case EnemyType.Complex:
                    return ((pX + enemyX) / 2, (pY + enemyY) / 2);

                //Moves away from packman if within 8 units, otherwise stays in place
                case EnemyType.Runer:
                    int distance = Math.Abs(pX - enemyX) + Math.Abs(pY - enemyY);
                    if (distance > 6)
                        return (pX, pY);
                    return _runnerScatter;

                //Default behavior is to move towards packman
                default:
                    return (pX, pY);
            }
        }

        public void MoveEnemies(Map map, Player player, List<Enemy> enemies)
        {
            var target = GetTarget(map, player);

            var path = Pathfinding.FindPathBFS(map, enemyX, enemyY, target.x, target.y);

            if (path.Count > 0)
            {
                int newX = path[0].x;
                int newY = path[0].y;

                if (!IsEnemyAt(newX, newY, enemies))
                {
                    enemyX = newX;
                    enemyY = newY;
                }
            }

        }

        private bool IsEnemyAt(int x, int y, List<Enemy> enemies)
        {
            foreach (var enemy in enemies)
            {
                if (enemy == this)
                    continue;

                if (enemy.enemyX == x && enemy.enemyY == y)
                    return true;
            }

            return false;
        }

        private static (int x, int y) Clamp(Map map, int x, int y)
        {
            int w = map.Width;
            int h = map.Height;

            x = Math.Max(0, Math.Min(w - 1, x));
            y = Math.Max(0, Math.Min(h - 1, y));

            return (x, y);
        }

        public void DrawEnemy()
        {
            Console.SetCursorPosition(enemyX, enemyY);

            switch (type)
            {
                case EnemyType.Chaser:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case EnemyType.Pointer:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case EnemyType.Complex:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
                case EnemyType.Runer:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
            }

            Console.Write("X");

        }
    }
}
