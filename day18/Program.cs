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
