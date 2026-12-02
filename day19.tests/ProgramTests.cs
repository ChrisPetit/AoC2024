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
}
