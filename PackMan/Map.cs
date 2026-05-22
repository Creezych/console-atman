using System;
using System.IO;

namespace PackMan
{
    class Map
    {
        public char[,] grid;
        public int Width { get; }
        public int Height { get; }

        public Map(string path)
        {
            grid = ReadMap(path);
            Width = grid.GetLength(0);
            Height = grid.GetLength(1);
        }

        public char Get(int x, int y)
        {
            if(x < 0 || y < 0 || x >= Width || y >= Height)
                return '#';

            return grid[x, y];
        }
        private char[,] ReadMap(string path)
        {
            string[] file = File.ReadAllLines("Maps/map.txt");

            char[,] map = new char[GetMaxLengthOfLine(file), file.Length];

            for (int x = 0; x < map.GetLength(0); x++)
                for (int y = 0; y < map.GetLength(1); y++)
                    if(x < file[y].Length)
                        map[x, y] = file[y][x];
                    else
                        map[x, y] = ' ';
            return map;
        }


        private int GetMaxLengthOfLine(string[] lines)
        {
            int maxLength = lines[0].Length;

            foreach (var line in lines)
                if (line.Length > maxLength)
                    maxLength = line.Length;

            return maxLength;
        }

        public void DrawMap()
        {
            Console.ForegroundColor = ConsoleColor.Blue;

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Console.Write(grid[x, y]);
                }
                Console.Write("\n");
            }
        }

        public bool IsWalkable(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return false;

            char cell = grid[x, y];

            return cell == ' ' || cell == '.' || cell == '&' || cell == '$';
        }
    }
}