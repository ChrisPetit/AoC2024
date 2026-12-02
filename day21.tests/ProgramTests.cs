namespace day21.tests;

public class ProgramTests
{
    private static readonly string[] Example = ["029A", "980A", "179A", "456A", "379A"];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.SumOfComplexities1(Example.ToList());
        Assert.Equal(126384, result);
    }

    // Shortest sequence lengths on my keypad, from the example sequences in the puzzle.
    [Theory]
    [InlineData("029A", 68)]
    [InlineData("980A", 60)]
    [InlineData("179A", 68)]
    [InlineData("456A", 64)]
    [InlineData("379A", 64)]
    public void TestShortestPressesPart1(string code, long expected)
    {
        Assert.Equal(expected, Program.ShortestPresses(code, robotDirectionalKeypads: 2));
    }

    // With no robot directional keypads, I type straight onto the door's keypad's controller:
    // 029A is <A^A>^^AvvvA (12 presses). With one robot keypad it's v<<A>>^A<A>AvA<^AA>A<vAAA>^A (28).
    [Theory]
    [InlineData(0, 12)]
    [InlineData(1, 28)]
    public void TestFewerLayersPart1(int robotDirectionalKeypads, long expected)
    {
        Assert.Equal(expected, Program.ShortestPresses("029A", robotDirectionalKeypads));
    }

    // Part 2 has no example answer. Instead, compare the solution, which only tries
    // "horizontal first" and "vertical first" for each move, with an independent version that
    // tries every possible ordering of the steps (avoiding the gap), at every layer count up to 25.
    [Theory]
    [InlineData("029A")]
    [InlineData("980A")]
    [InlineData("179A")]
    [InlineData("456A")]
    [InlineData("379A")]
    public void TestMatchesAllRoutesSearchPart2(string code)
    {
        for (var layers = 0; layers <= 25; layers++)
            Assert.Equal(AllRoutes.ShortestPresses(code, layers), Program.ShortestPresses(code, layers));
    }

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.SumOfComplexities2(Example.ToList());

        var expected = Example.Sum(code => AllRoutes.ShortestPresses(code, 25) * long.Parse(code.TrimEnd('A')));
        Assert.Equal(expected, result);
        Assert.True(result > 126384); // more layers can only mean more presses
    }

    /// <summary>Reference version that tries every ordering of the steps for each move.</summary>
    private static class AllRoutes
    {
        private static readonly Dictionary<char, (int X, int Y)> Numeric = new()
        {
            ['7'] = (0, 0), ['8'] = (1, 0), ['9'] = (2, 0),
            ['4'] = (0, 1), ['5'] = (1, 1), ['6'] = (2, 1),
            ['1'] = (0, 2), ['2'] = (1, 2), ['3'] = (2, 2),
            ['0'] = (1, 3), ['A'] = (2, 3)
        };

        private static readonly Dictionary<char, (int X, int Y)> Directional = new()
        {
            ['^'] = (1, 0), ['A'] = (2, 0),
            ['<'] = (0, 1), ['v'] = (1, 1), ['>'] = (2, 1)
        };

        public static long ShortestPresses(string code, int layers)
        {
            var memo = new Dictionary<(char, char, int), long>();
            return Sum(code, (a, b) => Routes(Numeric, a, b).Min(r => Type(r, layers, memo)));
        }

        private static long Type(string sequence, int depth, Dictionary<(char, char, int), long> memo)
        {
            if (depth == 0) return sequence.Length;
            return Sum(sequence, (a, b) =>
            {
                if (!memo.TryGetValue((a, b, depth), out var value))
                    memo[(a, b, depth)] = value = Routes(Directional, a, b).Min(r => Type(r, depth - 1, memo));
                return value;
            });
        }

        // Adds up the cost of each move, starting from A.
        private static long Sum(string buttons, Func<char, char, long> cost)
        {
            long total = 0;
            var from = 'A';
            foreach (var button in buttons)
            {
                total += cost(from, button);
                from = button;
            }
            return total;
        }

        // Every distinct ordering of the required steps that never touches a position without a button.
        private static List<string> Routes(Dictionary<char, (int X, int Y)> keypad, char from, char to)
        {
            var buttons = keypad.Values.ToHashSet();
            var (fx, fy) = keypad[from];
            var (tx, ty) = keypad[to];
            var steps = new string(tx > fx ? '>' : '<', Math.Abs(tx - fx)) + new string(ty > fy ? 'v' : '^', Math.Abs(ty - fy));

            var results = new HashSet<string>();
            Permute("", steps);
            return results.Select(r => r + "A").ToList();

            void Permute(string done, string left)
            {
                if (left.Length == 0)
                {
                    if (StaysOnButtons(done)) results.Add(done);
                    return;
                }
                for (var i = 0; i < left.Length; i++)
                    Permute(done + left[i], left.Remove(i, 1));
            }

            bool StaysOnButtons(string route)
            {
                var (x, y) = (fx, fy);
                foreach (var step in route)
                {
                    (x, y) = step switch { '>' => (x + 1, y), '<' => (x - 1, y), 'v' => (x, y + 1), _ => (x, y - 1) };
                    if (!buttons.Contains((x, y))) return false;
                }
                return true;
            }
        }
    }
}
