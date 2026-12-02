namespace day20;

public static class Program
{
    private static readonly (int Dx, int Dy)[] Directions = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Length > 0).ToList();

        var part1 = CountCheats1(lines, minimumSaving: 100);
        Console.WriteLine(part1);

        var part2 = CountCheats2(lines, minimumSaving: 100);
        Console.WriteLine(part2);
    }

    /// <summary>Counts the 2-picosecond cheats that save at least <paramref name="minimumSaving"/> picoseconds.</summary>
    public static int CountCheats1(List<string> lines, int minimumSaving) =>
        CountCheats(lines, maxCheatLength: 2, minimumSaving);

    /// <summary>Counts the cheats of up to 20 picoseconds that save at least <paramref name="minimumSaving"/> picoseconds.</summary>
    public static int CountCheats2(List<string> lines, int minimumSaving) =>
        CountCheats(lines, maxCheatLength: 20, minimumSaving);

    private static int CountCheats(List<string> lines, int maxCheatLength, int minimumSaving) =>
        CheatSavings(lines, maxCheatLength)
            .Where(kv => kv.Key >= minimumSaving)
            .Sum(kv => kv.Value);

    /// <summary>
    /// For every cheat of at most <paramref name="maxCheatLength"/> moves, works out how many
    /// picoseconds it saves. Returns how many cheats save each amount (only savings above 0).
    /// </summary>
    /// <remarks>
    /// A cheat is identified by its start and end tile, both on the track. While cheating, walls
    /// don't matter, so the quickest way from start to end is the Manhattan distance |dx| + |dy|.
    /// With the time from S to every tile and from every tile to E (two breadth-first searches),
    /// the race time with a cheat from a to b is fromStart[a] + distance(a, b) + toEnd[b], and the
    /// saving is the normal fastest time minus that.
    /// </remarks>
    public static Dictionary<int, int> CheatSavings(List<string> lines, int maxCheatLength)
    {
        var start = Find(lines, 'S');
        var end = Find(lines, 'E');

        var fromStart = Distances(lines, start);
        var toEnd = Distances(lines, end);
        var fastest = fromStart[end];

        var savings = new Dictionary<int, int>();
        foreach (var (a, timeToA) in fromStart)
        {
            for (var dy = -maxCheatLength; dy <= maxCheatLength; dy++)
            {
                var remaining = maxCheatLength - Math.Abs(dy);
                for (var dx = -remaining; dx <= remaining; dx++)
                {
                    var b = (X: a.X + dx, Y: a.Y + dy);
                    if (!toEnd.TryGetValue(b, out var timeFromB)) continue; // wall or off the map

                    var saving = fastest - (timeToA + Math.Abs(dx) + Math.Abs(dy) + timeFromB);
                    if (saving > 0)
                        savings[saving] = savings.GetValueOrDefault(saving) + 1;
                }
            }
        }

        return savings;
    }

    /// <summary>Breadth-first search over the track; returns the number of moves to each reachable tile.</summary>
    private static Dictionary<(int X, int Y), int> Distances(List<string> lines, (int X, int Y) from)
    {
        var distances = new Dictionary<(int X, int Y), int> { [from] = 0 };
        var queue = new Queue<(int X, int Y)>();
        queue.Enqueue(from);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var (dx, dy) in Directions)
            {
                var next = (X: current.X + dx, Y: current.Y + dy);
                if (next.Y < 0 || next.Y >= lines.Count || next.X < 0 || next.X >= lines[next.Y].Length) continue;
                if (lines[next.Y][next.X] == '#' || distances.ContainsKey(next)) continue;

                distances[next] = distances[current] + 1;
                queue.Enqueue(next);
            }
        }

        return distances;
    }

    private static (int X, int Y) Find(List<string> lines, char tile)
    {
        for (var y = 0; y < lines.Count; y++)
        {
            var x = lines[y].IndexOf(tile);
            if (x >= 0) return (x, y);
        }

        throw new FormatException($"The map has no '{tile}' tile.");
    }
}
