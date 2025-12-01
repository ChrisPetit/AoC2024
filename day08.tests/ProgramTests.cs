namespace day08.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        var lines = new[]
        {
            "............",
            "........0...",
            ".....0......",
            ".......0....",
            "....0.......",
            "......A.....",
            "............",
            "............",
            "........A...",
            ".........A..",
            "............",
            "............"
        };
        var result = Program.ResonantCollinearity1(lines.ToList());
        Assert.Equal(14, result);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var lines = new[]
        {
            "............",
            "........0...",
            ".....0......",
            ".......0....",
            "....0.......",
            "......A.....",
            "............",
            "............",
            "........A...",
            ".........A..",
            "............",
            "............"
        };
        var result = Program.ResonantCollinearity2(lines.ToList());
        Assert.Equal(34, result);
    }
}