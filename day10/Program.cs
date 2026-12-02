namespace day10;

public static class Program
{
    private static readonly (int Dx, int Dy)[] Directions = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Length > 0).ToList();

        var part1 = TrailheadScores1(lines);
        Console.WriteLine(part1);

        var part2 = TrailheadRatings2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// A trailhead's rating is the number of distinct hiking trails starting there.
    /// Counts trails per tile from the top down: every 9 ends exactly one trail, and a
    /// tile of height h has as many trails as its height h+1 neighbours combined.
    /// Returns the sum of the trail counts on all 0 tiles.
    /// </summary>
    public static long TrailheadRatings2(List<string> lines)
    {
        var rows = lines.Count;
        var cols = lines[0].Length;
        var trails = new long[rows, cols];

        for (var height = '9'; height >= '0'; height--)
        {
            for (var y = 0; y < rows; y++)
            {
                for (var x = 0; x < cols; x++)
                {
                    if (lines[y][x] != height) continue;
                    if (height == '9')
                    {
                        trails[y, x] = 1;
                        continue;
                    }

                    foreach (var (dx, dy) in Directions)
                    {
                        var nx = x + dx;
                        var ny = y + dy;
                        if (nx < 0 || nx >= cols || ny < 0 || ny >= rows) continue;
                        if (lines[ny][nx] == height + 1)
                            trails[y, x] += trails[ny, nx];
                    }
                }
            }
        }

        long total = 0;
        for (var y = 0; y < rows; y++)
        for (var x = 0; x < cols; x++)
            if (lines[y][x] == '0')
                total += trails[y, x];

        return total;
    }

    /// <summary>
    /// A hiking trail starts at height 0, ends at height 9 and climbs exactly 1 per
    /// orthogonal step. A trailhead's score is the number of distinct 9s it can reach.
    /// Returns the sum of all trailhead scores. Non-digit tiles are impassable.
    /// </summary>
    public static int TrailheadScores1(List<string> lines)
    {
        var rows = lines.Count;
        var cols = lines[0].Length;
        var total = 0;

        for (var y = 0; y < rows; y++)
        {
            for (var x = 0; x < cols; x++)
            {
                if (lines[y][x] != '0') continue;
                total += ReachableNines(lines, x, y);
            }
        }

        return total;
    }

    private static int ReachableNines(List<string> lines, int startX, int startY)
    {
        var rows = lines.Count;
        var cols = lines[0].Length;

        var visited = new HashSet<(int X, int Y)> { (startX, startY) };
        var stack = new Stack<(int X, int Y)>();
        stack.Push((startX, startY));
        var nines = 0;

        while (stack.Count > 0)
        {
            var (x, y) = stack.Pop();
            var height = lines[y][x];
            if (height == '9')
            {
                nines++;
                continue;
            }

            foreach (var (dx, dy) in Directions)
            {
                var nx = x + dx;
                var ny = y + dy;
                if (nx < 0 || nx >= cols || ny < 0 || ny >= rows) continue;
                if (lines[ny][nx] != height + 1) continue;
                if (visited.Add((nx, ny)))
                    stack.Push((nx, ny));
            }
        }

        return nines;
    }
}
