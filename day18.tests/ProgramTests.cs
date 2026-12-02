namespace day18.tests;

public class ProgramTests
{
    // The example uses a 7 x 7 grid (coordinates 0..6).
    private const int ExampleSize = 7;

    private static readonly string[] Example =
    [
        "5,4", "4,2", "4,5", "3,0", "2,1", "6,3", "2,4", "1,5", "0,6", "3,3", "2,6", "5,1", "1,2",
        "5,5", "2,5", "6,5", "1,4", "0,4", "6,4", "1,1", "6,1", "1,0", "0,5", "1,6", "2,0"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.MinimumSteps1(Example.ToList(), ExampleSize, 12);
        Assert.Equal(22, result);
    }

    // The memory space after 12 bytes, as drawn in the puzzle.
    [Fact]
    public void TestCorruptedGridAfter12BytesPart1()
    {
        string[] expected =
        [
            "...#...",
            "..#..#.",
            "....#..",
            "...#..#",
            "..#..#.",
            ".#..#..",
            "#.#...."
        ];

        var corrupted = Program.ParseBytes(Example.ToList()).Take(12).ToHashSet();
        var grid = Enumerable.Range(0, ExampleSize)
            .Select(y => string.Concat(Enumerable.Range(0, ExampleSize).Select(x => corrupted.Contains((x, y)) ? '#' : '.')))
            .ToArray();

        Assert.Equal(expected, grid);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.FirstBlockingByte2(Example.ToList(), ExampleSize);
        Assert.Equal("6,1", result);
    }

    // After the byte at 1,1 (the 20th) there's still a path; after the next one (6,1) there isn't.
    [Fact]
    public void TestPathJustBeforeAndAfterBlockingBytePart2()
    {
        var bytes = Program.ParseBytes(Example.ToList());
        Assert.Equal((1, 1), bytes[19]);
        Assert.Equal((6, 1), bytes[20]);

        Assert.True(Program.ShortestPath(bytes.Take(20).ToHashSet(), ExampleSize) > 0);
        Assert.Equal(-1, Program.ShortestPath(bytes.Take(21).ToHashSet(), ExampleSize));
    }
}
