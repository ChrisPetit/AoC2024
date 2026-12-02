namespace day20.tests;

public class ProgramTests
{
    private static readonly string[] Example =
    [
        "###############",
        "#...#...#.....#",
        "#.#.#.#.#.###.#",
        "#S#...#.#.#...#",
        "#######.#.#.###",
        "#######.#.#...#",
        "#######.#.###.#",
        "###..E#...#...#",
        "###.#######.###",
        "#...###...#...#",
        "#.#####.#.###.#",
        "#.#...#.#.#...#",
        "#.#.#.#.#.#.###",
        "#...#...#...###",
        "###############"
    ];

    // The full list of 2-picosecond cheats in the example, grouped by how much they save.
    [Fact]
    public void TestCheatSavingsPart1()
    {
        var expected = new Dictionary<int, int>
        {
            [2] = 14, [4] = 14, [6] = 2, [8] = 4, [10] = 2, [12] = 3,
            [20] = 1, [36] = 1, [38] = 1, [40] = 1, [64] = 1
        };

        var savings = Program.CheatSavings(Example.ToList(), maxCheatLength: 2);

        Assert.Equal(expected.OrderBy(kv => kv.Key), savings.OrderBy(kv => kv.Key));
    }

    // No example cheat saves 100, so check the threshold on smaller values from the same list.
    [Theory]
    [InlineData(64, 1)]
    [InlineData(38, 3)]   // 38, 40 and 64
    [InlineData(20, 5)]   // 20, 36, 38, 40, 64
    [InlineData(1, 44)]   // every cheat that saves anything
    [InlineData(100, 0)]
    public void TestExamplePart1(int minimumSaving, int expected)
    {
        var result = Program.CountCheats1(Example.ToList(), minimumSaving);
        Assert.Equal(expected, result);
    }

    // The puzzle's breakdown of 20-picosecond cheats that save 50 or more.
    [Fact]
    public void TestCheatSavingsPart2()
    {
        var expected = new Dictionary<int, int>
        {
            [50] = 32, [52] = 31, [54] = 29, [56] = 39, [58] = 25, [60] = 23, [62] = 20,
            [64] = 19, [66] = 12, [68] = 14, [70] = 12, [72] = 22, [74] = 4, [76] = 3
        };

        var savings = Program.CheatSavings(Example.ToList(), maxCheatLength: 20)
            .Where(kv => kv.Key >= 50);

        Assert.Equal(expected.OrderBy(kv => kv.Key), savings.OrderBy(kv => kv.Key));
    }

    [Theory]
    [InlineData(76, 3)]
    [InlineData(74, 7)]     // 4 + 3
    [InlineData(50, 285)]   // the sum of the whole list above
    [InlineData(100, 0)]
    public void TestExamplePart2(int minimumSaving, int expected)
    {
        var result = Program.CountCheats2(Example.ToList(), minimumSaving);
        Assert.Equal(expected, result);
    }
}
