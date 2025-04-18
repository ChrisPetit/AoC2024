namespace day06
{
    public static class Program
    {
        public static void Main()
        {
            var map = File.ReadAllLines("input.txt");
            var part1Result = CalculateDistinctPositions(map);
            var part2Result = CalculateLoopPositions(map);
            Console.WriteLine(part1Result);
            Console.WriteLine(part2Result);
        }

        public static int CalculateDistinctPositions(string[] map)
        {
            var rows = map.Length;
            var cols = map[0].Length;
            int[] dx = { -1, 0, 1, 0 };
            int[] dy = { 0, 1, 0, -1 };
            var directionMap = new Dictionary<char, int>
            {
                { '^', 0 }, { '>', 1 }, { 'v', 2 }, { '<', 3 }
            };
            var (x, y, direction) = FindStartingPosition(map, directionMap);
            var visited = new HashSet<(int, int)> { (x, y) };

            while (true)
            {
                var nextX = x + dx[direction];
                var nextY = y + dy[direction];
                if (nextX < 0 || nextX >= rows || nextY < 0 || nextY >= cols) break;
                if (map[nextX][nextY] == '#')
                {
                    direction = (direction + 1) % 4;
                }
                else
                {
                    x = nextX;
                    y = nextY;
                    visited.Add((x, y));
                }
            }

            return visited.Count;
        }

        private static (int x, int y, int direction) FindStartingPosition(
            string[] map, Dictionary<char, int> directionMap)
        {
            for (var i = 0; i < map.Length; i++)
            {
                for (var j = 0; j < map[i].Length; j++)
                {
                    if (directionMap.TryGetValue(map[i][j], out var d))
                        return (i, j, d);
                }
            }
            throw new Exception("Starting position not found.");
        }

        public static int CalculateLoopPositions(string[] map)
        {
            var rows = map.Length;
            var cols = map[0].Length;
            int[] dx = { -1, 0, 1, 0 };
            int[] dy = { 0, 1, 0, -1 };
            var directionMap = new Dictionary<char, int>
            {
                { '^', 0 }, { '>', 1 }, { 'v', 2 }, { '<', 3 }
            };
            var (startX, startY, startDir) = FindStartingPosition(map, directionMap);
            var loopPositions = new HashSet<(int, int)>();

            // Try placing an obstruction in every '.' except the start
            for (var i = 0; i < rows; i++)
            {
                for (var j = 0; j < cols; j++)
                {
                    if (map[i][j] != '.' || i == startX && j == startY) continue;
                    var originalRow = map[i];
                    var rowChars = originalRow.ToCharArray();
                    rowChars[j] = '#';
                    map[i] = new string(rowChars);

                    if (DoesObstructionCauseLoop(map, startX, startY, startDir, dx, dy))
                    {
                        loopPositions.Add((i, j));
                    }

                    rowChars[j] = '.';
                    map[i] = new string(rowChars);
                }
            }

            return loopPositions.Count;
        }

        private static bool DoesObstructionCauseLoop(
            string[] map, int x, int y, int dir, int[] dx, int[] dy)
        {
            var visitedStates = new HashSet<(int, int, int)>();
            var rows = map.Length;
            var cols = map[0].Length;

            while (true)
            {
                if (!visitedStates.Add((x, y, dir))) return true;
                var nx = x + dx[dir];
                var ny = y + dy[dir];

                if (nx < 0 || nx >= rows || ny < 0 || ny >= cols) return false;
                if (map[nx][ny] == '#')
                {
                    dir = (dir + 1) % 4;
                }
                else
                {
                    x = nx;
                    y = ny;
                }
            }
        }
    }
}