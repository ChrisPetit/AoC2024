namespace day16;

public static class Program
{
    private const int StepCost = 1;
    private const int TurnCost = 1000;

    // East, South, West, North: turning clockwise is +1, counterclockwise is +3 (mod 4).
    private static readonly (int Dx, int Dy)[] Directions = [(1, 0), (0, 1), (-1, 0), (0, -1)];
    private const int East = 0;

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Length > 0).ToList();

        var part1 = LowestScore1(lines);
        Console.WriteLine(part1);

        var part2 = BestPathTiles2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// Counts the tiles (S and E included) that lie on at least one best path from S to E.
    /// </summary>
    /// <remarks>
    /// Runs the search twice: forwards from S (facing East), and backwards from E (any facing
    /// direction, stepping in reverse). A position is on some best path exactly when
    /// "best score from S to here" + "best score from here to E" equals the overall lowest score.
    /// The answer is the number of distinct tiles with at least one such position.
    /// </remarks>
    public static int BestPathTiles2(List<string> lines)
    {
        var (startX, startY) = Find(lines, 'S');
        var (endX, endY) = Find(lines, 'E');

        var fromStart = ShortestScores(lines, startX, startY);
        var lowest = Enumerable.Range(0, Directions.Length)
            .Select(dir => fromStart.GetValueOrDefault((endX, endY, dir), long.MaxValue))
            .Min();

        var endStates = Enumerable.Range(0, Directions.Length)
            .Where(dir => fromStart.GetValueOrDefault((endX, endY, dir), long.MaxValue) == lowest)
            .Select(dir => (endX, endY, dir));
        var toEnd = Dijkstra(lines, endStates, reverse: true);

        return fromStart
            .Where(kv => toEnd.TryGetValue(kv.Key, out var rest) && kv.Value + rest == lowest)
            .Select(kv => (kv.Key.X, kv.Key.Y))
            .Distinct()
            .Count();
    }

    /// <summary>
    /// The reindeer starts on S facing East. A step forward costs 1 and a 90-degree turn costs
    /// 1000. Returns the lowest score with which it can reach E.
    /// </summary>
    public static long LowestScore1(List<string> lines)
    {
        var (startX, startY) = Find(lines, 'S');
        var (endX, endY) = Find(lines, 'E');

        var best = ShortestScores(lines, startX, startY);

        return Enumerable.Range(0, Directions.Length)
            .Select(dir => best.GetValueOrDefault((endX, endY, dir), long.MaxValue))
            .Min();
    }

    /// <summary>
    /// Dijkstra's algorithm over states (x, y, facing direction). From each state the reindeer can
    /// step forward (cost 1) or turn left or right (cost 1000). Returns the lowest score for every
    /// reachable state.
    /// </summary>
    public static Dictionary<(int X, int Y, int Dir), long> ShortestScores(List<string> lines, int startX, int startY) =>
        Dijkstra(lines, [(startX, startY, East)], reverse: false);

    /// <summary>
    /// Dijkstra from one or more start states. With <paramref name="reverse"/> set, steps go
    /// backwards (the reindeer keeps facing the same way but moves to the tile behind it), which
    /// gives the lowest score from each state to the start states instead of from them.
    /// </summary>
    private static Dictionary<(int X, int Y, int Dir), long> Dijkstra(
        List<string> lines, IEnumerable<(int X, int Y, int Dir)> starts, bool reverse)
    {
        var best = new Dictionary<(int X, int Y, int Dir), long>();
        var queue = new PriorityQueue<(int X, int Y, int Dir), long>();

        foreach (var start in starts)
        {
            best[start] = 0;
            queue.Enqueue(start, 0);
        }

        while (queue.TryDequeue(out var state, out var score))
        {
            if (score > best[state]) continue; // an outdated queue entry

            var (x, y, dir) = state;
            var (dx, dy) = Directions[dir];
            if (reverse)
            {
                dx = -dx;
                dy = -dy;
            }

            if (lines[y + dy][x + dx] != '#')
                Relax((x + dx, y + dy, dir), score + StepCost);

            Relax((x, y, (dir + 1) % 4), score + TurnCost);
            Relax((x, y, (dir + 3) % 4), score + TurnCost);
        }

        return best;

        void Relax((int X, int Y, int Dir) next, long score)
        {
            if (best.TryGetValue(next, out var known) && known <= score) return;
            best[next] = score;
            queue.Enqueue(next, score);
        }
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
