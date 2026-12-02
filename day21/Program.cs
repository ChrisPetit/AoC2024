namespace day21;

public static class Program
{
    // Button positions as (column, row). The gap is the one position with no button.
    private static readonly Dictionary<char, (int X, int Y)> NumericKeypad = new()
    {
        ['7'] = (0, 0), ['8'] = (1, 0), ['9'] = (2, 0),
        ['4'] = (0, 1), ['5'] = (1, 1), ['6'] = (2, 1),
        ['1'] = (0, 2), ['2'] = (1, 2), ['3'] = (2, 2),
                        ['0'] = (1, 3), ['A'] = (2, 3)
    };
    private static readonly (int X, int Y) NumericGap = (0, 3);

    private static readonly Dictionary<char, (int X, int Y)> DirectionalKeypad = new()
    {
                        ['^'] = (1, 0), ['A'] = (2, 0),
        ['<'] = (0, 1), ['v'] = (1, 1), ['>'] = (2, 1)
    };
    private static readonly (int X, int Y) DirectionalGap = (0, 0);

    public static void Main()
    {
        var codes = File.ReadAllLines("input.txt").Select(l => l.Trim()).Where(l => l.Length > 0).ToList();

        var part1 = SumOfComplexities1(codes);
        Console.WriteLine(part1);

        var part2 = SumOfComplexities2(codes);
        Console.WriteLine(part2);
    }

    /// <summary>Same as part 1, but with 25 robot-operated directional keypads in the chain.</summary>
    public static long SumOfComplexities2(List<string> codes) => SumOfComplexities(codes, robotDirectionalKeypads: 25);

    /// <summary>
    /// Sum over all codes of (fewest presses on my keypad) * (numeric part of the code), with two
    /// robot-operated directional keypads between me and the robot at the door.
    /// </summary>
    public static long SumOfComplexities1(List<string> codes) => SumOfComplexities(codes, robotDirectionalKeypads: 2);

    public static long SumOfComplexities(List<string> codes, int robotDirectionalKeypads) =>
        codes.Sum(code => ShortestPresses(code, robotDirectionalKeypads) * long.Parse(code.TrimEnd('A')));

    /// <summary>
    /// The fewest buttons I have to press so that the door robot types <paramref name="code"/>,
    /// with <paramref name="robotDirectionalKeypads"/> robot-operated directional keypads in between.
    /// </summary>
    /// <remarks>
    /// Every press on a keypad starts and ends with the keypad's controller pointing at A, so the
    /// cost of one move (from button a to button b, then pressing b) can be worked out on its own,
    /// and the total is the sum of those moves. For each move there are at most two sensible routes:
    /// all horizontal moves first, or all vertical moves first (zig-zagging only adds presses one
    /// layer up), minus any route that crosses the gap. Which of the two is cheaper depends on the
    /// layers above, so both are costed recursively and the cheaper one is kept. The cost of a move
    /// at a given depth is memoised, which keeps this fast even for many layers.
    /// </remarks>
    public static long ShortestPresses(string code, int robotDirectionalKeypads)
    {
        var memo = new Dictionary<(char From, char To, int Depth), long>();

        long total = 0;
        var current = 'A';
        foreach (var button in code)
        {
            total += Routes(NumericKeypad, NumericGap, current, button)
                .Min(route => TypeOnDirectional(route, robotDirectionalKeypads, memo));
            current = button;
        }

        return total;
    }

    // Presses I need so that `sequence` gets typed on a directional keypad that sits `depth`
    // robot layers away from me. Depth 0 is my own keypad: I just press the buttons.
    private static long TypeOnDirectional(string sequence, int depth, Dictionary<(char, char, int), long> memo)
    {
        if (depth == 0) return sequence.Length;

        long total = 0;
        var current = 'A';
        foreach (var button in sequence)
        {
            var key = (current, button, depth);
            if (!memo.TryGetValue(key, out var cost))
            {
                cost = Routes(DirectionalKeypad, DirectionalGap, current, button)
                    .Min(route => TypeOnDirectional(route, depth - 1, memo));
                memo[key] = cost;
            }

            total += cost;
            current = button;
        }

        return total;
    }

    /// <summary>
    /// The candidate button sequences (ending in A) to move from <paramref name="from"/> to
    /// <paramref name="to"/> and press it: horizontal first and/or vertical first, never over the gap.
    /// </summary>
    public static List<string> Routes(Dictionary<char, (int X, int Y)> keypad, (int X, int Y) gap, char from, char to)
    {
        var (fx, fy) = keypad[from];
        var (tx, ty) = keypad[to];

        var horizontal = new string(tx > fx ? '>' : '<', Math.Abs(tx - fx));
        var vertical = new string(ty > fy ? 'v' : '^', Math.Abs(ty - fy));

        var routes = new List<string>();
        if ((tx, fy) != gap) routes.Add(horizontal + vertical + "A"); // corner at (tx, fy)
        if ((fx, ty) != gap) routes.Add(vertical + horizontal + "A"); // corner at (fx, ty)

        return routes.Distinct().ToList();
    }
}
