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
}
