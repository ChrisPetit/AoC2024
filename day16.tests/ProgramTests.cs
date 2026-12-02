namespace day16.tests;

public class ProgramTests
{
    private static readonly string[] FirstExample =
    [
        "###############",
        "#.......#....E#",
        "#.#.###.#.###.#",
        "#.....#.#...#.#",
        "#.###.#####.#.#",
        "#.#.#.......#.#",
        "#.#.#####.###.#",
        "#...........#.#",
        "###.#.#####.#.#",
        "#...#.....#.#.#",
        "#.#.#.###.#.#.#",
        "#.....#...#.#.#",
        "#.###.#.#.#.#.#",
        "#S..#.....#...#",
        "###############"
    ];

    private static readonly string[] SecondExample =
    [
        "#################",
        "#...#...#...#..E#",
        "#.#.#.#.#.#.#.#.#",
        "#.#.#.#...#...#.#",
        "#.#.#.#.###.#.#.#",
        "#...#.#.#.....#.#",
        "#.#.#.#.#.#####.#",
        "#.#...#.#.#.....#",
        "#.#.#####.#.###.#",
        "#.#.#.......#...#",
        "#.#.###.#####.###",
        "#.#.#...#.....#.#",
        "#.#.#.#####.###.#",
        "#.#.#.........#.#",
        "#.#.#.#########.#",
        "#S#.............#",
        "#################"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.LowestScore1(FirstExample.ToList());
        Assert.Equal(7036, result);
    }

    [Fact]
    public void TestSecondExamplePart1()
    {
        var result = Program.LowestScore1(SecondExample.ToList());
        Assert.Equal(11048, result);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.BestPathTiles2(FirstExample.ToList());
        Assert.Equal(45, result);
    }

    [Fact]
    public void TestSecondExamplePart2()
    {
        var result = Program.BestPathTiles2(SecondExample.ToList());
        Assert.Equal(64, result);
    }
}
