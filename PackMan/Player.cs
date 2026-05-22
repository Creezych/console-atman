using System;

namespace PackMan
{
    class Player
    {
        public int packManX;
        public int packManY;


        public Player(int x, int y)
        {
            packManX = x;
            packManY = y;
        }

        public void Move(ConsoleKeyInfo pressedKey, Map map)
        {
            int[] direction = { 0, 0 };

            if (pressedKey.Key == ConsoleKey.UpArrow) direction[1] = -1;
            else if (pressedKey.Key == ConsoleKey.DownArrow) direction[1] = 1;
            else if (pressedKey.Key == ConsoleKey.LeftArrow) direction[0] = -1;
            else if (pressedKey.Key == ConsoleKey.RightArrow) direction[0] = 1;

            int newX = packManX + direction[0];
            int newY = packManY + direction[1];

            if (map.IsWalkable(newX, newY))
            {
                packManX = newX;
                packManY = newY;
            }

        }

        public void DrawPackMan()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(packManX, packManY);
            Console.Write('@');
        }
    }
}
