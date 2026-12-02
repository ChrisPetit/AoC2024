namespace day10.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        var lines = new[]
        {
            "89010123",
            "78121874",
            "87430965",
            "96549874",
            "45678903",
            "32019012",
            "01329801",
            "10456732"
        };
        var result = Program.TrailheadScores1(lines.ToList());
        Assert.Equal(36, result);
    }

    [Theory]
    [InlineData(1, new[] { "0123", "1234", "8765", "9876" })]
    [InlineData(2, new[] { "...0...", "...1...", "...2...", "6543456", "7.....7", "8.....8", "9.....9" })]
    [InlineData(4, new[] { "..90..9", "...1.98", "...2..7", "6543456", "765.987", "876....", "987...." })]
    [InlineData(3, new[] { "10..9..", "2...8..", "3...7..", "4567654", "...8..3", "...9..2", ".....01" })]
    public void TestSmallExamplesPart1(int expected, string[] lines)
    {
        var result = Program.TrailheadScores1(lines.ToList());
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var lines = new[]
        {
            "89010123",
            "78121874",
            "87430965",
            "96549874",
            "45678903",
            "32019012",
            "01329801",
            "10456732"
        };
        var result = Program.TrailheadRatings2(lines.ToList());
        Assert.Equal(81, result);
    }

    [Theory]
    [InlineData(3, new[] { ".....0.", "..4321.", "..5..2.", "..6543.", "..7..4.", "..8765.", "..9...." })]
    [InlineData(13, new[] { "..90..9", "...1.98", "...2..7", "6543456", "765.987", "876....", "987...." })]
    [InlineData(227, new[] { "012345", "123456", "234567", "345678", "4.6789", "56789." })]
    public void TestSmallExamplesPart2(long expected, string[] lines)
    {
        var result = Program.TrailheadRatings2(lines.ToList());
        Assert.Equal(expected, result);
    }
}
