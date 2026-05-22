using System;
using System.Collections.Generic;
using System.Threading;

namespace PackMan
{
    class Game
    {
        private Map _map;
        private Player _player;
        private List<Enemy> _enemies;
        private Inventory _bag;
        private Random _random;
        private int _score;

        public Game()
        {
            _random = new Random();
            StartNewGame();
        }

        private void StartNewGame()
        {
            _map = new Map("map.txt");
            _player = new Player(1, 1);
            _bag = new Inventory(_map, 1);
            _enemies = new List<Enemy>();
            _score = 0;

            CreateEnemies();
        }

        public void Run()
        {
            ConsoleKeyInfo pressedKey = new ConsoleKeyInfo();

            while (true)
            {
                if (Console.KeyAvailable)
                    pressedKey = Console.ReadKey(true);

                Console.Clear();

                _player.Move(pressedKey, _map);

                char cell = _map.grid[_player.packManX, _player.packManY];

                if (cell == '.')
                {
                    _score++;
                    _map.grid[_player.packManX, _player.packManY] = ' ';
                }

                if (cell == '$')
                {
                    if (_bag.AddToInventory(cell))
                        _map.grid[_player.packManX, _player.packManY] = ' ';
                }

                if (cell == '&')
                    Win();

                foreach (var enemy in _enemies)
                    enemy.MoveEnemies(_map, _player, _enemies);

                CheckCollision(_player, _enemies);

                Draw();

                Score();

                Thread.Sleep(200);
            }
        }

        private void CheckCollision(Player player, List<Enemy> enemies)
        {
            foreach (var enemy in enemies)
            {
                if (player.packManX == enemy.enemyX && player.packManY == enemy.enemyY)
                {
                    GameOver();
                }
            }
        }

        private void Win()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.SetCursorPosition(5, 2);
            Console.WriteLine("YOU WIN!");

            Console.SetCursorPosition(5, 3);
            Console.WriteLine($"Final Score: {_score}");

            Console.SetCursorPosition(5, 4);
            Console.WriteLine($"Bag :{_bag.GetInventoryText()}");

            AskRestartOrExit();

        }

        private void Score()
        {
            Console.SetCursorPosition(_map.Width + 2, 0);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Score: {_score}");
        }


        private void GameOver()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;

            Console.SetCursorPosition(5, 2);
            Console.WriteLine("Game Over!");

            Console.SetCursorPosition(5, 3);
            Console.WriteLine($"Final Score: {_score}");

            Console.SetCursorPosition(5, 4);
            Console.WriteLine($"Bag :{_bag.GetInventoryText()}");

            AskRestartOrExit();
        }

        private EnemyType GetRandomEnemyType()
        {
            Array values = Enum.GetValues(typeof(EnemyType));
            return (EnemyType)values.GetValue(_random.Next(values.Length));
        }

        private void CreateEnemies()
        {
            _enemies.Clear();

            EnemyType firstEnemyType = GetRandomEnemyType();
            EnemyType secondEnemyType;

            do
            {
                secondEnemyType = GetRandomEnemyType();
            }
            while(secondEnemyType == firstEnemyType);

            EnemyType[] enemyTypes = { firstEnemyType, secondEnemyType };

            for (int i = 0; i < 2; i++)
            {
                int x;
                int y;

                do
                {
                    x = _random.Next(0, _map.Width);
                    y = _random.Next(0, _map.Height);
                }
                while (!CanSpawnEnemy(x, y));

                _enemies.Add(new Enemy(x, y, enemyTypes[i]));
            }
        }

        private bool CanSpawnEnemy(int x, int y)
        {
            if (_map.grid[x, y] != ' ')
                return false;
            
            int distance = Math.Abs(x - _player.packManX) + Math.Abs(y - _player.packManY);

            if(distance < 5)
                return false;

            if (x == _player.packManX && y == _player.packManY)
                return false;

            foreach (var enemy in _enemies)
            {
                if (enemy.enemyX == x && enemy.enemyY == y)
                    return false;
            }
            return true;
        }

        private void Draw()
        {
            _map.DrawMap();

            _player.DrawPackMan();

            _bag.DrawInventory();

            foreach (var enemy in _enemies)
            {
                enemy.DrawEnemy();
            }
        }

        private void AskRestartOrExit()
        {
            Console.SetCursorPosition(5, 6);
            Console.WriteLine("Press R to Restart or E to Exit");

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.R)
                {
                    StartNewGame();
                    Run();
                }

                if (key.Key == ConsoleKey.E)
                {
                    Environment.Exit(0);
                }
            }
        }
    }
}
