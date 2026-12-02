using System.Text.RegularExpressions;

namespace day14;

public static partial class Program
{
    public const int Width = 101;
    public const int Height = 103;

    public readonly record struct Robot(int X, int Y, int Vx, int Vy);

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Length > 0).ToList();

        var part1 = SafetyFactor1(lines, Width, Height, seconds: 100);
        Console.WriteLine(part1);

        var part2 = EasterEgg2(lines, Width, Height);
        Console.WriteLine(part2);

        if (Environment.GetCommandLineArgs().Contains("--show"))
            Console.WriteLine(Render(ParseRobots(lines), Width, Height, part2));
    }

    /// <summary>
    /// Finds the first second at which most robots bunch together into a picture.
    /// </summary>
    /// <remarks>
    /// x positions repeat every <paramref name="width"/> seconds and y positions every
    /// <paramref name="height"/> seconds, and the two move independently. When the robots form a
    /// picture, both spreads are unusually small. So this finds the second within one x period
    /// where the variance of x is lowest, and likewise for y, then combines the two with the
    /// Chinese remainder theorem into the single second below width * height that matches both.
    /// Width and height must have no common factor (101 and 103 are both prime).
    /// </remarks>
    public static int EasterEgg2(List<string> lines, int width, int height)
    {
        var robots = ParseRobots(lines);

        var bestX = Enumerable.Range(0, width)
            .MinBy(t => Variance(robots.Select(r => (double)PositionAfter(r, width, height, t).X)));
        var bestY = Enumerable.Range(0, height)
            .MinBy(t => Variance(robots.Select(r => (double)PositionAfter(r, width, height, t).Y)));

        return ChineseRemainder(bestX, width, bestY, height);
    }

    /// <summary>
    /// Returns the smallest t >= 0 with t % m1 == r1 and t % m2 == r2 (m1 and m2 must be coprime).
    /// </summary>
    public static int ChineseRemainder(int r1, int m1, int r2, int m2)
    {
        for (var t = r1; t < m1 * m2; t += m1)
            if (t % m2 == r2)
                return t;

        throw new ArgumentException($"{m1} and {m2} must have no common factor.");
    }

    /// <summary>Draws the robots after <paramref name="seconds"/>: '#' where at least one robot is.</summary>
    public static string Render(List<Robot> robots, int width, int height, int seconds)
    {
        var grid = Enumerable.Range(0, height).Select(_ => new char[width]).ToArray();
        foreach (var row in grid) Array.Fill(row, '.');

        foreach (var robot in robots)
        {
            var (x, y) = PositionAfter(robot, width, height, seconds);
            grid[y][x] = '#';
        }

        return string.Join(Environment.NewLine, grid.Select(row => new string(row)));
    }

    private static double Variance(IEnumerable<double> values)
    {
        var list = values.ToList();
        var mean = list.Average();
        return list.Sum(v => (v - mean) * (v - mean)) / list.Count;
    }

    /// <summary>
    /// Moves every robot <paramref name="seconds"/> seconds in a straight line, wrapping around
    /// the edges, then counts the robots in each quadrant. Robots exactly on the middle row or
    /// column don't count. Returns the product of the four quadrant counts.
    /// </summary>
    public static long SafetyFactor1(List<string> lines, int width, int height, int seconds)
    {
        var midX = width / 2;
        var midY = height / 2;
        var quadrants = new long[4];

        foreach (var robot in ParseRobots(lines))
        {
            var (x, y) = PositionAfter(robot, width, height, seconds);
            if (x == midX || y == midY) continue;

            var quadrant = (x < midX ? 0 : 1) + (y < midY ? 0 : 2);
            quadrants[quadrant]++;
        }

        return quadrants.Aggregate(1L, (product, count) => product * count);
    }

    /// <summary>
    /// Where a robot is after <paramref name="seconds"/>. Because of the wrapping, that's just
    /// start + velocity * seconds, taken modulo the size of the space (kept non-negative).
    /// </summary>
    public static (int X, int Y) PositionAfter(Robot robot, int width, int height, int seconds)
    {
        var x = Mod(robot.X + (long)robot.Vx * seconds, width);
        var y = Mod(robot.Y + (long)robot.Vy * seconds, height);
        return (x, y);
    }

    public static List<Robot> ParseRobots(List<string> lines)
    {
        return lines
            .Select(line =>
            {
                var n = NumberRegex().Matches(line).Select(m => int.Parse(m.Value)).ToArray();
                if (n.Length != 4)
                    throw new FormatException($"Expected 'p=x,y v=x,y' but got '{line}'.");
                return new Robot(n[0], n[1], n[2], n[3]);
            })
            .ToList();
    }

    private static int Mod(long value, int modulus) => (int)(((value % modulus) + modulus) % modulus);

    [GeneratedRegex(@"-?\d+")]
    private static partial Regex NumberRegex();
}
