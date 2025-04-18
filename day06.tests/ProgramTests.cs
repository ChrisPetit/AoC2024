namespace day06.tests;

public class ProgramTests
{
    [Fact]
    public void TestGuardPatrolExample()
    {
        var map = new[]
        {
            "....#.....",
            ".........#",
            "..........",
            "..#.......",
            ".......#..",
            "..........",
            ".#..^.....",
            "........#.",
            "#.........",
            "......#..."
        };

        var result = Program.CalculateDistinctPositions(map);
        Assert.Equal(41, result);
    }
    
    [Fact]
    public void TestPart2Example()
    {
        var map = new[]
        {
            "....#.....",
            ".........#",
            "..........",
            "..#.......",
            ".......#..",
            "..........",
            ".#..^.....",
            "........#.",
            "#.........",
            "......#..."
        };

        int result = Program.CalculateLoopPositions(map);
        Assert.Equal(6, result);
    }
}