namespace day14.tests;

public class ProgramTests
{
    // The example uses a space 11 tiles wide and 7 tiles tall.
    private const int ExampleWidth = 11;
    private const int ExampleHeight = 7;

    private static readonly string[] Example =
    [
        "p=0,4 v=3,-3",
        "p=6,3 v=-1,-3",
        "p=10,3 v=-1,2",
        "p=2,0 v=2,-1",
        "p=0,0 v=1,3",
        "p=3,0 v=-2,-2",
        "p=7,6 v=-1,-3",
        "p=3,0 v=-1,-2",
        "p=9,3 v=2,3",
        "p=7,3 v=-1,2",
        "p=2,4 v=2,-3",
        "p=9,5 v=-3,-3"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.SafetyFactor1(Example.ToList(), ExampleWidth, ExampleHeight, seconds: 100);
        Assert.Equal(12, result);
    }

    // Robot p=2,4 v=2,-3 for the first five seconds, as drawn in the puzzle.
    [Theory]
    [InlineData(0, 2, 4)]
    [InlineData(1, 4, 1)]
    [InlineData(2, 6, 5)]
    [InlineData(3, 8, 2)]
    [InlineData(4, 10, 6)]
    [InlineData(5, 1, 3)]
    public void TestSingleRobotWrapsPart1(int seconds, int expectedX, int expectedY)
    {
        var robot = new Program.Robot(2, 4, 2, -3);

        var position = Program.PositionAfter(robot, ExampleWidth, ExampleHeight, seconds);

        Assert.Equal((expectedX, expectedY), position);
    }

    // The tile counts after 100 seconds, as drawn in the puzzle.
    [Fact]
    public void TestGridAfter100SecondsPart1()
    {
        string[] expected =
        [
            "......2..1.",
            "...........",
            "1..........",
            ".11........",
            ".....1.....",
            "...12......",
            ".1....1...."
        ];

        var counts = new int[ExampleHeight, ExampleWidth];
        foreach (var robot in Program.ParseRobots(Example.ToList()))
        {
            var (x, y) = Program.PositionAfter(robot, ExampleWidth, ExampleHeight, 100);
            counts[y, x]++;
        }

        var grid = Enumerable.Range(0, ExampleHeight)
            .Select(y => string.Concat(Enumerable.Range(0, ExampleWidth)
                .Select(x => counts[y, x] == 0 ? "." : counts[y, x].ToString())))
            .ToArray();

        Assert.Equal(expected, grid);
    }

    // Part 2 has no example. Instead, build a set of robots on the real 101 x 103 space where
    // most of them form a compact picture (a filled triangle) at a chosen second and are
    // spread out at random otherwise, plus scattered noise robots. EasterEgg2 should find that second.
    [Theory]
    [InlineData(1234)]
    [InlineData(7)]
    [InlineData(10402)]
    public void TestFindsHiddenPicturePart2(int pictureSecond)
    {
        const int width = Program.Width;
        const int height = Program.Height;
        var random = new Random(42);
        var lines = new List<string>();

        // A filled triangle (like a tree top) of about 400 tiles around the middle.
        for (var row = 0; row < 28; row++)
        for (var col = -row / 2; col <= row / 2; col++)
            lines.Add(RobotThatIsAt(50 + col, 30 + row, pictureSecond, random, width, height));

        // 100 noise robots that are anywhere at that second.
        for (var i = 0; i < 100; i++)
            lines.Add(RobotThatIsAt(random.Next(width), random.Next(height), pictureSecond, random, width, height));

        var result = Program.EasterEgg2(lines, width, height);

        Assert.Equal(pictureSecond, result);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(5, 7)]
    [InlineData(100, 102)]
    [InlineData(37, 0)]
    public void TestChineseRemainderPart2(int r1, int r2)
    {
        var t = Program.ChineseRemainder(r1, 101, r2, 103);

        Assert.Equal(r1, t % 101);
        Assert.Equal(r2, t % 103);
        Assert.InRange(t, 0, 101 * 103 - 1);
    }

    // Picks a random velocity and works backwards to the start position, so that the robot is
    // exactly at (x, y) after the given number of seconds.
    private static string RobotThatIsAt(int x, int y, int seconds, Random random, int width, int height)
    {
        var vx = random.Next(-99, 100);
        var vy = random.Next(-99, 100);
        var startX = (int)(((x - (long)vx * seconds) % width + width) % width);
        var startY = (int)(((y - (long)vy * seconds) % height + height) % height);
        return $"p={startX},{startY} v={vx},{vy}";
    }
}
