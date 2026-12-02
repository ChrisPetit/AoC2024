namespace day15.tests;

public class ProgramTests
{
    private static readonly string[] LargerExample =
    [
        "##########",
        "#..O..O.O#",
        "#......O.#",
        "#.OO..O.O#",
        "#..O@..O.#",
        "#O#..O...#",
        "#O..O..O.#",
        "#.OO.O.OO#",
        "#....O...#",
        "##########",
        "",
        "<vv>^<v^>v>^vv^v>v<>v^v<v<^vv<<<^><<><>>v<vvv<>^v^>^<<<><<v<<<v^vv^v>^",
        "vvv<<^>^v^^><<>>><>^<<><^vv^^<>vvv<>><^^v>^>vv<>v<<<<v<^v>^<^^>>>^<v<v",
        "><>vv>v^v^<>><>>>><^^>vv>v<^^^>>v^v^<^^>v^^>v^<^v>v<>>v^v^<v>v^^<^^vv<",
        "<<v<^>>^^^^>>>v^<>vvv^><v<<<>^^^vv^<vvv>^>v<^^^^v<>^>vvvv><>>v^<<^^^^^",
        "^><^><>>><>^^<<^^v>>><^<v>^<vv>>v>>>^v><>^v><<<<v>>v<v<v>vvv>^<><<>^><",
        "^>><>^v<><^vvv<^^<><v<<<<<><^v<<<><<<^^<v<^^^><^>>^<v^><<<^>>^v<v^v<v^",
        ">^>>^v>vv>^<<^v<>><<><<v<<v><>v<^vv<<<>^^v^>^^>>><<^v>>v^v><^^>>^<>vv^",
        "<><^^>^^^<><vvvvv^v<v<<>^v<v>v<<^><<><<><<<^^<<<^<<>><<><^^^>^^<>^>v<>",
        "^^>vv<^v^v<vv>^<><v<^v>^^^>>>^^vvv^>vvv<>>>^<^>>>>>^<<^v>^vvv<>^<><<v>",
        "v^^>>><<^^<>>^v^<v^vv<>v^<<>^<^v^v><^<<<><<^<v><v<>vv>>v><v^<vv<>v^<<^"
    ];

    private static readonly string[] SmallerExample =
    [
        "########",
        "#..O.O.#",
        "##@.O..#",
        "#...O..#",
        "#.#.O..#",
        "#...O..#",
        "#......#",
        "########",
        "",
        "<^^>>>vv<v>>v<<"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.WarehouseWoes1(LargerExample.ToList());
        Assert.Equal(10092, result);
    }

    [Fact]
    public void TestSmallerExamplePart1()
    {
        var result = Program.WarehouseWoes1(SmallerExample.ToList());
        Assert.Equal(2028, result);
    }

    [Fact]
    public void TestGpsCoordinatePart1()
    {
        char[][] grid = ["#######".ToCharArray(), "#...O..".ToCharArray(), "#......".ToCharArray()];

        Assert.Equal(104, Program.GpsSum(grid, 'O'));
    }

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.WarehouseWoes2(LargerExample.ToList());
        Assert.Equal(9021, result);
    }

    [Fact]
    public void TestWidenedMapPart2()
    {
        string[] expected =
        [
            "####################",
            "##....[]....[]..[]##",
            "##............[]..##",
            "##..[][]....[]..[]##",
            "##....[]@.....[]..##",
            "##[]##....[]......##",
            "##[]....[]....[]..##",
            "##..[][]..[]..[][]##",
            "##........[]......##",
            "####################"
        ];

        var (grid, _) = Program.Parse(LargerExample.ToList());
        var widened = Program.Widen(grid).Select(row => new string(row)).ToArray();

        Assert.Equal(expected, widened);
    }

    [Fact]
    public void TestFinalStateLargerExamplePart2()
    {
        string[] expected =
        [
            "####################",
            "##[].......[].[][]##",
            "##[]...........[].##",
            "##[]........[][][]##",
            "##[]......[]....[]##",
            "##..##......[]....##",
            "##..[]............##",
            "##..@......[].[][]##",
            "##......[][]..[]..##",
            "####################"
        ];

        var (grid, moves) = Program.Parse(LargerExample.ToList());
        var final = Program.SimulateWide(Program.Widen(grid), moves).Select(row => new string(row)).ToArray();

        Assert.Equal(expected, final);
    }

    // The small example where one box pushes two boxes at once.
    [Fact]
    public void TestFinalStateSmallExamplePart2()
    {
        string[] input =
        [
            "#######",
            "#...#.#",
            "#.....#",
            "#..OO@#",
            "#..O..#",
            "#.....#",
            "#######",
            "",
            "<vv<<^^<<^^"
        ];
        string[] expected =
        [
            "##############",
            "##...[].##..##",
            "##...@.[]...##",
            "##....[]....##",
            "##..........##",
            "##..........##",
            "##############"
        ];

        var (grid, moves) = Program.Parse(input.ToList());
        var final = Program.SimulateWide(Program.Widen(grid), moves).Select(row => new string(row)).ToArray();

        Assert.Equal(expected, final);
    }

    [Fact]
    public void TestWideGpsCoordinatePart2()
    {
        char[][] grid = ["##########".ToCharArray(), "##...[]...".ToCharArray(), "##........".ToCharArray()];

        Assert.Equal(105, Program.GpsSum(grid, '['));
    }
}
