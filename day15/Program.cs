namespace day15;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = WarehouseWoes1(lines);
        Console.WriteLine(part1);

        var part2 = WarehouseWoes2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// Same moves, but on the widened warehouse where every box is two tiles wide ([]).
    /// Returns the sum of the boxes' GPS coordinates, measured to the left half ([) of each box.
    /// </summary>
    public static long WarehouseWoes2(List<string> lines)
    {
        var (grid, moves) = Parse(lines);
        var finalGrid = SimulateWide(Widen(grid), moves);
        return GpsSum(finalGrid, '[');
    }

    /// <summary>Doubles the map's width: # -> ##, O -> [], . -> .., @ -> @.</summary>
    public static char[][] Widen(char[][] grid)
    {
        return grid
            .Select(row => string.Concat(row.Select(tile => tile switch
            {
                '#' => "##",
                'O' => "[]",
                '.' => "..",
                '@' => "@.",
                _ => throw new FormatException($"Unexpected map tile '{tile}'.")
            })).ToCharArray())
            .ToArray();
    }

    /// <summary>
    /// Runs the moves on a widened map and returns the final map (the robot is still drawn as @).
    /// </summary>
    /// <remarks>
    /// A push can now fan out: moving up or down into half of a box also moves its other half,
    /// and that box may push two boxes in the next row. So this collects every tile that has to
    /// move, starting from the tile in front of the robot and adding both halves of every box it
    /// reaches. If any of them would move into a wall, nothing moves. Otherwise all collected
    /// tiles shift one step at once, followed by the robot.
    /// </remarks>
    public static char[][] SimulateWide(char[][] grid, string moves)
    {
        grid = grid.Select(row => (char[])row.Clone()).ToArray();
        var (robotX, robotY) = FindRobot(grid);

        foreach (var move in moves)
        {
            var (dx, dy) = Direction(move);
            var toMove = new List<(int X, int Y)> { (robotX, robotY) };
            var seen = new HashSet<(int X, int Y)> { (robotX, robotY) };
            var blocked = false;

            for (var i = 0; i < toMove.Count && !blocked; i++)
            {
                var (x, y) = toMove[i];
                var nx = x + dx;
                var ny = y + dy;

                switch (grid[ny][nx])
                {
                    case '#':
                        blocked = true;
                        break;
                    case '[':
                        if (seen.Add((nx, ny))) toMove.Add((nx, ny));
                        if (seen.Add((nx + 1, ny))) toMove.Add((nx + 1, ny));
                        break;
                    case ']':
                        if (seen.Add((nx, ny))) toMove.Add((nx, ny));
                        if (seen.Add((nx - 1, ny))) toMove.Add((nx - 1, ny));
                        break;
                }
            }

            if (blocked) continue;

            // Lift everything first, then put it down one step further, so tiles that move
            // into each other's old positions don't overwrite one another.
            var tiles = toMove.Select(p => (p.X, p.Y, Tile: grid[p.Y][p.X])).ToList();
            foreach (var (x, y, _) in tiles) grid[y][x] = '.';
            foreach (var (x, y, tile) in tiles) grid[y + dy][x + dx] = tile;

            robotX += dx;
            robotY += dy;
        }

        return grid;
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
