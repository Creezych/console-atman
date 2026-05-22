using System.Collections.Generic;

namespace PackMan
{
    class Pathfinding
    {

        public static List<(int x, int y)> FindPathBFS(Map map, int startX, int startY, int targetX, int targetY)
        {
            int width = map.Width;
            int height = map.Height;

            bool[,] visited = new bool[width, height];
            (int x, int y)[,] parent = new (int x, int y)[width, height];

            Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
            queue.Enqueue((startX, startY));
            visited[startX, startY] = true;

            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };

            bool found = false;

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.x == targetX && current.y == targetY)
                {
                    found = true;
                    break;
                }

                for (int i = 0; i < 4; i++)
                {
                    int nextX = current.x + dx[i];
                    int nextY = current.y + dy[i];

                    if (nextX >= 0 && nextY >= 0 && nextX < width && nextY < height && !visited[nextX, nextY] && map.grid[nextX, nextY] != '#')
                    {
                        visited[nextX, nextY] = true;
                        parent[nextX, nextY] = current;
                        queue.Enqueue((nextX, nextY));
                    }
                }
            }

            if (!found)
                return new List<(int x, int y)>();

            List<(int x, int y)> path = new List<(int x, int y)>();

            int cX = targetX;
            int cY = targetY;

            if (!visited[targetX, targetY] && map.grid[targetX, targetY] != '#')
                return path;

            while (!(cX == startX && cY == startY))
            {
                path.Add((cX, cY));
                var p = parent[cX, cY];
                cX = p.x;
                cY = p.y;
            }

            path.Reverse();
            return path;

        }
    }
}
