namespace day12.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        var lines = new[]
        {
            "RRRRIICCFF",
            "RRRRIICCCF",
            "VVRRRCCFFF",
            "VVRCCCJFFF",
            "VVVVCJJCFE",
            "VVIVCCJJEE",
            "VVIIICJJEE",
            "MIIIIIJJEE",
            "MIIISIJEEE",
            "MMMISSJEEE"
        };
        var result = Program.FencePrice1(lines.ToList());
        Assert.Equal(1930, result);
    }

    [Theory]
    [InlineData(140, new[] { "AAAA", "BBCD", "BBCC", "EEEC" })]
    [InlineData(772, new[] { "OOOOO", "OXOXO", "OOOOO", "OXOXO", "OOOOO" })]
    public void TestSmallExamplesPart1(long expected, string[] lines)
    {
        var result = Program.FencePrice1(lines.ToList());
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var lines = new[]
        {
            "RRRRIICCFF",
            "RRRRIICCCF",
            "VVRRRCCFFF",
            "VVRCCCJFFF",
            "VVVVCJJCFE",
            "VVIVCCJJEE",
            "VVIIICJJEE",
            "MIIIIIJJEE",
            "MIIISIJEEE",
            "MMMISSJEEE"
        };
        var result = Program.FencePrice2(lines.ToList());
        Assert.Equal(1206, result);
    }

    [Theory]
    [InlineData(80, new[] { "AAAA", "BBCD", "BBCC", "EEEC" })]
    [InlineData(436, new[] { "OOOOO", "OXOXO", "OOOOO", "OXOXO", "OOOOO" })]
    [InlineData(236, new[] { "EEEEE", "EXXXX", "EEEEE", "EXXXX", "EEEEE" })]
    [InlineData(368, new[] { "AAAAAA", "AAABBA", "AAABBA", "ABBAAA", "ABBAAA", "AAAAAA" })]
    public void TestSmallExamplesPart2(long expected, string[] lines)
    {
        var result = Program.FencePrice2(lines.ToList());
        Assert.Equal(expected, result);
    }
}
