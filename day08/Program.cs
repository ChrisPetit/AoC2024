namespace day08;

public static class Program
{
    private readonly struct Point(int x, int y) : IEquatable<Point>
    {
        public int X { get; } = x;
        public int Y { get; } = y;
        public bool Equals(Point other) => X == other.X && Y == other.Y;
        public override bool Equals(object? obj) => obj is Point p && Equals(p);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X},{Y})";
    }

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = ResonantCollinearity1(lines);
        Console.WriteLine(part1);

        var part2 = ResonantCollinearity2(lines);
        Console.WriteLine(part2);
    }

    public static int ResonantCollinearity1(List<string> lines)
    {
        var rows = lines.Count;
        var cols = lines[0].Length;

        var map = new Dictionary<char, List<Point>>();
        for (var y = 0; y < rows; y++)
        {
            if (lines[y].Length != cols)
                throw new ArgumentException("All lines must have same length.");

            for (var x = 0; x < cols; x++)
            {
                var c = lines[y][x];
                if (c == '.') continue;
                if (!map.TryGetValue(c, out var list))
                {
                    list = [];
                    map[c] = list;
                }

                list.Add(new Point(x, y));
            }
        }

        var antinodes = new HashSet<Point>();

        foreach (var kv in map)
        {
            var positions = kv.Value;
            var n = positions.Count;
            if (n < 2) continue;

            for (var i = 0; i < n; i++)
            {
                var p = positions[i];
                for (var j = i + 1; j < n; j++)
                {
                    var q = positions[j];

                    var ax1 = 2 * p.X - q.X;
                    var ay1 = 2 * p.Y - q.Y;
                    if (ax1 >= 0 && ax1 < cols && ay1 >= 0 && ay1 < rows)
                        antinodes.Add(new Point(ax1, ay1));

                    var ax2 = 2 * q.X - p.X;
                    var ay2 = 2 * q.Y - p.Y;
                    if (ax2 >= 0 && ax2 < cols && ay2 >= 0 && ay2 < rows)
                        antinodes.Add(new Point(ax2, ay2));
                }
            }
        }

        return antinodes.Count;
    }

    public static int ResonantCollinearity2(List<string> lines)
    {
        var rows = lines.Count;
        var cols = lines[0].Length;

        var map = new Dictionary<char, List<Point>>();
        for (var y = 0; y < rows; y++)
        {
            if (lines[y].Length != cols)
                throw new ArgumentException("All lines must have same length.");

            for (var x = 0; x < cols; x++)
            {
                var c = lines[y][x];
                if (c == '.') continue;
                if (!map.TryGetValue(c, out var list))
                {
                    list = [];
                    map[c] = list;
                }

                list.Add(new Point(x, y));
            }
        }

        var antinodes = new HashSet<Point>();

        foreach (var kv in map)
        {
            var positions = kv.Value;
            var n = positions.Count;
            if (n < 2) continue;

            for (var i = 0; i < n; i++)
            {
                var p = positions[i];
                for (var j = i + 1; j < n; j++)
                {
                    var q = positions[j];

                    var dx = q.X - p.X;
                    var dy = q.Y - p.Y;
                    var g = Gcd(Math.Abs(dx), Math.Abs(dy));
                    var stepX = dx / g;
                    var stepY = dy / g;

                    // walk in direction from p through q and beyond
                    var x = p.X;
                    var y = p.Y;
                    while (x >= 0 && x < cols && y >= 0 && y < rows)
                    {
                        antinodes.Add(new Point(x, y));
                        x += stepX;
                        y += stepY;
                    }

                    // walk in opposite direction from p
                    x = p.X - stepX;
                    y = p.Y - stepY;
                    while (x >= 0 && x < cols && y >= 0 && y < rows)
                    {
                        antinodes.Add(new Point(x, y));
                        x -= stepX;
                        y -= stepY;
                    }
                }
            }
        }

        return antinodes.Count;
    }

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            var t = b;
            b = a % b;
            a = t;
        }

        return a;
    }
}