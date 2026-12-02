namespace day19.tests;

public class ProgramTests
{
    private static readonly string[] Example =
    [
        "r, wr, b, g, bwu, rb, gb, br",
        "",
        "brwrr",
        "bggr",
        "gbbr",
        "rrbgbr",
        "ubwu",
        "bwurrg",
        "brgr",
        "bbrgwb"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.PossibleDesigns1(Example.ToList());
        Assert.Equal(6, result);
    }

    [Theory]
    [InlineData("brwrr", true)]
    [InlineData("bggr", true)]
    [InlineData("gbbr", true)]
    [InlineData("rrbgbr", true)]
    [InlineData("ubwu", false)]
    [InlineData("bwurrg", true)]
    [InlineData("brgr", true)]
    [InlineData("bbrgwb", false)]
    public void TestEachDesignPart1(string design, bool possible)
    {
        var (patterns, _) = Program.Parse(Example.ToList());
        Assert.Equal(possible, Program.CountWays(design, patterns) > 0);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.TotalArrangements2(Example.ToList());
        Assert.Equal(16, result);
    }

    [Theory]
    [InlineData("brwrr", 2)]
    [InlineData("bggr", 1)]
    [InlineData("gbbr", 4)]
    [InlineData("rrbgbr", 6)]
    [InlineData("ubwu", 0)]
    [InlineData("bwurrg", 1)]
    [InlineData("brgr", 2)]
    [InlineData("bbrgwb", 0)]
    public void TestWaysPerDesignPart2(string design, long expected)
    {
        var (patterns, _) = Program.Parse(Example.ToList());
        Assert.Equal(expected, Program.CountWays(design, patterns));
    }
}
