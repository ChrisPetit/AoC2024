namespace day15;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = WarehouseWoes1(lines);
        Console.WriteLine(part1);
    }

    /// <summary>
    /// Runs the robot's moves on the warehouse map and returns the sum of the boxes' GPS
    /// coordinates (100 * row + column) afterwards.
    /// </summary>
    /// <remarks>
    /// For each move, look along the move direction past any boxes directly in front of the
    /// robot. If that row of boxes ends at a wall, nothing moves. If it ends at an empty tile,
    /// the whole row shifts by one, which is the same as moving the first box to that empty
    /// tile; then the robot steps forward.
    /// </remarks>
    public static long WarehouseWoes1(List<string> lines)
    {
        var (grid, moves) = Parse(lines);
        var (robotX, robotY) = FindRobot(grid);
        grid[robotY][robotX] = '.';

        foreach (var move in moves)
        {
            var (dx, dy) = Direction(move);

            var x = robotX + dx;
            var y = robotY + dy;
            while (grid[y][x] == 'O')
            {
                x += dx;
                y += dy;
            }

            if (grid[y][x] == '#') continue;

            // Empty tile at the end of the line: shift the boxes (if any) and step forward.
            var nextX = robotX + dx;
            var nextY = robotY + dy;
            if (x != nextX || y != nextY)
            {
                grid[y][x] = 'O';
                grid[nextY][nextX] = '.';
            }

            robotX = nextX;
            robotY = nextY;
        }

        return GpsSum(grid, 'O');
    }

    public static (char[][] Grid, string Moves) Parse(List<string> lines)
    {
        var mapLines = lines.TakeWhile(l => l.Trim().Length > 0).ToList();
        var moves = string.Concat(lines.Skip(mapLines.Count).Select(l => l.Trim()));

        var invalid = moves.FirstOrDefault(c => "^v<>".IndexOf(c) < 0);
        if (invalid != default)
            throw new FormatException($"Unexpected move character '{invalid}'.");

        return (mapLines.Select(l => l.ToCharArray()).ToArray(), moves);
    }

    public static long GpsSum(char[][] grid, char box)
    {
        long sum = 0;
        for (var y = 0; y < grid.Length; y++)
        for (var x = 0; x < grid[y].Length; x++)
            if (grid[y][x] == box)
                sum += 100L * y + x;

        return sum;
    }

    private static (int X, int Y) FindRobot(char[][] grid)
    {
        for (var y = 0; y < grid.Length; y++)
        for (var x = 0; x < grid[y].Length; x++)
            if (grid[y][x] == '@')
                return (x, y);

        throw new FormatException("The map has no robot (@).");
    }

    private static (int Dx, int Dy) Direction(char move) => move switch
    {
        '^' => (0, -1),
        'v' => (0, 1),
        '<' => (-1, 0),
        '>' => (1, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(move), move, "Unknown move.")
    };
}
