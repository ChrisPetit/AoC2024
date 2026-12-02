namespace day18;

public static class Program
{
    public const int Size = 71; // coordinates 0..70
    public const int FirstKilobyte = 1024;

    private static readonly (int Dx, int Dy)[] Directions = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Length > 0).ToList();

        var part1 = MinimumSteps1(lines, Size, FirstKilobyte);
        Console.WriteLine(part1);

        var part2 = FirstBlockingByte2(lines, Size);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// Returns the coordinates ("X,Y") of the first byte after which the exit can no longer be reached.
    /// </summary>
    /// <remarks>
    /// Bytes only ever get added, so once the exit is cut off it stays cut off. That makes
    /// "is the exit still reachable after n bytes?" true up to some point and false after it,
    /// so a binary search over n finds that point with about 12 path searches instead of
    /// one per byte.
    /// </remarks>
    public static string FirstBlockingByte2(List<string> lines, int size)
    {
        var bytes = ParseBytes(lines);

        bool Blocked(int count) => ShortestPath(bytes.Take(count).ToHashSet(), size) < 0;

        if (!Blocked(bytes.Count))
            throw new InvalidOperationException("The exit is still reachable after every byte has fallen.");

        // Find the smallest count for which the exit is blocked.
        var low = 0;              // not blocked (no bytes at all)
        var high = bytes.Count;   // blocked
        while (high - low > 1)
        {
            var mid = (low + high) / 2;
            if (Blocked(mid)) high = mid;
            else low = mid;
        }

        var (x, y) = bytes[high - 1];
        return $"{x},{y}";
    }

    /// <summary>
    /// Lets the first <paramref name="bytesFallen"/> bytes corrupt their coordinates, then returns
    /// the fewest steps (up, down, left, right) from (0,0) to (size-1, size-1), or -1 if the
    /// exit can't be reached.
    /// </summary>
    public static int MinimumSteps1(List<string> lines, int size, int bytesFallen)
    {
        var corrupted = ParseBytes(lines).Take(bytesFallen).ToHashSet();
        return ShortestPath(corrupted, size);
    }

    /// <summary>Breadth-first search from the top-left corner to the bottom-right corner.</summary>
    public static int ShortestPath(HashSet<(int X, int Y)> corrupted, int size)
    {
        var start = (0, 0);
        var exit = (size - 1, size - 1);
        if (corrupted.Contains(start) || corrupted.Contains(exit)) return -1;

        var steps = new Dictionary<(int X, int Y), int> { [start] = 0 };
        var queue = new Queue<(int X, int Y)>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == exit) return steps[current];

            foreach (var (dx, dy) in Directions)
            {
                var next = (X: current.X + dx, Y: current.Y + dy);
                if (next.X < 0 || next.X >= size || next.Y < 0 || next.Y >= size) continue;
                if (corrupted.Contains(next) || steps.ContainsKey(next)) continue;

                steps[next] = steps[current] + 1;
                queue.Enqueue(next);
            }
        }

        return -1;
    }

    public static List<(int X, int Y)> ParseBytes(List<string> lines)
    {
        return lines
            .Select(line =>
            {
                var parts = line.Split(',');
                if (parts.Length != 2)
                    throw new FormatException($"Expected 'X,Y' but got '{line}'.");
                return (int.Parse(parts[0]), int.Parse(parts[1]));
            })
            .ToList();
    }
}
