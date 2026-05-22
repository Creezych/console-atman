using System;

namespace PackMan
{
    class Inventory
    {
        private readonly Map _map;
        private readonly Player _player;
        char[] bag = new char[1];

        public Inventory(Map map, int size)
        {
            _map = map;
            bag = new char[size];
        }

        public bool AddToInventory(char item)
        {
            for (int i = 0; i < bag.Length; i++)
            {
                if (bag[i] == '\0')
                {
                    bag[i] = item;
                    return true;
                }
            }

            char[] tepmBag = new char[bag.Length + 1];

            for (int i = 0; i < bag.Length; i++)
            {
                tepmBag[i] = bag[i];
            }

            tepmBag[tepmBag.Length - 1] = item;
            bag = tepmBag;
            return true;
        }

         public string GetInventoryText()
        {
            string inventoryText = "";

            for (int i = 0; i < bag.Length; i++)
            {
                char item = bag[i] == '\0' ? ' ' : bag[i];
                inventoryText += $" [{item}] ";
            }
            return inventoryText;
        }

        public void DrawInventory()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(_map.Width + 2, 2);
            Console.Write("Bag :");

            for (int i = 0; i < bag.Length; i++)
            {
                char item = bag[i] == '\0' ? ' ' : bag[i];
                Console.Write($" [{item}] ");
            }
        }
    }
}
